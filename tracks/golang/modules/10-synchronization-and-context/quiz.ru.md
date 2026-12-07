---
title: "Квиз: 10 · Синхронизация и context"
lang: ru
track: golang
kind: module
doc: quiz
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-07
---

# Квиз: 10 · Синхронизация и context

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Повторный `mu.Lock()` в той же горутине:

- A) Игнорируется
- B) Зависает
- C) Разрешён
- D) Паникует

<details><summary>Ответ</summary>

**B.** Мьютекс не реентерабелен.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где передают контекст?

- A) Глобальной переменной
- B) Через канал
- C) Первым параметром функции
- D) Полем структуры

<details><summary>Ответ</summary>

**C.** Так принято.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 После истечения `WithTimeout` `ctx.Err()`:

- A) `context.Canceled`
- B) `nil`
- C) `io.EOF`
- D) `context.DeadlineExceeded`

<details><summary>Ответ</summary>

**D.** `Canceled` — при ручной отмене.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Дочерний контекст с таймаутом час, родительский — минута. Дочерний отменится:

- A) Через минуту
- B) Через час
- C) Никогда
- D) Сразу

<details><summary>Ответ</summary>

**A.** Родитель ограничивает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `context.WithoutCancel(ctx)`:

- A) Ставит бесконечный цикл
- B) Сохраняет значения, не отменяется вместе с родителем
- C) Удаляет значения
- D) Отменяет родителя

<details><summary>Ответ</summary>

**B.** Для работы после ответа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `sync.OnceValue` при пяти одновременных вызовах:

- A) Паника
- B) Только первый получит значение
- C) Функция выполнится один раз
- D) Пять раз

<details><summary>Ответ</summary>

**C.** Остальные ждут результат.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 В `errgroup.WithContext` одна задача вернула ошибку:

- A) Остальные принудительно убиваются
- B) `Wait` вернётся сразу, не дожидаясь
- C) Ошибка теряется
- D) Контекст отменяется

<details><summary>Ответ</summary>

**D.** Отмена кооперативная.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Метод с получателем-значением у типа с `sync.Mutex`:

- A) Блокирует копию, а не оригинал
- B) Безопасен
- C) Не компилируется
- D) Быстрее и так же корректен

<details><summary>Ответ</summary>

**A.** `go vet` предупреждает.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Объект в `sync.Pool`:

- A) Не может быть `nil`
- B) Может быть удалён сборщиком мусора
- C) Хранится вечно
- D) Принадлежит одной горутине навсегда

<details><summary>Ответ</summary>

**B.** Это не кэш с гарантиями.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Функция не проверяет `ctx.Done()`. Отмена:

- A) Вызовет панику
- B) Освободит память
- C) Не остановит её
- D) Прервёт мгновенно

<details><summary>Ответ</summary>

**C.** Отмена кооперативна.
→ [Экспертная теория](expert.ru.md)

</details>
