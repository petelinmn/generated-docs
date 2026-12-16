---
title: "Тестирование: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Фильтры и отчёты

`-testFilter` и `-testCategory` выбирают тесты; результат — XML в формате NUnit, его читают системы CI.

## Нестабильность

PlayMode-тесты с ожиданиями по времени и физике нестабильны: ждите условие с таймаутом, фиксируйте seed, изолируйте сцены.

## Что ещё проверяют

Проверки ассетов (нет `Missing`, настройки импорта) удобно писать EditMode-тестами; производительность — пакетом Performance Testing.

## Справочник

| Атрибут | Назначение |
|---|---|
| `[Test]` | обычный тест |
| `[UnityTest]` | тест-корутина |
| `[SetUp]`, `[TearDown]` | подготовка и очистка |
| `[TestCase]` | параметры |
| `LogAssert.Expect` | ожидаемое сообщение в консоли |

## Подвохи

### Подвох 1. `-quit` вместе с `-runTests`

Тесты не успевают выполниться.

### Подвох 2. Объекты не удаляются между тестами

Один тест влияет на другой.

### Подвох 3. Неожиданный `LogError`

Тест падает, если сообщение не ожидалось.

## Чек-лист code review

- [ ] Правила покрыты EditMode
- [ ] PlayMode только там, где нужен цикл
- [ ] Объекты убираются
- [ ] Нет ожиданий «на глаз»
- [ ] Случайность и время управляемы
- [ ] Тесты идут в CI

## Вопросы с собеседований

**1. EditMode против PlayMode?**

<details><summary>Ответ</summary>

Без игрового цикла против внутри него.

</details>

**2. На чём основан фреймворк?**

<details><summary>Ответ</summary>

На NUnit.

</details>

**3. Подвох: что делает `-quit` с тестами?**

<details><summary>Ответ</summary>

Закрывает редактор раньше.

</details>

**4. Когда `[UnityTest]`?**

<details><summary>Ответ</summary>

Нужно ждать кадры.

</details>

**5. Как тестировать таймер?**

<details><summary>Ответ</summary>

Передавать время параметром.

</details>

**6. Почему тесты нестабильны?**

<details><summary>Ответ</summary>

Время, физика, общий стейт.

</details>

**7. Где результаты?**

<details><summary>Ответ</summary>

XML по `-testResults`.

</details>

**8. Что с `Debug.LogError`?**

<details><summary>Ответ</summary>

Проваливает тест без `LogAssert.Expect`.

</details>

**9. Как тестировать `MonoBehaviour`?**

<details><summary>Ответ</summary>

Выносить логику или создавать объект в тесте.

</details>

**10. Что тестировать в ассетах?**

<details><summary>Ответ</summary>

Ссылки и настройки.

</details>

## Шпаргалка

```text
EditMode: rules; PlayMode: loop behaviour
Unity -batchmode -runTests -testPlatform EditMode -testResults r.xml  (no -quit)
inject time and randomness
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Test Framework command line reference](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
- [Unity: Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@latest)
- [NUnit](https://docs.nunit.org/)
