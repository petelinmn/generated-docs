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
updated: 2026-12-08
---

# Квиз: 18 · Reflect, unsafe и генерация кода

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `reflect.TypeOf(Celsius(1)).Kind()`:

- A) `interface`
- B) `float64`
- C) `Celsius`
- D) `struct`

<details><summary>Ответ</summary>

**B.** Вид — базовое устройство.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `reflect.ValueOf(t).Field(0).SetInt(1)` для структуры `t`:

- A) Ошибка компиляции
- B) Тихо ничего
- C) Паника
- D) Изменит `t`

<details><summary>Ответ</summary>

**C.** Это копия, она не изменяема.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `reflect.DeepEqual([]int{}, []int(nil))`:

- A) `true`
- B) Паника
- C) Ошибка компиляции
- D) `false`

<details><summary>Ответ</summary>

**D.** `slices.Equal` вернёт `true`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Неэкспортированное поле через `reflect`:

- A) Изменить нельзя
- B) Можно по указателю
- C) Не видно вообще
- D) Изменяется всегда

<details><summary>Ответ</summary>

**A.** Правила видимости сохраняются.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Когда выполняется `//go:generate`?

- A) При `go mod tidy`
- B) По команде `go generate`
- C) При каждом `go build`
- D) При запуске программы

<details><summary>Ответ</summary>

**B.** Это отдельный явный шаг.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Файл `x_linux.go` попадает в сборку:

- A) Только в тестах
- B) Только с тегом `x`
- C) Только для Linux
- D) Всегда

<details><summary>Ответ</summary>

**C.** Суффикс имени — ограничение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `go build` с `import "C"` без компилятора C и с `CGO_ENABLED=0`:

- A) Соберётся без C
- B) Скачает компилятор
- C) Упадёт при запуске
- D) Файл исключается, сборка не удаётся

<details><summary>Ответ</summary>

**D.** Файлы с cgo не участвуют.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Горячий путь использует `FieldByName` на каждом элементе:

- A) Кэшировать или генерировать код
- B) Добавить `unsafe` везде
- C) Увеличить `GOGC`
- D) Ничего нельзя сделать

<details><summary>Ответ</summary>

**A.** Разбор типа не должен повторяться.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `unsafe.Sizeof(x)` вычисляется:

- A) Через `reflect`
- B) При компиляции
- C) Во время выполнения
- D) Сборщиком мусора

<details><summary>Ответ</summary>

**B.** Это константное выражение.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Адрес объекта сохранён только в `uintptr`:

- A) Это безопасная ссылка
- B) Ошибка компиляции
- C) Объект может быть собран
- D) Объект закреплён

<details><summary>Ответ</summary>

**C.** Число не удерживает память.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Память от `C.CString` освобождает:

- A) Сборщик мусора
- B) `runtime.GC`
- C) Никто и это нормально
- D) `C.free` вручную

<details><summary>Ответ</summary>

**D.** Это память C.
→ [Экспертная теория](expert.ru.md)

</details>
