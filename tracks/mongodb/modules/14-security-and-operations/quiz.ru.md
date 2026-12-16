---
title: "Квиз: безопасность и эксплуатация"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
status: draft
updated: 2026-12-16
---

# Квиз: безопасность и эксплуатация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вернул запрос без пароля?

- A) Все данные
- B) Пустой список
- C) Тайм-аут
- D) `Unauthorized`

<details><summary>Ответ</summary>

**D.** Права проверяются.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Роль только для чтения?

- A) `read`
- B) `root`
- C) `readWrite`
- D) `dbOwner`

<details><summary>Ответ</summary>

**A.** Минимум.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Заменяет ли репликация бэкап?

- A) Только в Atlas
- B) Нет
- C) Да
- D) Только из трёх узлов

<details><summary>Ответ</summary>

**B.** Ошибки тоже копируются.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что защищает трафик?

- A) TTL
- B) Oplog
- C) TLS
- D) Индекс

<details><summary>Ответ</summary>

**C.** Шифрование канала.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает `mongorestore`?

- A) Делает снимок диска
- B) Мигрирует схему
- C) Чистит oplog
- D) Восстанавливает из дампа

<details><summary>Ответ</summary>

**D.** Пара к dump.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Почему reader не смог вставить?

- A) Роль только для чтения
- B) Нет коллекции
- C) Нет индекса
- D) Он root

<details><summary>Ответ</summary>

**A.** Ролевые права.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как хранить пароль приложения?

- A) В названии базы
- B) Секретом вне репозитория
- C) В коде
- D) В README

<details><summary>Ответ</summary>

**B.** Переменные окружения или vault.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Механизм по умолчанию?

- A) MD5-CR
- B) Нет
- C) SCRAM-SHA-256
- D) Basic

<details><summary>Ответ</summary>

**C.** Парольная аутентификация.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что отключают, если серверный JS не нужен?

- A) `net.tls`
- B) `replication`
- C) `storage`
- D) `security.javascriptEnabled`

<details><summary>Ответ</summary>

**D.** Меньше поверхность атаки.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что даёт Client-Side Field Level Encryption?

- A) Сервер не видит открытые значения полей
- B) Шифрует диск
- C) Шифрует только бэкапы
- D) Отменяет TLS

<details><summary>Ответ</summary>

**A.** Ключи у клиента.
→ [Экспертная](expert.ru.md)

</details>
