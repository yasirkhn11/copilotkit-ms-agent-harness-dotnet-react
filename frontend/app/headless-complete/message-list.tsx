"use client"; // ADDED: the doc prints only the two bubbles of this file

import React from "react"; // ADDED: see above
import type { Message } from "@ag-ui/core"; // ADDED: see above
import { useRenderedMessages } from "./use-rendered-messages"; // ADDED: see above

// ADDED: the doc names a `MessageList` component in this file but never shows it; this one only feeds useRenderedMessages() into the doc's bubbles.
export function MessageList({
  messages,
  isRunning,
}: {
  messages: Message[];
  isRunning: boolean;
}) {
  const rendered = useRenderedMessages(messages, isRunning);
  return (
    <>
      {rendered.map((m) =>
        m.role === "user" ? (
          <UserBubble key={m.id}>{m.renderedContent}</UserBubble>
        ) : (
          <AssistantBubble key={m.id}>{m.renderedContent}</AssistantBubble>
        ),
      )}
    </>
  );
}

// @region[bubble-chrome]
function UserBubble({ children }: { children: React.ReactNode }) {
  return (
    <div className="flex justify-end">
      <div className="max-w-[75%] rounded-2xl rounded-br-sm bg-[#010507] text-white px-4 py-2 text-sm whitespace-pre-wrap break-words dark:bg-primary dark:text-primary-foreground">
        {children}
      </div>
    </div>
  );
}

function AssistantBubble({ children }: { children: React.ReactNode }) {
  if (isEmpty(children)) return null;
  return (
    <div className="flex justify-start">
      <div className="max-w-[85%] flex flex-col gap-2">
        <div className="rounded-2xl rounded-bl-sm bg-[#F0F0F4] text-[#010507] px-4 py-2 text-sm dark:bg-muted dark:text-foreground">
          {children}
        </div>
      </div>
    </div>
  );
}
// @endregion[bubble-chrome]

// ADDED: the doc calls isEmpty(children) but never defines it; true when nothing would render (looks inside fragments).
function isEmpty(node: React.ReactNode): boolean {
  if (node === null || node === undefined || typeof node === "boolean") return true;
  if (typeof node === "string") return node.length === 0;
  if (Array.isArray(node)) return node.every(isEmpty);
  if (React.isValidElement(node) && node.type === React.Fragment) {
    return isEmpty((node.props as { children?: React.ReactNode }).children);
  }
  return false;
}
