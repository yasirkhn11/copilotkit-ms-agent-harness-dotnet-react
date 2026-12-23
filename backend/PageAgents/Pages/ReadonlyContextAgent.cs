// Agent Read-Only Context: docs.copilotkit.ai/ms-agent-harness-dotnet/shared-state/agent-readonly (Program.cs).
// The wrap and InjectContextMiddleware are verbatim.
//
// ADDED: `baseAgent`. The page says only "baseAgent is the AIAgent your
// AsHarnessAgent call returns" and never shows that call; it is built here from
// the Harness pattern the other pages print, with the instructions the
// ms-agent-dotnet version of this page uses.
// HARNESS: lifted into a factory, mapped at /agent-readonly instead of "/".

using System.Runtime.CompilerServices;
using System.Text;
using AGUI.Abstractions;
using AGUI.Server;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using AIChatMessage = Microsoft.Extensions.AI.ChatMessage;

internal static class ReadonlyContextAgent
{
    public static AIAgent Create(OpenAIClient openAI)
    {
        // ADDED: "the AIAgent your AsHarnessAgent call returns"
        AIAgent baseAgent = openAI.GetChatClient("gpt-6-luna").AsLunaChatClient().AsHarnessAgent( // ADDED: the Harness agent this page never shows (limits in the options: see the CHANGED note in ChartAgent.cs)
            new HarnessAgentOptions
            {
                MaxContextWindowTokens = 128_000, // ADDED
                MaxOutputTokens = 8_192, // ADDED
                DisableWebSearch = true, // ADDED: Harness turns web search on by default; OpenAI Chat Completions rejects it (400 unknown_parameter web_search_options) on every run. No page says so.
                Name = "AGUIAssistant",
                ChatOptions = new ChatOptions
                {
                    Instructions = "You are a helpful assistant. Use the provided context about colleagues to answer questions.",
                    MaxOutputTokens = 8_192,
                    Tools = [],
                },
            });

        // baseAgent is the AIAgent your AsHarnessAgent call returns.
        // Wrap the agent with middleware to inject context
        AIAgent agent = baseAgent
            .AsBuilder()
            .Use(runFunc: null, runStreamingFunc: InjectContextMiddleware)
            .Build();
        return agent;
    }

    // Middleware to inject useAgentContext context as a system message
    static async IAsyncEnumerable<AgentResponseUpdate> InjectContextMiddleware(
        IEnumerable<AIChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        // Recover the AG-UI request and inject its context if present
        if (options is ChatClientAgentRunOptions { ChatOptions: { } chatOptions } &&
            chatOptions.TryGetRunAgentInput(out RunAgentInput? input) &&
            input?.Context is { Count: > 0 } context)
        {
            var contextBuilder = new StringBuilder();
            contextBuilder.AppendLine("The following context from the user's application is available:");
            foreach (AGUIContext item in context)
            {
                contextBuilder.AppendLine($"- {item.Description}: {item.Value}");
            }

            var contextMessage = new AIChatMessage(
                ChatRole.System,
                [new TextContent(contextBuilder.ToString())]);

            messages = messages.Append(contextMessage);
        }

        await foreach (var update in innerAgent.RunStreamingAsync(messages, session, options, cancellationToken))
        {
            yield return update;
        }
    }
}
