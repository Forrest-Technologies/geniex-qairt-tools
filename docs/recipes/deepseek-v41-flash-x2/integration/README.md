# Serving it to coding agents

The engine is a normal `llama-server`, so anything that speaks the OpenAI chat API can use it. This page records the settings that matter for agent clients (OpenCode, Pi, the DeepSeek harness) and for a model router that loads one local model at a time.

## Server arguments for agent use

`router-profiles.json` holds two complete launch profiles (three experts, and two experts for speed). They differ from the chat launcher `run5.py` in four ways, each measured:

| Setting | Chat launcher | Agent profile | Why |
| --- | --- | --- | --- |
| `-c` | 2048 | 32768 | Agent system prompts are 10K to 16K tokens before the first user message. |
| `-b` / `-ub` | 64 / 16 | 1024 / 256 | Prompt reading speed scales with batch size because tokens in a batch share experts: 27.7 tok/s at `-ub 16`, 50.2 at `-ub 256`, 53.3 at `-ub 512`. |
| `--cache-ram` | 0 | 2048 | See "Side requests" below. |
| `--temp` | 0 | 0.3 | Default sampling for clients that do not send one. |

Replace `{model}` with the model folder. `{port}` is filled in by the router, which also appends `--api-key` and `--slot-save-path`. `--alias`, `family`, `parameterSize`, `persistKv` and `slimPrompt` are fields of the router these profiles were written for (a small Node process that starts one `llama-server` per selected model, ejects the others, saves and restores slot 0 around an idle eject, and trims the client's prompt as described below); drop or rename them for another router. The `env` block is required: it is what turns the Round 5 engine paths on.

## What an agent session costs

* Generation: 15 to 17 tok/s on short contexts, about 13 tok/s with 16K tokens of context. See `../findings/long-context.md`.
* Reading the prompt: about 60 tok/s at the start of a prompt, falling as it grows (28 tok/s averaged over 16K tokens). A 16K-token agent prompt takes about 10 minutes the first time.
* After that first read the prompt is cached. Later turns only read the new tokens.

Measured end to end through the router on 2026-12-27, three experts, one-line questions:

| Client | Its system prompt | First turn | Second turn (new process) |
| --- | ---: | ---: | ---: |
| OpenCode (`opencode run`) | 15,434 tokens | 556 s | 3 s |
| Pi (`pi -p`) | 3,194 tokens | 66 s | 1 s |
| DeepSeek harness (desktop app, new session) | 10,982 tokens | 370 s | not measured |

The harness gave up on its first request after about 4.5 minutes and retried by itself. The retry found 10,366 tokens already read and finished in 36 s, so the turn completed with one visible "retried model request". Prompts much longer than that will need more than one retry.

OpenCode's second turn included its title request (a different, 450-token prompt) between the two main requests; the 15K-token prompt came back from the RAM prompt cache and only 10 new tokens were read.

So the first message of a session is slow and the rest are usable. Trimming the prompt makes the first message several times faster, and three settings keep the later ones fast.

## Trimming the client's prompt

Most of what these clients send before the first user message is not about how to use the client. Recorded on 2026-12-27 by putting a logging server in the router's place:

| Client | Request size | What fills it |
| --- | ---: | --- |
| OpenCode | 62,747 chars | 54% catalog of installed skills, 22% tool definitions (12 tools), 16% Code Mode and MCP server instructions |
| Pi | 12,064 chars | 48% catalog of installed skills, 24% tool definitions (4 tools), 11% pointers to Pi's documentation |
| DeepSeek harness | 46,917 chars | 71% tool definitions (32 tools), 13% system prompt, 12% a user message that carries the catalog of installed skills |

A 1-bit model with a 32K window does not use a skills catalog or a scheduler well, and it pays for every token of them on the first turn. `slim-prompt.cjs` removes them in the router, for the profiles that set `"slimPrompt": true`:

* blocks `<skills>`, `<available_skills>`, `<mcp_instructions>` and `<docs>`, and the `# Code Mode` section, from system messages;
* a `<system-reminder>` in a user message when it carries a skills catalog;
* notes that MCP servers write into instruction files between `<!-- name-mcp:start -->` and `<!-- name-mcp:end -->`;
* tools for orchestration: `workflow`, `plugin_manager`, `schedule_*`, the subagent tools, the goal tools, `read_image`, plus `skill` and `execute` when the text that explains them was removed;
* single lines of the client's text that tell the model to use a tool it no longer has.

The file, search, shell, web and question tools stay, and so do the client's rules. What the user typed, assistant turns and tool results are never changed. The filter is a pure function of the request, so the prefix the server has cached still matches on the next turn. Text it does not recognise passes through, so a client that changes its prompt format gets a longer prompt and not a broken one. The router logs what it removed for each request.

Measured through the router with the filter on, same one-line questions, three experts:

| Client | Prompt as sent | First turn | Prompt after the filter | First turn |
| --- | ---: | ---: | ---: | ---: |
| OpenCode | 15,434 tokens | 556 s | 3,066 tokens | 117 s |
| Pi | 3,194 tokens | 66 s | 1,263 tokens | 31 s |
| DeepSeek harness | 10,982 tokens | 370 s | 4,747 tokens | 128 s |

The filtered runs had 22 GB of free RAM, so the engine ran with a 17 GB expert store and read prompts at about 40 tok/s instead of 50; with the full store the gain is larger. The harness no longer needed its automatic retry. Its second turn in the same session read 11 new tokens and took 1 s, which confirms the cached prefix survives the filter.

To change what is removed, give the profile an object in place of `true`: `"slimPrompt": { "keepTools": ["subagent"] }` keeps a tool, and `dropTools`, `blocks` and `sections` replace the default lists at the top of `slim-prompt.cjs`. The router calls it like this, after it has picked the profile and before it forwards the request:

~~~js
const { slimPrompt } = require('./slim-prompt.cjs');

if (profile.slimPrompt && route === '/v1/chat/completions') {
  try {
    const slim = slimPrompt(payload, profile.slimPrompt);
    if (slim.removed.length) {
      payload.messages = slim.messages;
      if (slim.tools?.length) payload.tools = slim.tools;
      else { delete payload.tools; delete payload.tool_choice; }
      log(`slim prompt ${slim.before} -> ${slim.after} chars; removed ${slim.removed.join('; ')}`);
    }
  } catch (e) {
    log(`slim prompt failed, request forwarded unchanged: ${e.message}`);
  }
}
~~~

`node --test slim-prompt.test.cjs` runs its tests. The cost is that sessions on this model have no skills, no MCP tools and no subagents.

## Keeping later turns fast

Three things have to hold.

### 1. Client timeout

OpenCode's provider timeout of 300 s cut the first request off after about 10,000 tokens, and the retry made it worse. Set it to 30 minutes:

~~~jsonc
"a16-local": {
  "npm": "@ai-sdk/openai-compatible",
  "options": { "baseURL": "http://127.0.0.1:8080/v1", "apiKey": "local", "timeout": 1800000 },
  "models": {
    "deepseek-v41-flash-uncensored-x2": {
      "name": "DeepSeek V4.1 Flash 1214 OpenUncensored 748B (X2 Round 5 IQ1_S, 3 experts)",
      "limit": { "context": 32768, "output": 4096 },
      "tool_call": true
    }
  }
}
~~~

### 2. Side requests

OpenCode sends a short title request with a different system prompt next to the main one. With a single slot and no prompt cache, that request replaces the cached 16K-token prompt and the next turn reads all of it again. `--cache-ram 2048` makes the server park the big prompt in RAM while the small request runs and bring it back afterwards. The state is small for this model (74 MB for 16,303 tokens), so 2 GB holds several sessions.

### 3. Eject and reload

A router that unloads idle models has to save the slot (`POST /slots/0?action=save`) before it stops the server and restore it after the next start. Upstream `llama-server` then throws the restored state away on the first request when the server was started with `--lora`, because a restored slot counts as "no adapters". The patch in `../engine` fixes that (`server-context.cpp`). With it, a reload costs the start-up time (15 to 20 s) and 0.13 s to restore 16,303 tokens, not a full prompt read.

## Pi

`~/.pi/agent/models.json`, inside the provider that points at the router:

~~~json
{
  "id": "deepseek-v41-flash-uncensored-x2",
  "name": "DeepSeek V4.1 Flash 1214 OpenUncensored 748B (X2 Round 5 IQ1_S, 3 experts)",
  "reasoning": false,
  "input": ["text"],
  "contextWindow": 32768,
  "maxTokens": 4096,
  "cost": { "input": 0, "output": 0, "cacheRead": 0, "cacheWrite": 0 }
}
~~~

## DeepSeek harness

In the profile's `cordis.patch.yml`, under the provider that points at the router:

~~~yaml
- id: deepseek-v41-flash-uncensored-x2
  name: DeepSeek V4.1 Flash 1214 OpenUncensored 748B (X2 Round 5 IQ1_S, 3 experts)
  contextWindow: 32768
  maxTokens: 4096
  input:
    - text
~~~

and a compaction policy so the 32K window is not overrun. Keep exactly one policy per provider and model: with two, the harness rejects the whole config and every new session shows "Session unavailable".

~~~yaml
- provider: <router provider id>
  model: deepseek-v41-flash-uncensored-x2
  thresholdRatio: 0.72
  headroomTokens: 4096
  maxTokens: 2048
  retainTokens: 8192
~~~

## Limits to keep in mind

* Text only. One request at a time (`-np 1`).
* It needs about 34 GB of free RAM for the full expert store. The engine shrinks the store when less is free; speed holds and answers get worse.
* Quality is that of a 1-bit expert quantization with approximate routing. In testing it called tools with valid arguments and answered a find-the-code-word question over 3,000 tokens, but it also misread constants in a 4,500-token source file. Check its work.
