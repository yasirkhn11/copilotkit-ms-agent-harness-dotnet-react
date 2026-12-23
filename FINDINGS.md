# Findings: CopilotKit docs, Microsoft Agent Framework Harness (.NET) + React

Open doc defects for https://docs.copilotkit.ai/ms-agent-harness-dotnet (React pages). Statuses and reasons come from the team testing doc (`team-testing-doc.docx`, section "Microsoft-agent Harness (.NET)"), except #2 (owner's decision after probing); the harness builds every page verbatim.

Stack: `@copilotkit/react-core` / `@copilotkit/runtime` 1.93.x (npm latest in CI), `@ag-ui/client` as the doc pins it, Next.js 16, React 19 · `Microsoft.Agents.AI.Hosting.AGUI.AspNetCore` 1.19.0-preview.260822.1, `Microsoft.Agents.AI.OpenAI` 1.19.0, `Microsoft.Agents.AI.Harness` 1.19.0 · .NET SDK 10.0, Node 26, npm 11 · Microsoft Windows 11 · docs snapshot 2026-12-23.

## Dev blockers

### [Multimodal Attachments](https://docs.copilotkit.ai/ms-agent-harness-dotnet/multimodal-attachments)

**#1** Marked failing in the team testing doc ("Not Working"); no further detail recorded.

### .NET Harness agents: [Frontend Tools](https://docs.copilotkit.ai/ms-agent-harness-dotnet/frontend-tools), [Components as Tools](https://docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/tool-based), [Shared State](https://docs.copilotkit.ai/ms-agent-harness-dotnet/shared-state), [Agent Read-Only Context](https://docs.copilotkit.ai/ms-agent-harness-dotnet/shared-state/agent-readonly), [Human in the Loop](https://docs.copilotkit.ai/ms-agent-harness-dotnet/human-in-the-loop), [useInterrupt](https://docs.copilotkit.ai/ms-agent-harness-dotnet/human-in-the-loop/useInterrupt), [A2UI fixed schema](https://docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/a2ui/fixed-schema), [Sub-Agents](https://docs.copilotkit.ai/ms-agent-harness-dotnet/multi-agent/subagents)

**#2** The page's `AsHarnessAgent` agent does not work as published (owner's decision 2026-12-23, over the team doc's ✅; probed locally with real keys):
- No page says to install `Microsoft.Agents.AI.Harness`; the Quickstart installs only `Microsoft.Agents.AI.Hosting.AGUI.AspNetCore` and `Microsoft.Agents.AI.OpenAI`.
- `chatClient.AsHarnessAgent(HarnessMaxContextWindowTokens, HarnessMaxOutputTokens, new HarnessAgentOptions { ... })` does not compile: that overload exists only up to 1.9.0-preview; 1.10.0-preview through 1.29.0 (latest) have only `AsHarnessAgent(HarnessAgentOptions?, ILoggerFactory?, IServiceProvider?)` (CS1503). The options that replace the two arguments are evaluation-only (MAAI001, an error until suppressed).
- Once it compiles, every run fails: the Harness turns web search on by default and OpenAI Chat Completions answers 400 `Unknown parameter: 'web_search_options'`. Nothing on the pages mentions `DisableWebSearch`.

The harness keeps marked `CHANGED` / `ADDED` workarounds in `backend/PageAgents` only so the shared server starts for the ✅ pages; these pages get no clip.

## Pages the team doc does not cover (N/A until the owner decides)

