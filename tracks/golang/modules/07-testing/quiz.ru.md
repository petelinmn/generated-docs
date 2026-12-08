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
updated: 2026-12-08
---

# Квиз: 07 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая функция будет тестом?

- A) `func Testsum(t *testing.T)`
- B) `func TestSum(t *testing.T)`
- C) `func testSum(t *testing.T)`
- D) `func SumTest()`

<details><summary>Ответ</summary>

**B.** После `Test` — не строчная буква.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 После `t.Errorf` тест:

- A) Паникует
- B) Пропускается
- C) Продолжается
- D) Останавливается

<details><summary>Ответ</summary>

**C.** Останавливает `Fatalf`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `t.TempDir()`:

- A) Даёт постоянную папку
- B) Меняет текущую папку процесса
- C) Требует ручного удаления
- D) Даёт папку, удаляемую после теста

<details><summary>Ответ</summary>

**D.** Уборка автоматическая.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Запустить только подтест `half`:

- A) `go test -run TestDiscount/half`
- B) `go test half`
- C) `go test -sub half`
- D) `go run half`

<details><summary>Ответ</summary>

**A.** Имена разделяются `/`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Бенчмарк пишут так:

- A) `time.Since` в тесте
- B) `for b.Loop() { … }`
- C) `for { … }`
- D) `b.Run(1000000)`

<details><summary>Ответ</summary>

**B.** Число итераций выбирает пакет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найденный fuzzing вход:

- A) Отправляется на сервер
- B) Исправляется автоматически
- C) Становится постоянным регрессионным случаем
- D) Теряется

<details><summary>Ответ</summary>

**C.** Файл в `testdata/fuzz`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 В `synctest.Test` `time.Sleep(time.Hour)`:

- A) Ждёт час
- B) Паникует
- C) Игнорируется
- D) Проходит мгновенно по виртуальным часам

<details><summary>Ответ</summary>

**D.** Время виртуальное.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Проверить обработчик без сети:

- A) `httptest.NewRecorder`
- B) `http.ListenAndServe`
- C) `net.Dial`
- D) `curl`

<details><summary>Ответ</summary>

**A.** Обработчик — обычная функция.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `t.Parallel` в подтесте и `defer db.Close()` в родителе:

- A) Подтесты не запустятся
- B) База закроется до выполнения подтестов
- C) Всё в порядке
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**B.** Используйте `t.Cleanup`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Тесты в пакете `foo_test`:

- A) Не запускаются
- B) Требуют отдельной папки
- C) Видят только экспортируемое
- D) Видят всё

<details><summary>Ответ</summary>

**C.** Это внешний тестовый пакет.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `go test` повторно без изменений показывает `(cached)`. Принудить запуск:

- A) `-v`
- B) `-short`
- C) `-json`
- D) `-count=1`

<details><summary>Ответ</summary>

**D.** Кэш обходится счётчиком.
→ [Экспертная теория](expert.ru.md)

</details>
