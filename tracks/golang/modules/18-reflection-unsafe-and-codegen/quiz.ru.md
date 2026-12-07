---
title: "Квиз: 18 · Reflect, unsafe и генерация кода"
lang: ru
track: golang
kind: module
doc: quiz
slug: 18-reflection-unsafe-and-codegen
part: 3
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Квиз: 18 · Reflect, unsafe и генерация кода

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `reflect.ValueOf(t).Field(0).SetInt(1)` для структуры `t`:

- A) Тихо ничего
- B) Паника
- C) Изменит `t`
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**B.** Это копия, она не изменяема.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `reflect.DeepEqual([]int{}, []int(nil))`:

- A) Паника
- B) Ошибка компиляции
- C) `false`
- D) `true`

<details><summary>Ответ</summary>

**C.** `slices.Equal` вернёт `true`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Неэкспортированное поле через `reflect`:

- A) Можно по указателю
- B) Не видно вообще
- C) Изменяется всегда
- D) Изменить нельзя

<details><summary>Ответ</summary>

**D.** Правила видимости сохраняются.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Когда выполняется `//go:generate`?

- A) По команде `go generate`
- B) При каждом `go build`
- C) При запуске программы
- D) При `go mod tidy`

<details><summary>Ответ</summary>

**A.** Это отдельный явный шаг.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Файл `x_linux.go` попадает в сборку:

- A) Только с тегом `x`
- B) Только для Linux
- C) Всегда
- D) Только в тестах

<details><summary>Ответ</summary>

**B.** Суффикс имени — ограничение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `go build` с `import "C"` без компилятора C и с `CGO_ENABLED=0`:

- A) Скачает компилятор
- B) Упадёт при запуске
- C) Файл исключается, сборка не удаётся
- D) Соберётся без C

<details><summary>Ответ</summary>

**C.** Файлы с cgo не участвуют.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Горячий путь использует `FieldByName` на каждом элементе:

- A) Добавить `unsafe` везде
- B) Увеличить `GOGC`
- C) Ничего нельзя сделать
- D) Кэшировать или генерировать код

<details><summary>Ответ</summary>

**D.** Разбор типа не должен повторяться.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `unsafe.Sizeof(x)` вычисляется:

- A) При компиляции
- B) Во время выполнения
- C) Сборщиком мусора
- D) Через `reflect`

<details><summary>Ответ</summary>

**A.** Это константное выражение.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Адрес объекта сохранён только в `uintptr`:

- A) Ошибка компиляции
- B) Объект может быть собран
- C) Объект закреплён
- D) Это безопасная ссылка

<details><summary>Ответ</summary>

**B.** Число не удерживает память.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Память от `C.CString` освобождает:

- A) `runtime.GC`
- B) Никто и это нормально
- C) `C.free` вручную
- D) Сборщик мусора

<details><summary>Ответ</summary>

**C.** Это память C.
→ [Экспертная теория](expert.ru.md)

</details>
