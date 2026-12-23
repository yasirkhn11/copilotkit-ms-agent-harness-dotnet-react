# MSAgentPython-React: CopilotKit docs QA (Microsoft Agent Framework, Python, React)

QA harness for https://docs.copilotkit.ai/ms-agent-harness-dotnet. Every reachable doc page has a route in a real Next.js app with the doc's snippets pasted **verbatim**; every page that works as documented gets a clip of a reader following it. Defects are listed in [FINDINGS.md](FINDINGS.md). The only allowed edits are marked `CHANGED:`, `ADDED:` or `HARNESS`.

## Layout

```
backend/        Microsoft Agent Framework agents over AG-UI (FastAPI): main.py 8691 (quickstart), group_a 8692, group_b 8693, group_c 8694
frontend/       Next.js app (3410), one route per doc page; Copilot Runtime at /api/copilotkit (quickstart, Intelligence) and /api/copilotkit-pages (page agents)
autorecorder/   clip recorder (config/pages*.ts, actions/); films only ✅ pages
doc-snapshot/   docs snapshot used by the drift check
assignment.json per-page status, findings and clip links
start-all.sh    starts every server on the harness ports (never 3000 / 8000)
```

## Run

1. `backend/.env`: `OPENAI_API_KEY=...`, `OPENAI_CHAT_MODEL_ID=...`; `frontend/.env.local`: `CPK_INTELLIGENCE_API_KEY=...` (see `.env.example`).
2. `cd backend && uv sync`, `cd frontend && npm install`, then `bash start-all.sh`.
3. Open http://localhost:3410 (quickstart) or http://localhost:3410/<route>.
