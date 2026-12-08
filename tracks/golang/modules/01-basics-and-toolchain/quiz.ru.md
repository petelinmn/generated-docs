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
updated: 2026-12-08
---

# Квиз: 01 · Основы и инструменты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Значение `var s string`:

- A) `"0"`
- B) Пустая строка
- C) `nil`
- D) Не определено

<details><summary>Ответ</summary>

**B.** Нулевое значение строки — `""`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `x := 7; fmt.Println(x / 2)` выведет:

- A) `4`
- B) Ошибку компиляции
- C) `3`
- D) `3.5`

<details><summary>Ответ</summary>

**C.** Деление целых.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `var f float64 = 1.5; var n int = 2; f * n`:

- A) `3.0`
- B) `3`
- C) `2.0`
- D) Не компилируется

<details><summary>Ответ</summary>

**D.** Нужно явное преобразование.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `for i := range 3` перебирает:

- A) `0, 1, 2`
- B) `1, 2, 3`
- C) `0, 1, 2, 3`
- D) `3`

<details><summary>Ответ</summary>

**A.** Range по целому идёт от 0.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `const ( a = iota; b; c )` — значение `c`:

- A) `1`
- B) `2`
- C) `0`
- D) `3`

<details><summary>Ответ</summary>

**B.** `iota` растёт по строкам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `var x int8 = 127; x++` даст:

- A) Панику
- B) `127`
- C) `-128`
- D) `128`

<details><summary>Ответ</summary>

**C.** Переполнение заворачивается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Внутри `if` написано `v, err := f()`, а `v` объявлена снаружи. Внешняя `v`:

- A) Получит новое значение
- B) Станет `nil`
- C) Вызовет ошибку компиляции
- D) Не изменится

<details><summary>Ответ</summary>

**D.** Это новая переменная.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Имя `price.withTax` из другого пакета:

- A) Недоступно
- B) Доступно
- C) Доступно только в тестах других пакетов
- D) Доступно после `import _`

<details><summary>Ответ</summary>

**A.** Строчная буква — не экспортируется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `x := 1` вне функции:

- A) Локальная для файла
- B) Синтаксическая ошибка
- C) Глобальная переменная
- D) Константа

<details><summary>Ответ</summary>

**B.** Краткая форма только внутри функций.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `new(42)` в Go 1.27:

- A) Ошибка
- B) Канал
- C) Указатель на `int` со значением 42
- D) Срез из 42 элементов

<details><summary>Ответ</summary>

**C.** С 1.26 `new` принимает выражение.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `CGO_ENABLED=0 go build` даёт:

- A) Отключённый сборщик мусора
- B) Интерпретируемую программу
- C) Отладочную сборку
- D) Сборку без зависимости от C-кода

<details><summary>Ответ</summary>

**D.** cgo выключен.
→ [Экспертная теория](expert.ru.md)

</details>
