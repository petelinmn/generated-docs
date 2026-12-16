---
title: "Exercises: unit tests"
lang: en
track: testing
kind: module
doc: exercises
slug: 02-unit-tests
part: 1
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
status: draft
updated: 2026-12-16
---

# Exercises: unit tests

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Deposit

Add `deposit` with an amount check and write parametrized tests.

<details><summary>Hint</summary>

Zero and negative values are errors.

</details>

<details><summary>Solution</summary>

```python
def deposit(self, amount: int) -> None:
    if amount <= 0:
        raise ValueError("amount must be positive")
    self.balance += amount
```

```python
@pytest.mark.parametrize("amount", [0, -1])
def test_bad_deposit(account, amount):
    with pytest.raises(ValueError):
        account.deposit(amount)
```

</details>

## 2. A fixture with cleanup

Write a fixture that opens a file in `tmp_path` and closes it.

<details><summary>Hint</summary>

`yield` inside `with`.

</details>

<details><summary>Solution</summary>

```python
@pytest.fixture
def log_file(tmp_path):
    with open(tmp_path / "log.txt", "w", encoding="utf-8") as file:
        yield file
```

</details>

## 3. Port to xUnit

Port the overdraft check to C#.

<details><summary>Hint</summary>

`Assert.Throws` and then the balance.

</details>

<details><summary>Solution</summary>

```csharp
[Fact]
public void Overdraft_keeps_balance()
{
    Assert.Throws<InvalidOperationException>(() => _account.Withdraw(101));
    Assert.Equal(100, _account.Balance);
}
```

</details>
