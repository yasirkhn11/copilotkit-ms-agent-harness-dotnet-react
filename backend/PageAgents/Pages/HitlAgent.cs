// Human in the Loop: docs.copilotkit.ai/ms-agent-harness-dotnet/human-in-the-loop,
// "agent/Program.cs". The page prints only the `return chatClient.AsHarnessAgent(...)`
// statement, verbatim below.
//
// ADDED: the enclosing method, `chatClient`, `SystemPrompt` and the two Harness
// constants, none of which the page declares. Model and chat client: the
// Quickstart's ("gpt-6-luna"); SystemPrompt: the Quickstart's instructions.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

internal static class HitlAgent
{
    private const int HarnessMaxContextWindowTokens = 128_000; // ADDED (value from the other Harness pages)
    private const int HarnessMaxOutputTokens = 8_192; // ADDED
    private const string SystemPrompt = "You are a helpful assistant."; // ADDED

    public static AIAgent Create(OpenAIClient openAI) // ADDED
    {
        var chatClient = openAI.GetChatClient("gpt-6-luna").AsLunaChatClient(); // ADDED
        return chatClient.AsHarnessAgent( // CHANGED: the doc passes the two token limits as arguments; AsHarnessAgent(IChatClient, int, int, HarnessAgentOptions) exists only up to Microsoft.Agents.AI.Harness 1.9.0-preview (not 1.19.0, the version the Quickstart pins, nor 1.29.0, the latest). Moved into HarnessAgentOptions.
            new HarnessAgentOptions
            {
                MaxContextWindowTokens = HarnessMaxContextWindowTokens, // CHANGED (see above)
                MaxOutputTokens = HarnessMaxOutputTokens, // CHANGED (see above)
                DisableWebSearch = true, // ADDED: Harness turns web search on by default; OpenAI Chat Completions rejects it (400 unknown_parameter web_search_options) on every run. No page says so.
                Name = "AGUIAssistant",
                ChatOptions = new ChatOptions
                {
                    Instructions = SystemPrompt,
                    MaxOutputTokens = HarnessMaxOutputTokens,
                    Tools = [],
                },
            });
    }
}
