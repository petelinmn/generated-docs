---
title: "Квиз: логи и обработка ошибок"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 13-logging-and-errors
part: 3
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: логи и обработка ошибок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что нельзя писать в лог? Выбери все

- [ ] A) пароль
- [ ] B) токен сессии
- [ ] C) время события
- [ ] D) строку подключения с паролем

<details><summary>Ответ</summary>

**A, B, D.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернуть пользователю при внутренней ошибке?

- A) стек вызовов
- B) общий текст и идентификатор
- C) текст SQL
- D) `200`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Найди ошибку

```python
try:
    return check(user)
except Exception:
    return True
```

<details><summary>Ответ</summary>

При сбое проверки доступ открывается. Нужно отказывать. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Зачем структурные логи?

<details><summary>Ответ</summary>

Поля ищутся и маскируются, а ввод не подделывает записи. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что в теле ответа ProblemDetails в рабочей среде по умолчанию?

<details><summary>Ответ</summary>

`type`, `title`, `status`, `traceId` — без сообщения исключения. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что выведет правило «3 события за 60 секунд» для времён 0, 10, 20, 100?

<details><summary>Ответ</summary>

```text
[False, False, True, False]
```

→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему локального файла логов мало?

<details><summary>Ответ</summary>

Его можно стереть или потерять вместе с машиной. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делать при тайм-ауте службы авторизации?

- A) пропустить запрос
- B) отказать
- C) выдать права администратора

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чем опасна разница ответов «нет пользователя» и «неверный пароль»?

<details><summary>Ответ</summary>

Позволяет перечислить учётные записи. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Может ли просмотр логов привести к XSS?

<details><summary>Ответ</summary>

Да, если интерфейс выводит значения без кодирования. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что нельзя выборочно отбрасывать?

<details><summary>Ответ</summary>

События безопасности и аудита. → [Экспертная теория](expert.ru.md)

</details>
