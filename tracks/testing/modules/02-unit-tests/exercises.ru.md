---
title: "Упражнения: юнит-тесты"
lang: ru
track: testing
kind: module
doc: exercises
slug: 02-unit-tests
part: 1
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
status: draft
updated: 2026-12-16
---

# Упражнения: юнит-тесты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Пополнение

Добавьте `deposit` с проверкой суммы и напишите параметризованные тесты.

<details><summary>Подсказка</summary>

Нули и отрицательные — ошибка.

</details>

<details><summary>Решение</summary>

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

## 2. Фикстура с уборкой

Напишите фикстуру, открывающую файл в `tmp_path` и закрывающую его.

<details><summary>Подсказка</summary>

`yield` внутри `with`.

</details>

<details><summary>Решение</summary>

```python
@pytest.fixture
def log_file(tmp_path):
    with open(tmp_path / "log.txt", "w", encoding="utf-8") as file:
        yield file
```

</details>

## 3. Перевод на xUnit

Перенесите проверку перерасхода на C#.

<details><summary>Подсказка</summary>

`Assert.Throws` и затем баланс.

</details>

<details><summary>Решение</summary>

```csharp
[Fact]
public void Overdraft_keeps_balance()
{
    Assert.Throws<InvalidOperationException>(() => _account.Withdraw(101));
    Assert.Equal(100, _account.Balance);
}
```

</details>
