"""Example: validated models with a custom validator and a computed total.

Module: python/libraries/pydantic (basics)
Run: uv run python examples/ex01_models.py
"""

from datetime import date

from pydantic import BaseModel, Field, field_validator, model_validator


class Item(BaseModel):
    name: str
    price: float = Field(gt=0)
    qty: int = Field(default=1, ge=1)


class Order(BaseModel):
    id: int
    items: list[Item]

    @field_validator("items")
    @classmethod
    def not_empty(cls, items: list[Item]) -> list[Item]:
        if not items:
            raise ValueError("order needs at least one item")
        return items

    @property
    def total(self) -> float:
        return sum(i.price * i.qty for i in self.items)


class Period(BaseModel):
    start: date
    end: date

    @model_validator(mode="after")
    def ordered(self) -> "Period":
        if self.end < self.start:
            raise ValueError("end must not be before start")
        return self


if __name__ == "__main__":
    print(Order(id=1, items=[{"name": "a", "price": "2.5", "qty": "2"}]).total)
