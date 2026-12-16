---
title: "Квиз: юнит-тесты"
lang: ru
track: testing
kind: module
doc: quiz
slug: 02-unit-tests
part: 1
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
status: draft
updated: 2026-12-16
---

# Квиз: юнит-тесты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько тестов даст функция с тремя наборами в `parametrize`?

- A) Один
- B) Шесть
- C) Ноль
- D) Три

<details><summary>Ответ</summary>

**D.** Каждый набор — отдельный тест.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как тест получает фикстуру в pytest?

- A) По имени параметра
- B) Через `import`
- C) Через наследование
- D) Вызовом `new`

<details><summary>Ответ</summary>

**A.** Имя параметра совпадает с именем фикстуры.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Аналог `parametrize` в xUnit?

- A) `[Collection]`
- B) `[Theory]`
- C) `[Fact]`
- D) `[Trait]`

<details><summary>Ответ</summary>

**B.** Данные дают `InlineData` и `MemberData`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что даёт `tmp_path`?

- A) Домашнюю папку
- B) Переменную окружения
- C) Временную папку теста
- D) Путь к проекту

<details><summary>Ответ</summary>

**C.** Папка своя у каждого теста.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает `yield` в фикстуре?

- A) Делает тест асинхронным
- B) Повторяет тест
- C) Пропускает тест
- D) Разделяет подготовку и уборку

<details><summary>Ответ</summary>

**D.** Код после `yield` — уборка.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Значение `scope` по умолчанию?

- A) `function`
- B) `module`
- C) `session`
- D) `class`

<details><summary>Ответ</summary>

**A.** Новый объект на каждый тест.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Когда отменяются изменения `monkeypatch`?

- A) Только при успехе
- B) После теста
- C) После всего запуска
- D) Никогда

<details><summary>Ответ</summary>

**B.** Уборка автоматическая.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Один объект на все тесты класса в xUnit?

- A) `[Theory]`
- B) `[Trait]`
- C) `IClassFixture<T>`
- D) Поле класса

<details><summary>Ответ</summary>

**C.** Поле создаётся заново.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Какие тесты xUnit выполняются параллельно?

- A) Все в одном классе
- B) Никакие
- C) Только `Theory`
- D) Из разных коллекций

<details><summary>Ответ</summary>

**D.** Внутри коллекции — по очереди.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Может ли `session`-фикстура зависеть от `function`-фикстуры?

- A) Нет
- B) Да
- C) Только с `yield`
- D) Только в `conftest.py`

<details><summary>Ответ</summary>

**A.** pytest сообщает о несовпадении scope.
→ [Экспертная](expert.ru.md)

</details>
