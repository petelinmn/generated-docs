---
title: "Квиз: 15 · Память и сборщик мусора"
lang: ru
track: golang
kind: module
doc: quiz
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Квиз: 15 · Память и сборщик мусора

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что покажет, что значение убежало в кучу?

- A) `go mod why`
- B) `go build -gcflags=-m`
- C) `go vet`
- D) `gofmt -d`

<details><summary>Ответ</summary>

**B.** Это отчёт компилятора.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `p := &Point{}` внутри функции, `p` наружу не уходит:

- A) Ошибка компиляции
- B) Требует `free`
- C) Может остаться на стеке
- D) Всегда в куче

<details><summary>Ответ</summary>

**C.** Решает анализ, а не синтаксис.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Меньше всего аллокаций при сборке строки в цикле:

- A) `s += w`
- B) `fmt.Sprintf("%s%s", s, w)`
- C) `strings.Join` на каждом шаге
- D) `strings.Builder` с `Grow`

<details><summary>Ответ</summary>

**D.** Буфер выделяется один раз.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `GOGC=200` по сравнению со 100:

- A) Реже сборка, больше пик памяти
- B) Чаще сборка
- C) Меньше памяти
- D) Отключает GC

<details><summary>Ответ</summary>

**A.** Цель кучи выше.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Программе не хватает памяти даже на живые данные при `GOMEMLIMIT`:

- A) `make` вернёт `nil`
- B) Предел превышается, GC занимает много CPU
- C) Паника
- D) Живые объекты удаляются

<details><summary>Ответ</summary>

**B.** Предел мягкий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После `clear(m)` память большой карты:

- A) Удваивается
- B) Переезжает на стек
- C) В основном остаётся занятой
- D) Освобождается целиком

<details><summary>Ответ</summary>

**C.** Таблицы сохраняются для повторного заполнения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Объект из `sync.Pool`:

- A) Всегда обнулён
- B) Никогда не собирается
- C) Принадлежит одной горутине навсегда
- D) Может содержать старые данные

<details><summary>Ответ</summary>

**D.** Сбрасывайте перед использованием.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Сборщик Go:

- A) Конкурентный mark-sweep без перемещения
- B) Поколенческий уплотняющий
- C) Подсчёт ссылок
- D) Только stop-the-world

<details><summary>Ответ</summary>

**A.** Объекты кучи не двигаются.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Mark assist — это:

- A) Настройка редактора
- B) Аллоцирующая горутина помогает разметке
- C) Отдельный процесс
- D) Ручной вызов `runtime.GC`

<details><summary>Ответ</summary>

**B.** Так программа не обгоняет сборщик.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Освобождать файл следует:

- A) Через `weak.Pointer`
- B) Вызовом `runtime.GC`
- C) Явным `Close`
- D) Через `AddCleanup`

<details><summary>Ответ</summary>

**C.** Момент очистки не гарантирован.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `-gcflags=-m` писал `escapes to heap` для аргумента `fmt.Println`, потому что:

- A) `fmt` написан на C
- B) Все аргументы всегда в куче
- C) Это ошибка компилятора
- D) Он передаётся как `any`

<details><summary>Ответ</summary>

**D.** Анализ не может проследить значение дальше.
→ [Экспертная теория](expert.ru.md)

</details>