- [Programmatic Control](https://docs.copilotkit.ai/ms-agent-harness-dotnet/programmatic-control), [A2UI](https://docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/a2ui) (overview).
- The team doc lists "Human in the Loop ❌ use interrupts (Backend code is written in Python)" under Human-in-the-loop with no URL; it matches no page in the sidebar, so no page carries it.
- The ms-agent-dotnet pages *State Rendering* (`generative-ui/state-rendering`) and *State Streaming* (`shared-state/streaming`) do not exist here: both URLs redirect (to Tool-based and Shared State).

## Minor notes

- [Quickstart](https://docs.copilotkit.ai/ms-agent-harness-dotnet/quickstart): `Program.cs` hardcodes `app.Run("http://localhost:8000")`; there is no setting to change the port without editing the code.
- [Components as Tools](https://docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/tool-based): `bar-chart.tsx`, `pie-chart.tsx` and `suggestions.ts` are missing from the demo code (team doc).

## Harness notes: the guide pages' .NET code

Found while building `backend/PageAgents` (8692-8694) and probing it with real keys. Each file in `backend/PageAgents/Pages/` says what is verbatim, `ADDED` or `CHANGED`. The first three items are finding #2.
- **No install step for the Harness package.** Every guide page calls `AsHarnessAgent` (NuGet `Microsoft.Agents.AI.Harness`), but the Quickstart installs only `Microsoft.Agents.AI.Hosting.AGUI.AspNetCore` and `Microsoft.Agents.AI.OpenAI`. ADDED to `PageAgents.csproj` (1.19.0, matching the Quickstart's pins).
- **The documented call does not compile.** `chatClient.AsHarnessAgent(HarnessMaxContextWindowTokens, HarnessMaxOutputTokens, new HarnessAgentOptions { ... })`: that overload exists only up to `Microsoft.Agents.AI.Harness` 1.9.0-preview; 1.10.0-preview through 1.29.0 (latest) have only `AsHarnessAgent(HarnessAgentOptions?, ILoggerFactory?, IServiceProvider?)` (CS1503). CHANGED: the two limits moved into `HarnessAgentOptions.MaxContextWindowTokens` / `MaxOutputTokens`. Those options are marked evaluation-only (MAAI001 is an error until suppressed: `NoWarn` in the csproj).
- **Every Harness agent fails on every run once it compiles.** The Harness turns web search on by default, and OpenAI Chat Completions (the `GetChatClient(...)` client every page uses) answers 400 `Unknown parameter: 'web_search_options'`. No page mentions it. ADDED `DisableWebSearch = true` in each agent.
- [Frontend Tools](https://docs.copilotkit.ai/ms-agent-harness-dotnet/frontend-tools), [Components as Tools](https://docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/tool-based): `ChartAgent.cs` uses a bare `.AsIChatClient()`; every run with a frontend tool fails (OpenAI 400: tools conflict with the default `reasoning_effort`). CHANGED to the reasoning-effort `"none"` chain the other luna pages print. The file is printed as members with no class and an undeclared `_openAiClient`.
- [Human in the Loop](https://docs.copilotkit.ai/ms-agent-harness-dotnet/human-in-the-loop): prints only the `return chatClient.AsHarnessAgent(...)` statement; `chatClient`, `SystemPrompt` and both token constants are undeclared.
- [Agent Read-Only Context](https://docs.copilotkit.ai/ms-agent-harness-dotnet/shared-state/agent-readonly), [Shared State](https://docs.copilotkit.ai/ms-agent-harness-dotnet/shared-state): say "`baseAgent` is the AIAgent your `AsHarnessAgent` call returns" but show no such call; the Shared State `StateStreamingAgent` excerpt also elides its core (`// ...`). Harness-written.
- [useInterrupt](https://docs.copilotkit.ai/ms-agent-harness-dotnet/human-in-the-loop/useInterrupt), [A2UI fixed schema](https://docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/a2ui/fixed-schema), [Sub-Agents](https://docs.copilotkit.ai/ms-agent-harness-dotnet/multi-agent/subagents): call `.AsLunaChatClient()` and `SharedStateAgent`, defined on no page (shims in `Pages/DocGapShims.cs`); useInterrupt declares no fields or `SystemPrompt`; the A2UI listing lacks the class's closing brace.
- [Sub-Agents](https://docs.copilotkit.ai/ms-agent-harness-dotnet/multi-agent/subagents): now written against Microsoft.Agents.AI 1.19 (`AgentSession`, `AgentResponse`), but the listing stops inside `CreateAgent()`: the supervisor agent, its return and `DelegateAsync` are never printed. ADDED from the page's own comments; with them, delegations stream as state.
- [Tool Rendering](https://docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/tool-rendering): the .NET code is a single `GetWeather` method; no agent or endpoint. Harness agent with that tool.
- A2UI dynamic prints a Python `agent.py` on the .NET page; Open Generative UI, MCP Apps, JSON Render and Hashbrown print no .NET agent: stand-ins with the reference prompts (`Pages/StandInAgents.cs`).

## Frontend notes (level 3 unless the clip shows otherwise)

- [Prebuilt Chat](https://docs.copilotkit.ai/ms-agent-harness-dotnet/prebuilt-components/chat): the text still calls `useAgenticChatSuggestions` "a demo hook that wraps `useConfigureSuggestions`", but the snippet calls `useConfigureSuggestions` directly; the snippet has no imports (ADDED).
- [Headless UI](https://docs.copilotkit.ai/ms-agent-harness-dotnet/custom-look-and-feel/headless-ui): `generateMessageId()` is used but never defined or imported; `renderMessageContent`'s body, `renderUserBody`, `isEmpty` and the `MessageList` component are named but never shown (ADDED in `frontend/app/headless-complete/`).
- [Reasoning](https://docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/reasoning), [Reasoning Messages](https://docs.copilotkit.ai/ms-agent-harness-dotnet/custom-look-and-feel/reasoning-messages): the page code tabs render `snippet skipped: region ... missing`; the routes keep the earlier page files (marked `HARNESS`).
