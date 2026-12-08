---
title: "Квиз: 02 · Срезы, словари, строки"
lang: ru
track: golang
kind: module
doc: quiz
slug: 02-slices-maps-strings
part: 1
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Квиз: 02 · Срезы, словари, строки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `a := [2]int{1,2}; b := a; b[0] = 9; a[0]`:

- A) Ошибка
- B) `1`
- C) `9`
- D) `0`

<details><summary>Ответ</summary>

**B.** Массив копируется.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `len([]int{1,2,3}[1:2])`:

- A) `3`
- B) `0`
- C) `1`
- D) `2`

<details><summary>Ответ</summary>

**C.** Верхняя граница не включается.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чтение отсутствующего ключа `map[string]int`:

- A) Паника
- B) `nil`
- C) Ошибка компиляции
- D) `0`

<details><summary>Ответ</summary>

**D.** Нулевое значение.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `len("é")` в UTF-8:

- A) `2`
- B) `1`
- C) `4`
- D) `0`

<details><summary>Ответ</summary>

**A.** Считаются байты.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `s := []int{1,2,3}; t := s[:2]; t = append(t, 9); s[2]`:

- A) Паника
- B) `9`
- C) `3`
- D) `2`

<details><summary>Ответ</summary>

**B.** Ёмкости хватило, массив общий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `s[1:3:3]` ограничивает:

- A) Тип элементов
- B) Число копий
- C) Ёмкость результата
- D) Длину исходного среза

<details><summary>Ответ</summary>

**C.** Следующий `append` выделит новый массив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Функция сделала `s = append(s, 1)` с параметром. У вызывающего:

- A) Новая длина
- B) `nil`
- C) Панику
- D) Прежняя длина

<details><summary>Ответ</summary>

**D.** Заголовок передан копией.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `var m map[int]int; m[1] = 1`:

- A) Паника
- B) Создаст словарь
- C) Ничего
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Нужен `make` или литерал.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `m["a"].x = 2` для `map[string]struct{x int}`:

- A) Меняет копию молча
- B) Не компилируется
- C) Меняет поле
- D) Паникует

<details><summary>Ответ</summary>

**B.** Значение не адресуемо.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какой тип не может быть ключом map?

- A) `string`
- B) `struct{ a, b int }`
- C) `[]int`
- D) `[2]int`

<details><summary>Ответ</summary>

**C.** Срезы несравнимы.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Из 100 МБ взят `data[:10]` и сохранён надолго:

- A) Останется 10 байт
- B) Память освободится сразу
- C) Срез станет копией
- D) Весь массив остаётся в памяти

<details><summary>Ответ</summary>

**D.** Используйте `slices.Clone`.
→ [Экспертная теория](expert.ru.md)

</details>
