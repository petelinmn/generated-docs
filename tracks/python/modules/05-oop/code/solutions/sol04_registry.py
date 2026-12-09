"""Solution: exercise 4, class registry via __init_subclass__.

Module: python/05-oop (exercises)
Tests: uv run pytest -k registry
"""

class Plugin:
    registry: dict[str, type["Plugin"]] = {}

    def __init_subclass__(cls, /, name: str | None = None, **kwargs) -> None:
        super().__init_subclass__(**kwargs)
        Plugin.registry[name or cls.__name__.lower()] = cls


class Csv(Plugin):
    pass


class Json(Plugin, name="js"):
    pass


if __name__ == "__main__":
    print(Plugin.registry)
