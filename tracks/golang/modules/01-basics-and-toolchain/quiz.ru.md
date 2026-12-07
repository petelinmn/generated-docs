---
title: "Квиз: 01 · Основы и инструменты"
lang: ru
track: golang
kind: module
doc: quiz
slug: 01-basics-and-toolchain
part: 1
tags: [golang, go-toolchain, variables, constants, control-flow]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Квиз: 01 · Основы и инструменты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `x := 7; fmt.Println(x / 2)` выведет:

- A) Ошибку компиляции
- B) `3`
- C) `3.5`
- D) `4`

<details><summary>Ответ</summary>

**B.** Деление целых.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `var f float64 = 1.5; var n int = 2; f * n`:

- A) `3`
- B) `2.0`
- C) Не компилируется
- D) `3.0`

<details><summary>Ответ</summary>

**C.** Нужно явное преобразование.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `for i := range 3` перебирает:

- A) `1, 2, 3`
- B) `0, 1, 2, 3`
- C) `3`
- D) `0, 1, 2`

<details><summary>Ответ</summary>

**D.** Range по целому идёт от 0.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `const ( a = iota; b; c )` — значение `c`:

- A) `2`
- B) `0`
- C) `3`
- D) `1`

<details><summary>Ответ</summary>

**A.** `iota` растёт по строкам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `var x int8 = 127; x++` даст:

- A) `127`
- B) `-128`
- C) `128`
- D) Панику

<details><summary>Ответ</summary>

**B.** Переполнение заворачивается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Внутри `if` написано `v, err := f()`, а `v` объявлена снаружи. Внешняя `v`:

- A) Станет `nil`
- B) Вызовет ошибку компиляции
- C) Не изменится
- D) Получит новое значение

<details><summary>Ответ</summary>

**C.** Это новая переменная.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Имя `price.withTax` из другого пакета:

- A) Доступно
- B) Доступно только в тестах других пакетов
- C) Доступно после `import _`
- D) Недоступно

<details><summary>Ответ</summary>

**D.** Строчная буква — не экспортируется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `x := 1` вне функции:

- A) Синтаксическая ошибка
- B) Глобальная переменная
- C) Константа
- D) Локальная для файла

<details><summary>Ответ</summary>

**A.** Краткая форма только внутри функций.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `new(42)` в Go 1.27:

- A) Канал
- B) Указатель на `int` со значением 42
- C) Срез из 42 элементов
- D) Ошибка

<details><summary>Ответ</summary>

**B.** С 1.26 `new` принимает выражение.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `CGO_ENABLED=0 go build` даёт:

- A) Интерпретируемую программу
- B) Отладочную сборку
- C) Сборку без зависимости от C-кода
- D) Отключённый сборщик мусора

<details><summary>Ответ</summary>

**C.** cgo выключен.
→ [Экспертная теория](expert.ru.md)

</details>
