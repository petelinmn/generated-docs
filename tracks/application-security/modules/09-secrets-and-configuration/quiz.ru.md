---
title: "Квиз: секреты и конфигурация"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: секреты и конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Ключ закоммитили и удалили следующим коммитом. Что делать первым?

- A) ничего: файла уже нет
- B) отозвать и заменить ключ
- C) переименовать репозиторий
- D) добавить файл в `.gitignore`

<details><summary>Ответ</summary>

**B.** Значение остаётся в истории и могло быть прочитано. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где держать секрет при разработке на .NET?

- A) в `appsettings.json` в git
- B) в user secrets
- C) в константе
- D) в имени ветки

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем опасна среда `Development` на рабочем сервере?

<details><summary>Ответ</summary>

Страницы ошибок показывают внутренние сообщения и стек. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что выведет `config.GetDebugView()` для ключа `Db:Password`?

<details><summary>Ответ</summary>

Значение открытым текстом вместе с именем поставщика. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что даёт управляемая идентичность?

<details><summary>Ответ</summary>

Временные токены без хранения долгоживущих секретов. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Где секрет остаётся видимым? Выбери все

- [ ] A) в `ENV` образа
- [ ] B) в аргументах процесса
- [ ] C) в JavaScript фронтенда
- [ ] D) в хранилище секретов с проверкой прав

<details><summary>Ответ</summary>

**A, B, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `nosniff`?

<details><summary>Ответ</summary>

Запрещает браузеру угадывать тип содержимого. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как заменить ключ без простоя?

<details><summary>Ответ</summary>

Временно принимать два ключа и переключить клиентов. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что не так?

```python
import os
key = os.environ.get("JWT_KEY", "dev-secret")
```

<details><summary>Ответ</summary>

Без переменной приложение молча подписывает токены известным ключом. Нужно `os.environ["JWT_KEY"]`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему токен нельзя передавать в строке запроса?

<details><summary>Ответ</summary>

URL попадает в логи, историю и `Referer`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что говорит OWASP о `X-XSS-Protection`?

<details><summary>Ответ</summary>

Не ставить или явно выключить значением `0`. → [Экспертная теория](expert.ru.md)

</details>
