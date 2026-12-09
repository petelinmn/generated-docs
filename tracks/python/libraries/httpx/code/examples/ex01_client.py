"""Example: an API client tested offline through httpx.MockTransport.

Module: python/libraries/httpx (basics)
Run: uv run python examples/ex01_client.py
"""

import httpx


class ApiClient:
    def __init__(self, base_url: str, transport: httpx.BaseTransport | None = None) -> None:
        self._client = httpx.Client(base_url=base_url, transport=transport, timeout=5.0)

    def user(self, user_id: int) -> dict:
        response = self._client.get(f"/users/{user_id}")
        response.raise_for_status()
        return response.json()

    def close(self) -> None:
        self._client.close()


if __name__ == "__main__":
    handler = lambda request: httpx.Response(200, json={"id": 1})
    print(ApiClient("http://test", httpx.MockTransport(handler)).user(1))
