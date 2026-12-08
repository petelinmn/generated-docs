---
title: "Квиз: 05 · Ошибки"
lang: ru
track: golang
kind: module
doc: quiz
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# Квиз: 05 · Ошибки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Обычное место ошибки в результатах функции:

- A) Параметр-указатель
- B) Последнее значение
- C) Первое
- D) Глобальная переменная

<details><summary>Ответ</summary>

**B.** Это соглашение.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `fmt.Errorf("read: %w", err)`:

- A) Паникует
- B) Логирует ошибку
- C) Добавляет контекст и сохраняет причину
- D) Заменяет причину

<details><summary>Ответ</summary>

**C.** Это обёртывание.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Проверить, что файл не существует:

- A) `err == "not found"`
- B) `err.Error() == "no file"`
- C) `err == nil`
- D) `errors.Is(err, fs.ErrNotExist)`

<details><summary>Ответ</summary>

**D.** Сравнение текста хрупко.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Получить `*ValidationError` из цепочки:

- A) `errors.AsType[*ValidationError](err)`
- B) `err.(*ValidationError)`
- C) `errors.Is(err, ValidationError)`
- D) `errors.Unwrap(err, ValidationError)`

<details><summary>Ответ</summary>

**A.** Утверждение типа не смотрит глубже обёртки.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `errors.Join(nil, nil)`:

- A) Две ошибки
- B) `nil`
- C) Пустая, но не-nil ошибка
- D) Паника

<details><summary>Ответ</summary>

**B.** `nil` значения отбрасываются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Где работает `recover`?

- A) В `main` для всех горутин
- B) В `init`
- C) В отложенной функции паникующей горутины
- D) В любом месте

<details><summary>Ответ</summary>

**C.** Паника раскручивает свой стек.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Паника в горутине без `recover`:

- A) Завершает только горутину
- B) Превращается в ошибку
- C) Игнорируется
- D) Завершает весь процесс

<details><summary>Ответ</summary>

**D.** Это фатально для программы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Пользователь ввёл неверную дату. Правильно:

- A) Вернуть ошибку
- B) `panic`
- C) `os.Exit`
- D) Игнорировать

<details><summary>Ответ</summary>

**A.** Это ожидаемая ситуация.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `%v` вместо `%w` приводит к:

- A) Двойной обёртке
- B) `errors.Is` не найдёт причину
- C) Панике
- D) Потере сообщения

<details><summary>Ответ</summary>

**B.** Причина становится только текстом.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `log.Fatal` при открытых `defer`:

- A) Выполняет последний
- B) Паникует
- C) Не выполняет их
- D) Выполняет все

<details><summary>Ответ</summary>

**C.** Он вызывает `os.Exit`.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что делает метод `Is(target error) bool` на типе ошибки?

- A) Заменяет `Error()`
- B) Обёртывает ошибку
- C) Нужен для `recover`
- D) Настраивает сравнение в `errors.Is`

<details><summary>Ответ</summary>

**D.** Так тип попадает в категорию.
→ [Экспертная теория](expert.ru.md)

</details>
