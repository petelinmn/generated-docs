"""Example: cooperative multiple inheritance with super().

Module: python/05-oop (advanced)
Tests: uv run pytest -k mixins
"""

class Base:
    def describe(self) -> list[str]:
        return ["Base"]


class LogMixin(Base):
    def describe(self) -> list[str]:
        return ["Log", *super().describe()]


class CacheMixin(Base):
    def describe(self) -> list[str]:
        return ["Cache", *super().describe()]


class Service(LogMixin, CacheMixin):
    def describe(self) -> list[str]:
        return ["Service", *super().describe()]


if __name__ == "__main__":
    print(Service().describe())
    print([c.__name__ for c in Service.__mro__])
