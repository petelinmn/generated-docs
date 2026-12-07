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
updated: 2026-12-07
---

# Квиз: 05 · Ошибки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `fmt.Errorf("read: %w", err)`:

- A) Логирует ошибку
- B) Добавляет контекст и сохраняет причину
- C) Заменяет причину
- D) Паникует

<details><summary>Ответ</summary>

**B.** Это обёртывание.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Проверить, что файл не существует:

- A) `err.Error() == "no file"`
- B) `err == nil`
- C) `errors.Is(err, fs.ErrNotExist)`
- D) `err == "not found"`

<details><summary>Ответ</summary>

**C.** Сравнение текста хрупко.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Получить `*ValidationError` из цепочки:

- A) `err.(*ValidationError)`
- B) `errors.Is(err, ValidationError)`
- C) `errors.Unwrap(err, ValidationError)`
- D) `errors.AsType[*ValidationError](err)`

<details><summary>Ответ</summary>

**D.** Утверждение типа не смотрит глубже обёртки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `errors.Join(nil, nil)`:

- A) `nil`
- B) Пустая, но не-nil ошибка
- C) Паника
- D) Две ошибки

<details><summary>Ответ</summary>

**A.** `nil` значения отбрасываются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Где работает `recover`?

- A) В `init`
- B) В отложенной функции паникующей горутины
- C) В любом месте
- D) В `main` для всех горутин

<details><summary>Ответ</summary>

**B.** Паника раскручивает свой стек.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Паника в горутине без `recover`:

- A) Превращается в ошибку
- B) Игнорируется
- C) Завершает весь процесс
- D) Завершает только горутину

<details><summary>Ответ</summary>

**C.** Это фатально для программы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Пользователь ввёл неверную дату. Правильно:

- A) `panic`
- B) `os.Exit`
- C) Игнорировать
- D) Вернуть ошибку

<details><summary>Ответ</summary>

**D.** Это ожидаемая ситуация.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `%v` вместо `%w` приводит к:

- A) `errors.Is` не найдёт причину
- B) Панике
- C) Потере сообщения
- D) Двойной обёртке

<details><summary>Ответ</summary>

**A.** Причина становится только текстом.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `log.Fatal` при открытых `defer`:

- A) Паникует
- B) Не выполняет их
- C) Выполняет все
- D) Выполняет последний

<details><summary>Ответ</summary>

**B.** Он вызывает `os.Exit`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что делает метод `Is(target error) bool` на типе ошибки?

- A) Обёртывает ошибку
- B) Нужен для `recover`
- C) Настраивает сравнение в `errors.Is`
- D) Заменяет `Error()`

<details><summary>Ответ</summary>

**C.** Так тип попадает в категорию.
→ [Экспертная теория](expert.ru.md)

</details>
