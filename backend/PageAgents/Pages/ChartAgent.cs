// Frontend Tools / Components as Tools: docs.copilotkit.ai/ms-agent-harness-dotnet/frontend-tools
// and .../generative-ui/tool-based, "agent/ChartAgent.cs". Both pages print the
// same two fragments, used verbatim below.
//
// ADDED: the enclosing class and its `_openAiClient` field. The pages print
// members with no class around them and never declare `_openAiClient`.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

internal sealed class ChartAgentFactory(OpenAIClient _openAiClient) // ADDED
{
    private const int HarnessMaxContextWindowTokens = 128_000;
    private const int HarnessMaxOutputTokens = 8_192;

    public AIAgent CreateChartAgent()
    {
        var chatClient = _openAiClient.GetChatClient("gpt-6-luna").AsLunaChatClient(); // CHANGED: doc .AsIChatClient() (gpt-6-luna rejects function tools with the default reasoning_effort: 400 on every run; the other luna pages print this chain)

        return chatClient.AsHarnessAgent( // CHANGED: the doc passes the two token limits as arguments; AsHarnessAgent(IChatClient, int, int, HarnessAgentOptions) exists only up to Microsoft.Agents.AI.Harness 1.9.0-preview (not 1.19.0, the version the Quickstart pins, nor 1.29.0, the latest). Moved into HarnessAgentOptions.
            new HarnessAgentOptions
            {
                MaxContextWindowTokens = HarnessMaxContextWindowTokens, // CHANGED (see above)
                MaxOutputTokens = HarnessMaxOutputTokens, // CHANGED (see above)
                DisableWebSearch = true, // ADDED: Harness turns web search on by default; OpenAI Chat Completions rejects it (400 unknown_parameter web_search_options) on every run. No page says so.
                Name = "ChartAgent",
                Description = "Renders charts from data.",
                ChatOptions = new ChatOptions
                {
                    Instructions = SystemPrompt,
                    MaxOutputTokens = HarnessMaxOutputTokens,
                    Tools = [],
                },
            });
    }

    private const string SystemPrompt = """
        You are a data visualization assistant.
        When the user asks for a chart, call render_bar_chart with a concise
        title, description, and data array of {label, value} items.
        Keep final chat responses brief.
        """;
}
