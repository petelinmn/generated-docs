---
title: "Основы тестирования: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 01-testing-basics
part: 1
tags: [testing, unit-testing, test-pyramid, arrange-act-assert, first-principles]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Основы тестирования: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## FIRST

| Буква | Свойство | Нарушение |
|---|---|---|
| F | fast — быстрый | тест ждёт секунды |
| I | isolated — изолированный | общее состояние, как выше |
| R | repeatable — повторяемый | текущее время, случайность |
| S | self-validating — сам решает, прошёл ли | надо читать вывод глазами |
| T | timely — вовремя | тесты «потом» не пишутся |

## Как работает тестовый раннер

pytest находит файлы `test_*.py` и функции `test_*`, переписывает `assert`, чтобы показать значения, и выполняет каждый тест отдельно; упавший `assert` — это исключение `AssertionError`. xUnit v3 находит методы с `[Fact]` и создаёт **новый экземпляр класса на каждый тест**, поэтому поля класса не переносят состояние.

## Что тесты не делают

Тест показывает наличие ошибки, а не её отсутствие: проверены только те случаи, которые вы придумали. Для остального есть property-based тесты, ревью, статический анализ и наблюдение в production.

## Справочник

| pytest | xUnit v3 | Смысл |
|---|---|---|
| `def test_x()` | `[Fact]` | тест |
| `@pytest.mark.parametrize` | `[Theory]`, `[InlineData]` | параметры |
| `assert a == b` | `Assert.Equal(expected, actual)` | равенство |
| `pytest.raises` | `Assert.Throws<T>` | ожидаемая ошибка |
| `pytest.approx` | `Assert.Equal(a, b, precision)` | дробные числа |
| fixture | конструктор, `IClassFixture<T>` | подготовка |
| `pytest -k name` | `--filter-method` | выборочный запуск |

| Что проверять | Примеры случаев |
|---|---|
| обычный | два товара со скидкой |
| границы | пусто, скидка 0 и 1 |
| ошибки | скидка 1.5 |

## Подвохи

### Подвох 1. Порядок аргументов в `Assert.Equal`

Первым идёт **ожидаемое**: при перестановке сообщение о падении вводит в заблуждение.

### Подвох 2. `float` для денег

`0.1 + 0.2 != 0.3`. Для денег берите `Decimal`/`decimal`, для дробных расчётов — `pytest.approx`.

### Подвох 3. Зелёный тест, не запускавшийся

Функция без префикса `test_` молча пропускается. Убедитесь, что новый тест хотя бы раз упал.

## Чек-лист code review

- [ ] Имя теста описывает поведение
- [ ] Видны Arrange, Act, Assert
- [ ] Есть проверка, способная упасть
- [ ] Проверены границы и ошибки
- [ ] Нет зависимости от порядка, времени и сети
- [ ] Ожидаемое значение записано явно

## Пример code review 1: тест без проверки

Плохой код:

```python
def total(prices):
    return sum(prices[1:])  # bug: skips the first item


def test_total_runs():
    total([10, 20])  # no assertion: passes with any result


def test_total_is_positive():
    assert total([10, 20]) > 0  # too weak to notice the bug
```

Замечания ревьюера: первый тест ничего не утверждает; второй проверяет условие, верное и при ошибке; имена не говорят, что ожидается.

Исправление — точное значение:

```python
def total(prices):
    result = 0
    for price in prices[1:]:  # bug: skips the first item
        result += price
    return result


def test_total_of_two_items():
    assert total([10, 20]) == 30
```

Этот тест падает, пока ошибка не исправлена, — как и должен.

## Вопросы с собеседований

**1. Зачем нужны тесты?**

<details><summary>Ответ</summary>

Быстро обнаруживать ошибки и безопасно менять код.

</details>

**2. Что такое AAA?**

<details><summary>Ответ</summary>

Arrange, Act, Assert — подготовка, действие, проверка.

</details>

**3. Что такое пирамида тестов?**

<details><summary>Ответ</summary>

Много быстрых юнит-тестов, меньше интеграционных, мало E2E.

</details>

**4. Что такое FIRST?**

<details><summary>Ответ</summary>

Fast, Isolated, Repeatable, Self-validating, Timely.

</details>

**5. Подвох: 100% покрытие означает отсутствие ошибок?**

<details><summary>Ответ</summary>

Нет: строки могут выполняться без проверки результата.

</details>

**6. Почему тесты должны быть независимыми?**

<details><summary>Ответ</summary>

Иначе результат зависит от порядка и падения трудно разбирать.

</details>

**7. Что значит «тест должен уметь падать»?**

<details><summary>Ответ</summary>

Он обязан становиться красным при поломке поведения.

</details>

**8. Чем юнит-тест отличается от интеграционного?**

<details><summary>Ответ</summary>

Не обращается к внешним системам.

</details>

**9. Что делать с найденной ошибкой?**

<details><summary>Ответ</summary>

Сначала написать падающий тест, затем исправить.

</details>

**10. Когда тесты не окупаются?**

<details><summary>Ответ</summary>

Одноразовые скрипты и прототипы, которые выбросят.

</details>

## Шпаргалка

```text
Arrange - Act - Assert
one behaviour per test, expected value written out
test boundaries and errors
independent, fast, repeatable
a test must be able to fail
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [pytest: Get started](https://docs.pytest.org/en/stable/getting-started.html)
- [xUnit.net v3: Getting started](https://xunit.net/docs/getting-started/v3/getting-started)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
