---
title: "Квиз: сборка и CI"
lang: ru
track: unity
kind: module
doc: quiz
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
status: draft
updated: 2026-12-16
---

# Квиз: сборка и CI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `-batchmode`?

- A) Запускает без интерфейса
- B) Собирает быстрее всегда
- C) Только тесты
- D) Удаляет кэш

<details><summary>Ответ</summary>

**A.** Для автоматизации.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что должен быть метод `-executeMethod`?

- A) Приватный в `MonoBehaviour` сцены
- B) Статический
- C) Конструктор
- D) Корутина

<details><summary>Ответ</summary>

**B.** По документации.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какой код у сборки Switch в модели?

- A) 2
- B) Нет кода
- C) 1
- D) 0

<details><summary>Ответ</summary>

**C.** Нет output и цель не поддержана.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где держать скрипт сборки?

- A) В сцене
- B) В `Resources`
- C) В `Library`
- D) В папке `Editor`

<details><summary>Ответ</summary>

**D.** API редактора.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как сообщить о неудаче?

- A) Ненулевой код выхода
- B) Только `Debug.Log`
- C) Всплывающее окно
- D) Никак

<details><summary>Ответ</summary>

**A.** CI читает код.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что сокращает время CI?

- A) Больше сцен
- B) Кэш `Library/`
- C) Удаление `.meta`
- D) Без тестов

<details><summary>Ответ</summary>

**B.** Без повторного импорта.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает IL2CPP?

- A) Шифрует ассеты
- B) Рисует
- C) Переводит IL в C++
- D) Интерпретирует

<details><summary>Ответ</summary>

**C.** AOT.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как передать версию сборке?

- A) Нельзя
- B) Через тег
- C) Через камеру
- D) Своим аргументом

<details><summary>Ответ</summary>

**D.** Разбор аргументов.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему метод исчез в релизе?

- A) Stripping убрал вызываемое только рефлексией
- B) GC
- C) Git
- D) Шейдер

<details><summary>Ответ</summary>

**A.** Сохраняйте явно.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему тесты и `-quit` несовместимы?

- A) Они совместимы
- B) Выход раньше окончания тестов
- C) Синтаксис
- D) Лицензия

<details><summary>Ответ</summary>

**B.** Документация.
→ [Экспертная](expert.ru.md)

</details>
