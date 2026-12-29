'use strict';
// Run with: node --test slim-prompt.test.cjs
const test = require('node:test');
const assert = require('node:assert/strict');
const { slimPrompt } = require('./slim-prompt.cjs');

const tool = name => ({ type: 'function', function: { name, description: `${name} tool`, parameters: { type: 'object', properties: {} } } });
const names = tools => tools.map(t => t.function.name);

test('code mode client: removes Code Mode, MCP text, the skills catalog and their tools', () => {
  const system = [
    'You are an agent in a harness.',
    '',
    '# Harness',
    '- Use the edit tool for targeted changes.',
    '',
    '# Your Model',
    '- Model ID: local',
    '# Code Mode',
    '',
    'These only work inside `execute`.',
    '## Tools',
    '- tools.generate_image({ prompt: string })',
    '## Namespaces',
    '- n8n',
    '',
    '<mcp_instructions>',
    '  <server name="n8n">Use `execute`.</server>',
    '</mcp_instructions>',
    '',
    'Skills provide specialized instructions.',
    'Use the skill tool to load a skill.',
    '<available_skills>',
    '  <skill><id>a</id><description>does a</description></skill>',
    '</available_skills>',
    '',
    'Instructions from: /home/u/AGENTS.md',
    '<!-- graph-mcp:start -->\r',
    '# Graph\r',
    'ALWAYS prefer MCP graph tools.\r',
    '<!-- graph-mcp:end -->\r',
    '',
    'Today is Sunday.',
    'Prefer the temp folder.',
    'When you create a worktree, consider using `execute` to move the session.',
  ].join('\n');
  const payload = {
    messages: [{ role: 'system', content: system }, { role: 'user', content: 'hello' }],
    tools: ['edit', 'read', 'shell', 'skill', 'subagent', 'execute'].map(tool),
  };
  const r = slimPrompt(payload);
  const text = r.messages[0].content;
  for (const gone of ['Code Mode', 'generate_image', 'mcp_instructions', 'available_skills', 'Skills provide', 'skill tool', 'graph-mcp', 'ALWAYS prefer', 'Instructions from', '`execute`'])
    assert.ok(!text.includes(gone), `still has ${gone}`);
  for (const kept of ['# Harness', 'Use the edit tool', '# Your Model', 'Model ID: local', 'Today is Sunday.', 'Prefer the temp folder.'])
    assert.ok(text.includes(kept), `lost ${kept}`);
  assert.ok(!/\n{3,}/.test(text), 'left a run of blank lines');
  assert.deepEqual(names(r.tools), ['edit', 'read', 'shell']);
  assert.equal(r.messages[1], payload.messages[1]);
  assert.ok(r.after < r.before);
});

test('wrapped skills client: removes <skills> and <docs>, keeps tools and rules', () => {
  const system = '<tools>\n- read: Read\n</tools>\n\n<rules>\n- Be concise\n</rules>\n\n<docs>\nHarness documentation: /x/README.md\n</docs>\n\n'
    + '<skills>\nUse the read tool to load a skill.\n<available_skills>\n  <skill><name>a</name></skill>\n</available_skills>\n</skills>\n\n<cwd>\n/work\n</cwd>\n';
  const payload = { messages: [{ role: 'system', content: system }, { role: 'user', content: [{ type: 'text', text: 'hi' }] }], tools: ['read', 'bash'].map(tool) };
  const r = slimPrompt(payload);
  assert.equal(r.messages[0].content, '<tools>\n- read: Read\n</tools>\n\n<rules>\n- Be concise\n</rules>\n\n<cwd>\n/work\n</cwd>\n');
  assert.equal(r.tools, payload.tools);
  assert.deepEqual(r.removed, ['skills', 'docs']);
});

test('reminder client: drops the skills reminder message, orchestration tools and the lines that name them', () => {
  const payload = {
    messages: [
      { role: 'system', content: 'Use the read tool to inspect files.\n\ncreate_goal may infer goal intent.\n\nUse the workflow tool ONLY when asked.\n\nStart delegations with `subagent` or `subagent_fork`.\n\nTrack every job with job_output.' },
      { role: 'user', content: 'do the thing' },
      { role: 'user', content: '<system-reminder>\nWorking directory: /w\n\nTo message other agents, use send_message({ agent }).\nUse list_agents({}) to find them.\n</system-reminder>' },
      { role: 'user', content: '<system-reminder>\nSkills:\n\n<available_skills>\n- `a`: does a\n</available_skills>\n\nCall the `skill` tool first.\n</system-reminder>' },
    ],
    tools: ['read', 'pwsh', 'job_output', 'skill', 'workflow', 'subagent', 'subagent_fork', 'send_message', 'list_agents', 'schedule_create', 'schedule_list', 'create_goal', 'read_image'].map(tool),
  };
  const r = slimPrompt(payload);
  assert.equal(r.messages.length, 3);
  assert.equal(r.messages[0].content, 'Use the read tool to inspect files.\n\nTrack every job with job_output.');
  assert.equal(r.messages[1], payload.messages[1]);
  assert.equal(r.messages[2].content, '<system-reminder>\nWorking directory: /w\n\n</system-reminder>');
  assert.deepEqual(names(r.tools), ['read', 'pwsh', 'job_output']);
});

test('leaves user text, assistant turns and tool results alone', () => {
  const pasted = 'Here is a prompt I found:\n<available_skills>\n<skill>x</skill>\n</available_skills>\n# Code Mode\nuse `execute`';
  const payload = {
    messages: [
      { role: 'system', content: 'Short prompt.' },
      { role: 'user', content: pasted },
      { role: 'assistant', content: pasted },
      { role: 'tool', tool_call_id: '1', content: pasted },
    ],
    tools: ['read', 'execute', 'skill'].map(tool),
  };
  const r = slimPrompt(payload);
  assert.deepEqual(r.removed, []);
  assert.deepEqual(r.messages, payload.messages);
  assert.equal(r.tools, payload.tools);
  assert.equal(r.after, r.before);
});

test('same request in, same request out, and the input is not modified', () => {
  const payload = {
    messages: [{ role: 'system', content: 'A\n<docs>\nx\n</docs>\nB' }, { role: 'user', content: 'q' }],
    tools: ['read', 'workflow'].map(tool),
  };
  const frozen = JSON.stringify(payload);
  const a = slimPrompt(payload), b = slimPrompt(payload);
  assert.equal(JSON.stringify(a), JSON.stringify(b));
  assert.equal(JSON.stringify(payload), frozen);
  assert.equal(a.messages[0].content, 'A\nB');
});

test('options: keepTools wins, a forced tool is kept, dropTools can be replaced', () => {
  const payload = { messages: [{ role: 'system', content: 'S' }], tools: ['read', 'subagent', 'workflow', 'read_image'].map(tool), tool_choice: { type: 'function', function: { name: 'workflow' } } };
  assert.deepEqual(names(slimPrompt(payload, { keepTools: ['subagent'] }).tools), ['read', 'subagent', 'workflow']);
  assert.deepEqual(names(slimPrompt({ ...payload, tool_choice: undefined }, { dropTools: ['read*'] }).tools), ['subagent', 'workflow']);
  assert.deepEqual(names(slimPrompt({ ...payload, tool_choice: undefined }, true).tools), ['read']);
});

test('requests without tools or with nothing to remove pass through', () => {
  const payload = { messages: [{ role: 'system', content: 'Name this conversation.' }, { role: 'user', content: 'hi' }] };
  const r = slimPrompt(payload);
  assert.equal(r.tools, undefined);
  assert.deepEqual(r.messages, payload.messages);
  assert.deepEqual(r.removed, []);
});
