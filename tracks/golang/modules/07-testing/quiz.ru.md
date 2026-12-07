---
title: "Квиз: 07 · Тестирование"
lang: ru
track: golang
kind: module
doc: quiz
slug: 07-testing
part: 1
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Квиз: 07 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 После `t.Errorf` тест:

- A) Пропускается
- B) Продолжается
- C) Останавливается
- D) Паникует

<details><summary>Ответ</summary>

**B.** Останавливает `Fatalf`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `t.TempDir()`:

- A) Меняет текущую папку процесса
- B) Требует ручного удаления
- C) Даёт папку, удаляемую после теста
- D) Даёт постоянную папку

<details><summary>Ответ</summary>

**C.** Уборка автоматическая.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Запустить только подтест `half`:

- A) `go test half`
- B) `go test -sub half`
- C) `go run half`
- D) `go test -run TestDiscount/half`

<details><summary>Ответ</summary>

**D.** Имена разделяются `/`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Бенчмарк пишут так:

- A) `for b.Loop() { … }`
- B) `for { … }`
- C) `b.Run(1000000)`
- D) `time.Since` в тесте

<details><summary>Ответ</summary>

**A.** Число итераций выбирает пакет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Найденный fuzzing вход:

- A) Исправляется автоматически
- B) Становится постоянным регрессионным случаем
- C) Теряется
- D) Отправляется на сервер

<details><summary>Ответ</summary>

**B.** Файл в `testdata/fuzz`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 В `synctest.Test` `time.Sleep(time.Hour)`:

- A) Паникует
- B) Игнорируется
- C) Проходит мгновенно по виртуальным часам
- D) Ждёт час

<details><summary>Ответ</summary>

**C.** Время виртуальное.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Проверить обработчик без сети:

- A) `http.ListenAndServe`
- B) `net.Dial`
- C) `curl`
- D) `httptest.NewRecorder`

<details><summary>Ответ</summary>

**D.** Обработчик — обычная функция.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `t.Parallel` в подтесте и `defer db.Close()` в родителе:

- A) База закроется до выполнения подтестов
- B) Всё в порядке
- C) Ошибка компиляции
- D) Подтесты не запустятся

<details><summary>Ответ</summary>

**A.** Используйте `t.Cleanup`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Тесты в пакете `foo_test`:

- A) Требуют отдельной папки
- B) Видят только экспортируемое
- C) Видят всё
- D) Не запускаются

<details><summary>Ответ</summary>

**B.** Это внешний тестовый пакет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `go test` повторно без изменений показывает `(cached)`. Принудить запуск:

- A) `-short`
- B) `-json`
- C) `-count=1`
- D) `-v`

<details><summary>Ответ</summary>

**C.** Кэш обходится счётчиком.
→ [Экспертная теория](expert.ru.md)

</details>
