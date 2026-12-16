---
title: "Нестабильные и детерминированные тесты: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 10-flaky-and-deterministic-tests
part: 2
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
versions: "Python 3.15, pytest 9, .NET 11, Microsoft.Extensions.TimeProvider.Testing 10"
status: draft
updated: 2026-12-16
---

# Нестабильные и детерминированные тесты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Что делать в CI

Автоматический повтор скрывает проблему. Если он нужен временно, помечайте повторённые прогоны в отчёте и заводите задачу. **Карантин**: нестабильный тест переносят в отдельный необязательный набор с владельцем и сроком; без срока карантин становится свалкой.

## Почему гонки редки

Поток могут прервать между чтением и записью лишь в узком окне. На машине разработчика окно почти не совпадает, на перегруженном CI — чаще. Детерминированно гонки проверяют инструментами, перебирающими расписания (Microsoft Coyote для .NET).

## Справочник

| Что внедрять | Python | .NET |
|---|---|---|
| часы | функция `now`, `time-machine`, `freezegun` | `TimeProvider`, `FakeTimeProvider` |
| случайность | `random.Random(seed)` | `Random`, свой интерфейс |
| идентификаторы | фабрика | `Func<Guid>` |
| задержки | внедрённый `sleep` | `Task.Delay(…, timeProvider)` |
| файлы | `tmp_path` | временный каталог |
| сеть | заглушки | `HttpMessageHandler` |

## Подвохи

### Подвох 1. `DateTime.Now` внутри условия

Тест «через 30 дней» падает в конце месяца и при переводе часов.

### Подвох 2. Seed спрятан

Без вывода seed случайное падение не воспроизвести. Печатайте его в сообщении.

### Подвох 3. Повторы как решение

Retry прячет настоящую гонку, которая есть и в production.

## Чек-лист code review

- [ ] Нет `sleep` для синхронизации
- [ ] Часы и случайность внедрены
- [ ] Тесты проходят в любом порядке
- [ ] Сравнения не зависят от порядка множеств
- [ ] Даты и числа не зависят от локали
- [ ] Нестабильные тесты имеют владельца

## Пример code review 1: тест со временем

Плохой код:

```python
def test_new_order_is_not_expired():
    order = Order(created=datetime.now())
    time.sleep(1)
    assert not order.is_expired()
```

Замечания ревьюера: зависимость от реального времени и пояса, бессмысленный `sleep`, граница истечения не проверена.

Исправление — внедрить часы и проверить обе стороны границы, как в примере:

```python
from datetime import datetime, timezone


def greeting(now=lambda: datetime.now(timezone.utc)) -> str:
    return "Good morning" if now().hour < 12 else "Good afternoon"


def at(hour):
    return lambda: datetime(2026, 1, 1, hour, tzinfo=timezone.utc)


def test_greeting_boundary():
    assert greeting(at(11)) == "Good morning"
    assert greeting(at(12)) == "Good afternoon"
```

## Вопросы с собеседований

**1. Что такое flaky-тест?**

<details><summary>Ответ</summary>

Результат меняется без изменения кода.

</details>

**2. Основные причины?**

<details><summary>Ответ</summary>

Время, случайность, порядок, гонки, сеть.

</details>

**3. Почему `sleep` плох?**

<details><summary>Ответ</summary>

Либо мало, либо медленно.

</details>

**4. Как тестировать таймауты?**

<details><summary>Ответ</summary>

Управляемыми часами.

</details>

**5. Подвох: чинят ли повторы flaky?**

<details><summary>Ответ</summary>

Нет, только скрывают.

</details>

**6. Что такое карантин?**

<details><summary>Ответ</summary>

Временное исключение из обязательного набора с задачей на исправление.

</details>

**7. Как найти зависимость от порядка?**

<details><summary>Ответ</summary>

Запуск в случайном порядке и по одному.

</details>

**8. Что делать с `HashSet` в ожидании?**

<details><summary>Ответ</summary>

Сравнивать как множества или сортировать.

</details>

**9. Что такое `TimeProvider`?**

<details><summary>Ответ</summary>

Абстракция времени в .NET 8+.

</details>

**10. Чем вреден общий статический кэш?**

<details><summary>Ответ</summary>

Тесты влияют друг на друга, особенно параллельно.

</details>

## Шпаргалка

```text
inject: clock, random, ids, sleeps
wait for a condition, never for a fixed time
run shuffled, repeated, parallel, other locale
retry hides, quarantine needs an owner and a date
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Martin Fowler: Eradicating Non-Determinism in Tests](https://martinfowler.com/articles/nonDeterminism.html)
- [.NET: What is TimeProvider](https://learn.microsoft.com/en-us/dotnet/standard/datetime/timeprovider-overview)
- [pytest: Flaky tests](https://docs.pytest.org/en/stable/explanation/flaky.html)
