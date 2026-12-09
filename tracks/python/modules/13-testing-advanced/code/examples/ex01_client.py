"""Example: code under test that depends on a client, for mocking and faking.

Module: python/13-testing-advanced (basics)
Tests: uv run pytest -k client
"""

class Weather:
    def __init__(self, client) -> None:
        self.client = client

    def temperature(self, city: str) -> float:
        """Retry once on a connection error, then give up."""
        for attempt in range(2):
            try:
                return self.client.get(city)["temp"]
            except ConnectionError:
                if attempt == 1:
                    raise
        raise AssertionError("unreachable")


if __name__ == "__main__":
    class Fake:
        def get(self, city):
            return {"temp": 21.5}
    print(Weather(Fake()).temperature("Yerevan"))
