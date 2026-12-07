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
updated: 2026-12-07
---

# Квиз: 02 · Срезы, словари, строки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `len([]int{1,2,3}[1:2])`:

- A) `0`
- B) `1`
- C) `2`
- D) `3`

<details><summary>Ответ</summary>

**B.** Верхняя граница не включается.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чтение отсутствующего ключа `map[string]int`:

- A) `nil`
- B) Ошибка компиляции
- C) `0`
- D) Паника

<details><summary>Ответ</summary>

**C.** Нулевое значение.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `len("é")` в UTF-8:

- A) `1`
- B) `4`
- C) `0`
- D) `2`

<details><summary>Ответ</summary>

**D.** Считаются байты.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `s := []int{1,2,3}; t := s[:2]; t = append(t, 9); s[2]`:

- A) `9`
- B) `3`
- C) `2`
- D) Паника

<details><summary>Ответ</summary>

**A.** Ёмкости хватило, массив общий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `s[1:3:3]` ограничивает:

- A) Число копий
- B) Ёмкость результата
- C) Длину исходного среза
- D) Тип элементов

<details><summary>Ответ</summary>

**B.** Следующий `append` выделит новый массив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Функция сделала `s = append(s, 1)` с параметром. У вызывающего:

- A) `nil`
- B) Панику
- C) Прежняя длина
- D) Новая длина

<details><summary>Ответ</summary>

**C.** Заголовок передан копией.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `var m map[int]int; m[1] = 1`:

- A) Создаст словарь
- B) Ничего
- C) Ошибка компиляции
- D) Паника

<details><summary>Ответ</summary>

**D.** Нужен `make` или литерал.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `m["a"].x = 2` для `map[string]struct{x int}`:

- A) Не компилируется
- B) Меняет поле
- C) Паникует
- D) Меняет копию молча

<details><summary>Ответ</summary>

**A.** Значение не адресуемо.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Какой тип не может быть ключом map?

- A) `struct{ a, b int }`
- B) `[]int`
- C) `[2]int`
- D) `string`

<details><summary>Ответ</summary>

**B.** Срезы несравнимы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Из 100 МБ взят `data[:10]` и сохранён надолго:

- A) Память освободится сразу
- B) Срез станет копией
- C) Весь массив остаётся в памяти
- D) Останется 10 байт

<details><summary>Ответ</summary>

**C.** Используйте `slices.Clone`.
→ [Экспертная теория](expert.ru.md)

</details>
