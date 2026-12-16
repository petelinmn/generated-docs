---
title: "Property-based тесты: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
versions: "Hypothesis 6, FsCheck 3, Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Property-based тесты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как устроена генерация

Стратегия описывает множество значений и способ их построить. Hypothesis записывает «выбор», из которого построен пример; сжатие упрощает эту запись, поэтому сжатые значения остаются допустимыми для стратегии. Найденные падения сохраняются в каталоге `.hypothesis/` и проверяются первыми при следующем запуске.

FsCheck генерирует значения по типу параметров и растит «размер» от теста к тесту; свой генератор задают через `Arbitrary`.

## Фильтры

`assume(условие)` отбрасывает неподходящие примеры. Если отбрасывается слишком много, Hypothesis сообщит об ошибке health check: лучше строить нужные значения стратегией (`st.integers(min_value=1)`, `.map`).

## Справочник

| Hypothesis | Назначение |
|---|---|
| `st.integers`, `st.text`, `st.lists`, `st.dictionaries` | базовые стратегии |
| `st.builds(Class, …)` | объекты |
| `.map`, `.filter`, `st.one_of` | преобразование и выбор |
| `@composite` | составные зависимые значения |
| `@example(…)` | обязательный случай |
| `@settings(max_examples=…, deadline=…)` | настройки |
| `assume` | отбросить случай |

| FsCheck | Назначение |
|---|---|
| `[Property]` | свойство в xUnit |
| `Prop.ForAll` | свойство кодом |
| `Arb`, `Gen` | генераторы |
| `.When(…)`, `==>` | предусловие |

## Подвохи

### Подвох 1. Свойство повторяет реализацию

Ожидаемое, вычисленное тем же алгоритмом, ничего не проверяет. Ищите обратную операцию или инвариант.

### Подвох 2. `float` и `NaN`

`st.floats()` выдаёт `NaN` и бесконечности; `NaN != NaN`. Укажите `allow_nan=False`, если они не нужны.

### Подвох 3. Долгий пример

По умолчанию у случая есть `deadline` 200 мс; медленные тесты падают из-за времени.

## Чек-лист code review

- [ ] Свойство не копирует реализацию
- [ ] Генератор покрывает пустые и граничные значения
- [ ] Мало отброшенных примеров
- [ ] Найденный контрпример добавлен как `@example`
- [ ] Падения воспроизводимы
- [ ] Нет внешних эффектов в свойстве

## Вопросы с собеседований

**1. Что такое property-based тест?**

<details><summary>Ответ</summary>

Проверка свойства на сгенерированных входах.

</details>

**2. Что такое shrinking?**

<details><summary>Ответ</summary>

Упрощение найденного контрпримера.

</details>

**3. Назовите типичное свойство.**

<details><summary>Ответ</summary>

Обратимость кодирования.

</details>

**4. Чем отличается от fuzzing?**

<details><summary>Ответ</summary>

Fuzzing обычно ищет падения; property-тесты проверяют заданные свойства.

</details>

**5. Подвох: заменяют ли они примеры?**

<details><summary>Ответ</summary>

Нет, примеры документируют конкретные случаи.

</details>

**6. Что такое stateful testing?**

<details><summary>Ответ</summary>

Генерация последовательностей действий и сравнение с моделью.

</details>

**7. Как воспроизвести падение?**

<details><summary>Ответ</summary>

База примеров Hypothesis, `@example`, seed в FsCheck.

</details>

**8. Что делает `assume`?**

<details><summary>Ответ</summary>

Отбрасывает неподходящий пример.

</details>

**9. Сколько примеров по умолчанию?**

<details><summary>Ответ</summary>

В Hypothesis 100 (`max_examples`); в FsCheck — тоже 100 (`MaxTest`).

</details>

**10. Когда они особенно полезны?**

<details><summary>Ответ</summary>

Парсеры, сериализация, алгоритмы, структуры данных.

</details>

## Шпаргалка

```text
properties: round-trip, invariant, idempotence, model comparison, never crashes
@given(strategy) | @example | assume | @settings(max_examples=...)
C#: [Property] from FsCheck.Xunit.v3
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Hypothesis documentation](https://hypothesis.readthedocs.io/en/latest/)
- [FsCheck documentation](https://fscheck.github.io/FsCheck/)
