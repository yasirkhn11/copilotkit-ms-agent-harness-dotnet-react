// Tool Rendering: docs.copilotkit.ai/ms-agent-harness-dotnet/generative-ui/tool-rendering
//
// The page's .NET code is a single `GetWeather` method from "agent/D5ParityAgents.cs"
// (verbatim below). It shows no agent, class or endpoint for it.
// ADDED: the class, and a Harness agent carrying the tool (the pattern the other
// Harness pages print).

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

internal static class ToolRenderingAgent // ADDED
{
    [Description("Get the current weather for a given location.")]
    private static object GetWeather([Description("The city or region to describe.")] string location)
    {
        return new
        {
            city = location,
            temperature = 68,
            humidity = 55,
            wind_speed = 10,
            conditions = "Sunny",
        };
    }

    public static AIAgent Create(OpenAIClient openAI) => // ADDED
        openAI.GetChatClient("gpt-6-luna").AsLunaChatClient().AsHarnessAgent( // ADDED: the Harness agent this page never shows (limits in the options: see the CHANGED note in ChartAgent.cs)
            new HarnessAgentOptions
            {
                MaxContextWindowTokens = 128_000, // ADDED
                MaxOutputTokens = 8_192, // ADDED
                DisableWebSearch = true, // ADDED: Harness turns web search on by default; OpenAI Chat Completions rejects it (400 unknown_parameter web_search_options) on every run. No page says so.
                Name = "ToolRenderingAgent",
                ChatOptions = new ChatOptions
                {
                    Instructions = "You are a helpful assistant. Use your tools when they fit the request.",
                    MaxOutputTokens = 8_192,
                    Tools = [AIFunctionFactory.Create(GetWeather, name: "get_weather")],
                },
            });
}
