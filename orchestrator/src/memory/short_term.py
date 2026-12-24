from typing import Any


class ShortTermMemory:
    def __init__(self):
        self._store: dict[str, dict] = {}

    async def load(self, session_id: str) -> dict[str, Any]:
        return dict(self._store.get(session_id, {}))

    async def append_tool_result(self, ctx: dict, proposal: Any, result: Any) -> dict[str, Any]:
        history = ctx.setdefault("history", [])
        history.append({"tool": proposal.tool, "arguments": proposal.arguments, "result": result})
        self._store[ctx.get("session_id", "_")] = ctx
        return ctx

    async def summarize_and_store(self, ctx: dict) -> None:
        self._store[ctx.get("session_id", "_")] = ctx

    def latest_result(self, ctx: dict) -> Any:
        history = ctx.get("history", [])
        return history[-1]["result"] if history else None
