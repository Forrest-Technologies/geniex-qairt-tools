'use strict';
// Trims what agent clients (OpenCode, Pi, the DeepSeek harness) put in front of every chat request, for local
// models that read prompts slowly and have a small context window. It removes the catalog of installed skills,
// Code Mode and MCP server instructions, pointers to the client's own documentation, and tools for orchestration
// the model cannot run well. The core tools (files, search, shell, web) and the client's rules stay.
//
// It is a pure function of the request: the same input always gives the same output, so the prompt prefix the
// server has cached stays valid from one turn to the next. Anything it does not recognise passes through
// unchanged, so a client that changes its prompt format gets a longer prompt, not a broken one.

const DEFAULTS = {
  // XML-style blocks removed from client text, by tag name. Outer tags first.
  blocks: ['skills', 'available_skills', 'mcp_instructions', 'docs'],
  // Markdown sections removed from client text, by their level 1 heading.
  sections: ['Code Mode'],
  // Tools removed from the request. `*` matches any run of characters.
  dropTools: [
    'workflow', 'plugin_manager', 'schedule_*',
    'subagent', 'subagent_fork', 'list_agents', 'wait_agent', 'send_message', 'list_subagent_models',
    'create_goal', 'update_goal', 'get_goal',
    'read_image',
  ],
  // Tools never removed, whatever the lists above say.
  keepTools: [],
};

// Tools that only work together with a removed block or section, so they go when it goes.
const LINKED_TOOLS = { skills: 'skill', available_skills: 'skill', 'Code Mode': 'execute' };
const SKILL_TAGS = new Set(['skills', 'available_skills']);

const esc = s => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const wildcard = p => new RegExp(`^${p.split('*').map(esc).join('.*')}$`);
const toolName = t => t?.function?.name ?? t?.name;

// Pass 1: remove whole blocks and sections. `hits` collects what was found.
function cutBlocks(text, opts, hits, isReminder) {
  if (isReminder && /<available_skills>/.test(text)) {
    hits.add('available_skills');
    return '';
  }
  // Sections go first: a block that follows a section is what marks where the section ends.
  for (const name of opts.sections) {
    const head = new RegExp(`^# ${esc(name)}[ \\t\\r]*$`, 'm').exec(text);
    if (!head) continue;
    // The section runs to the next level 1 heading or to a block that starts a line, whichever is first.
    const from = head.index + head[0].length;
    const next = /^(?:# \S|<[A-Za-z_][\w-]*>)/m.exec(text.slice(from));
    text = text.slice(0, head.index) + (next ? text.slice(from + next.index) : '');
    hits.add(name);
  }
  for (const tag of opts.blocks) {
    // For a skills catalog, the lines directly above it that introduce it go too.
    const leadIn = SKILL_TAGS.has(tag) ? '(?:^[^\\n]*skill[^\\n]*\\n)*' : '';
    const re = new RegExp(`${leadIn}^[ \\t]*<${esc(tag)}>[\\s\\S]*?<\\/${esc(tag)}>[ \\t]*\\r?\\n?`, 'gim');
    text = text.replace(re, () => { hits.add(tag); return ''; });
  }
  // Notes that MCP servers add to instruction files, between `<!-- name-mcp:start -->` and `<!-- name-mcp:end -->`.
  text = text.replace(/<!--\s*([\w.-]*mcp[\w.-]*):start\s*-->[\s\S]*?<!--\s*\1:end\s*-->[ \t]*\r?\n?/gi, () => {
    hits.add('mcp notes');
    return '';
  });
  // An instruction file header whose whole content was just removed.
  if (hits.has('mcp notes')) text = text.replace(/^Instructions from: [^\n]*\n(?=[ \t\r]*\n)/gm, '');
  return text;
}

// Pass 2: remove single lines that tell the model to use a tool it no longer has.
function cutToolLines(text, dropped) {
  if (!dropped.length) return text;
  const named = dropped.map(n => {
    const e = esc(n);
    const bare = n.includes('_') ? `|(?<![\\w-])${e}(?![\\w-])` : '';
    return `\`${e}\`|\\b${e} tool\\b${bare}`;
  });
  const re = new RegExp(named.join('|'));
  return text.split('\n').filter(line => !re.test(line)).join('\n');
}

// Applies fn to the text a client wrote for the model: system messages, and <system-reminder> blocks inside
// user messages. Tool results, assistant turns and what the user typed are never touched.
function mapClientText(messages, fn) {
  const out = [];
  for (const m of messages) {
    const isSystem = m.role === 'system' || m.role === 'developer';
    if (!isSystem && m.role !== 'user') { out.push(m); continue; }
    const apply = text => {
      if (isSystem) return fn(text, false);
      return text.replace(/<system-reminder>([\s\S]*?)<\/system-reminder>/g, (all, inner) => {
        const r = fn(inner, true);
        if (r === inner) return all;
        return r.trim() ? `<system-reminder>${r}</system-reminder>` : '';
      });
    };
    const tidy = (before, after) => (after === before ? before : after.replace(/(?:[ \t\r]*\n){3,}/g, '\n\n'));
    if (typeof m.content === 'string') {
      const text = tidy(m.content, apply(m.content));
      if (text === m.content) out.push(m);
      else if (text.trim()) out.push({ ...m, content: text });
    } else if (Array.isArray(m.content)) {
      let changed = false;
      const parts = [];
      for (const part of m.content) {
        if (typeof part?.text !== 'string') { parts.push(part); continue; }
        const text = tidy(part.text, apply(part.text));
        if (text === part.text) { parts.push(part); continue; }
        changed = true;
        if (text.trim()) parts.push({ ...part, text });
      }
      if (!changed) out.push(m);
      else if (parts.length) out.push({ ...m, content: parts });
    } else {
      out.push(m);
    }
  }
  return out;
}

const size = (messages, tools) => JSON.stringify(messages).length + (tools ? JSON.stringify(tools).length : 0);

// Returns { messages, tools, before, after, removed }. `removed` names what was taken out, empty when nothing was.
function slimPrompt(payload, options) {
  const opts = { ...DEFAULTS, ...(options && typeof options === 'object' ? options : {}) };
  const hits = new Set();
  let messages = mapClientText(payload.messages, (text, isReminder) => cutBlocks(text, opts, hits, isReminder));

  let tools = payload.tools;
  const dropped = [];
  if (Array.isArray(tools)) {
    const patterns = opts.dropTools.map(wildcard);
    const linked = new Set([...hits].map(h => LINKED_TOOLS[h]).filter(Boolean));
    const keep = new Set(opts.keepTools);
    const forced = payload.tool_choice?.function?.name;
    if (forced) keep.add(forced);
    tools = tools.filter(t => {
      const name = toolName(t);
      const drop = typeof name === 'string' && !keep.has(name) && (linked.has(name) || patterns.some(p => p.test(name)));
      if (drop) dropped.push(name);
      return !drop;
    });
    if (!dropped.length) tools = payload.tools;
  }
  if (dropped.length) messages = mapClientText(messages, text => cutToolLines(text, dropped));

  const removed = [...hits];
  if (dropped.length) removed.push(`tools ${dropped.join(' ')}`);
  return { messages, tools, before: size(payload.messages, payload.tools), after: size(messages, tools), removed };
}

module.exports = { slimPrompt, DEFAULTS };
