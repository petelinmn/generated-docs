"""Example: dataclass, properties and operator overloading.

Module: python/05-oop (basics)
Tests: uv run pytest -k vector
"""

from dataclasses import dataclass


@dataclass(frozen=True)
class Vector:
    x: float
    y: float

    def __add__(self, other: "Vector") -> "Vector":
        return Vector(self.x + other.x, self.y + other.y)

    def __mul__(self, k: float) -> "Vector":
        return Vector(self.x * k, self.y * k)

    def __abs__(self) -> float:
        return (self.x ** 2 + self.y ** 2) ** 0.5


if __name__ == "__main__":
    print(Vector(1, 2) + Vector(3, 4), abs(Vector(3, 4)))
