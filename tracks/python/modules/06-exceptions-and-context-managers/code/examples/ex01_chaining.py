"""Example: exception chaining and a custom hierarchy.

Module: python/06-exceptions-and-context-managers (advanced)
Tests: uv run pytest -k chaining
"""

class ConfigError(Exception):
    pass


def parse_port(text: str) -> int:
    try:
        return int(text)
    except ValueError as exc:
        # 'from exc' keeps the original error as __cause__
        raise ConfigError(f"invalid port {text!r}") from exc


if __name__ == "__main__":
    try:
        parse_port("abc")
    except ConfigError as err:
        print(err, "<-", repr(err.__cause__))
