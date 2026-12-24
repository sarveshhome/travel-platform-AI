from typing import Any
import httpx


class PaymentAgent:
    name = "payment"

    def __init__(self, backend_url: str):
        self._url = backend_url

    async def call(self, tool: str, arguments: dict[str, Any],
                   idempotency_key: str | None = None) -> dict[str, Any]:
        if tool == "payment.charge":
            headers = {}
            if idempotency_key:
                headers["Idempotency-Key"] = idempotency_key
            async with httpx.AsyncClient(timeout=15) as c:
                r = await c.post(f"{self._url}/api/payments/charge",
                                 json=arguments, headers=headers)
                r.raise_for_status()
                return r.json()
        raise ValueError(f"Unknown tool: {tool}")
