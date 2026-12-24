from typing import Any
import httpx


class CarAgent:
    name = "car"

    def __init__(self, backend_url: str):
        self._url = backend_url

    async def call(self, tool: str, arguments: dict[str, Any],
                   idempotency_key: str | None = None) -> dict[str, Any]:
        if tool == "car.search":
            async with httpx.AsyncClient(timeout=15) as c:
                r = await c.get(f"{self._url}/api/cars/search", params=arguments)
                r.raise_for_status()
                return {"cars": r.json()}
        raise ValueError(f"Unknown tool: {tool}")
