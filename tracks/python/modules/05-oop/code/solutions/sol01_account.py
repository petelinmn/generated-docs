"""Solution: exercise 1, bank account with validation.

Module: python/05-oop (exercises)
Tests: uv run pytest -k account
"""

class InsufficientFunds(Exception):
    pass


class Account:
    def __init__(self, balance: float = 0) -> None:
        self._balance = balance

    @property
    def balance(self) -> float:
        return self._balance

    def deposit(self, amount: float) -> None:
        if amount <= 0:
            raise ValueError("amount must be positive")
        self._balance += amount

    def withdraw(self, amount: float) -> None:
        if amount > self._balance:
            raise InsufficientFunds(f"balance {self._balance}, requested {amount}")
        self._balance -= amount


if __name__ == "__main__":
    acc = Account(10)
    acc.deposit(5)
    acc.withdraw(3)
    print(acc.balance)
