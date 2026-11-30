---
title: "Квиз: конфигурация"
lang: ru
track: postgresql
kind: recipe
doc: quiz
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [production](advanced.ru.md) · 🔴 [масштаб](expert.ru.md).

## 1. 🟢 Как записать `@` в пароле внутри URI?

- A) `@`
- B) `%40`
- C) `\@`
- D) Нельзя

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Какая переменная задаёт хост?

- A) `DBHOST`
- B) `PGHOST`
- C) `POSTGRES_SERVER`
- D) `HOST`

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟡 Роли приложения не стоит

- A) Читать данные
- B) Владеть таблицами
- C) Вставлять
- D) Иметь таймаут

<details><summary>Ответ</summary>

**B.** → [Production](advanced.ru.md)

</details>

## 4. 🟡 Вставка в таблицу с `serial` падает у `app`. Чего не хватает?

- A) `USAGE` на последовательность
- B) `SUPERUSER`
- C) `CREATE` на схему
- D) `TRUNCATE`

<details><summary>Ответ</summary>

**A.** → [Production](advanced.ru.md)

</details>

## 5. 🟡 `ALTER DEFAULT PRIVILEGES FOR ROLE migrator` действует на

- A) Все объекты всех ролей
- B) Объекты, создаваемые `migrator`
- C) Уже существующие таблицы
- D) Только базы

<details><summary>Ответ</summary>

**B.** → [Production](advanced.ru.md)

</details>

## 6. 🔴 Отметь, что ломается в режиме транзакций пулера

- [ ] A) Сессионный `SET`
- [ ] B) Временные таблицы между транзакциями
- [ ] C) Обычный `SELECT`
- [ ] D) Сессионные advisory locks

<details><summary>Ответ</summary>

**A, B, D.** → [Масштаб](expert.ru.md)

</details>

## 7. 🔴 Открытый вопрос: как ротировать пароль без простоя?

<details><summary>Ключевые пункты ответа</summary>

- Две login-роли с общими правами.
- Переключить приложение, затем сменить пароль старой.
- Помнить, что открытые соединения живут.

→ [Масштаб](expert.ru.md)

</details>
