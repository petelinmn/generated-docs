---
title: "Квиз: безопасность"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: безопасность

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое логин?

<details><summary>Ответ</summary>

Принципал уровня сервера. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кому давать права?

<details><summary>Ответ</summary>

Ролям. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как проверить права пользователя из своей сессии?

<details><summary>Ответ</summary>

`EXECUTE AS USER` и `REVERT`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Ошибка 229 означает?

<details><summary>Ответ</summary>

Нет разрешения на объект. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Роль даёт `SELECT`, пользователю `DENY`. Итог?

<details><summary>Ответ</summary>

Запрещено. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Нужен ли `DELETE` на таблицу при вызове процедуры того же владельца?

<details><summary>Ответ</summary>

Нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 RLS включена, контекст не задан. Что увидит `sa`?

<details><summary>Ответ</summary>

Ничего, если предикат не делает исключения. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Отметьте верное о маскировании

- [ ] A) скрывает значения в результате
- [ ] B) шифрует данные на диске
- [ ] C) позволяет проверять значения в `WHERE`
- [ ] D) защищает от подбора

<details><summary>Ответ</summary>

**A, C.** Это не шифрование и не защита от подбора. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 От чего защищает TDE?

<details><summary>Ответ</summary>

От чтения украденных файлов и копий. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: многотенантное приложение. Как изолировать данные?

<details><summary>Ключевые пункты ответа</summary>

Отдельные базы или схемы против общего набора с RLS; кто задаёт контекст; тесты изоляции; права.

→ [Экспертная теория](expert.ru.md)

</details>
