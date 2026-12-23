"use client"; // ADDED: the doc's chat-component.tsx shows no "use client"; it calls hooks

import { CopilotChat, useConfigureSuggestions } from "@copilotkit/react-core/v2"; // ADDED: the doc's chat-component.tsx shows no imports

// @region[chat-component]
export function Chat() {
  useConfigureSuggestions({
    suggestions: [
      { title: "Write a sonnet", message: "Write a short sonnet about AI." },
    ],
    available: "always",
  });

  return <CopilotChat agentId="agentic_chat" className="h-full rounded-2xl" />;
}
// @endregion[chat-component]
