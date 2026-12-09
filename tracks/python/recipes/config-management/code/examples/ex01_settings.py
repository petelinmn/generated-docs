"""Example: typed settings from environment variables with validation and profiles.

Module: python/recipes/config-management (minimal)
Tests: uv run pytest -k settings
"""

from dataclasses import dataclass

PROFILES = {
    "dev": {"debug": True, "log_level": "DEBUG"},
    "prod": {"debug": False, "log_level": "WARNING"},
}
LEVELS = {"DEBUG", "INFO", "WARNING", "ERROR"}


@dataclass(frozen=True)
class Settings:
    port: int
    debug: bool
    log_level: str


def load_settings(env: dict[str, str]) -> Settings:
    """Precedence: explicit variable > profile default > hard default. env is injected for testing."""
    profile = PROFILES[env.get("APP_PROFILE", "dev")]
    try:
        port = int(env.get("APP_PORT", "8000"))
    except ValueError as exc:
        raise ValueError("APP_PORT must be an integer") from exc
    if not 1 <= port <= 65535:
        raise ValueError("APP_PORT out of range")
    level = env.get("APP_LOG_LEVEL", profile["log_level"]).upper()
    if level not in LEVELS:
        raise ValueError(f"APP_LOG_LEVEL must be one of {sorted(LEVELS)}")
    debug = env["APP_DEBUG"].lower() in {"1", "true", "yes"} if "APP_DEBUG" in env else profile["debug"]
    return Settings(port, debug, level)


if __name__ == "__main__":
    import os
    print(load_settings(dict(os.environ)))
