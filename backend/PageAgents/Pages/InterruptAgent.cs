// useInterrupt / headless interrupts: docs.copilotkit.ai/ms-agent-harness-dotnet/human-in-the-loop/useInterrupt,
// "agent/InterruptAgent.cs". The method body is verbatim.
//
// ADDED: the enclosing class, the `_openAiClient`, `_jsonSerializerOptions` and
// `_loggerFactory` fields, the two Harness constants and `SystemPrompt`; the page
// declares none of them. SystemPrompt is the instructions the ms-agent-dotnet
// version of this page prints inline. `AsLunaChatClient()` and `SharedStateAgent`
// are defined on no page: harness shims in DocGapShims.cs.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

internal sealed class InterruptAgentFactory( // ADDED
    OpenAIClient _openAiClient, JsonSerializerOptions _jsonSerializerOptions, ILoggerFactory _loggerFactory)
{
    private const int HarnessMaxContextWindowTokens = 128_000; // ADDED
    private const int HarnessMaxOutputTokens = 8_192; // ADDED
    private const string SystemPrompt = @"You are a scheduling assistant. Whenever the user asks you to book a call
or schedule a meeting, you MUST call the `schedule_meeting` tool. Pass a short `topic`
describing the purpose and `attendee` describing who the meeting is with. After the tool
returns, confirm briefly whether the meeting was scheduled and at what time, or that the
user cancelled."; // ADDED

    public AIAgent CreateInterruptAgent()
    {
        var chatClient = _openAiClient.GetChatClient("gpt-6-luna").AsLunaChatClient();

        // No backend fallback tool is registered. If the frontend tool is
        // missing, the demo should fail visibly instead of bypassing the
        // picker with a server-side response.
        var harnessAgent = chatClient.AsHarnessAgent( // CHANGED: the doc passes the two token limits as arguments; AsHarnessAgent(IChatClient, int, int, HarnessAgentOptions) exists only up to Microsoft.Agents.AI.Harness 1.9.0-preview (not 1.19.0, the version the Quickstart pins, nor 1.29.0, the latest). Moved into HarnessAgentOptions.
            new HarnessAgentOptions
            {
                MaxContextWindowTokens = HarnessMaxContextWindowTokens, // CHANGED (see above)
                MaxOutputTokens = HarnessMaxOutputTokens, // CHANGED (see above)
                DisableWebSearch = true, // ADDED: Harness turns web search on by default; OpenAI Chat Completions rejects it (400 unknown_parameter web_search_options) on every run. No page says so.
                Name = "InterruptAgent",
                Description = "Interrupt scheduling assistant (NOT-SUPPORTED) powered by Microsoft Agent Harness over Microsoft Agent Framework.",
                ChatOptions = new ChatOptions
                {
                    Instructions = SystemPrompt,
                    MaxOutputTokens = HarnessMaxOutputTokens,
                    Tools = [],
                },
            });

        return new SharedStateAgent(harnessAgent, _jsonSerializerOptions, _loggerFactory.CreateLogger<SharedStateAgent>());
    }
}
