---
title: "Квиз: репликация"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: репликация

🌐 **Русский** · [English](quiz.en.md)

> Отметка показывает уровень: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что передаёт физическая репликация?

- A) SQL-команды
- B) Изменения WAL
- C) Дамп таблиц
- D) Только индексы

<details><summary>Ответ</summary>

**B.** SQL не пересылается (A), дамп — это бэкап (C).

→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт `INSERT` на физическом standby?

- A) Успех
- B) Ошибку о read-only транзакции
- C) Перенаправится на primary
- D) Встанет в очередь

<details><summary>Ответ</summary>

**B.** Standby только читает.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Режим по умолчанию?

- A) Асинхронный
- B) Синхронный
- C) Кворумный
- D) Репликации нет и настроить нельзя

<details><summary>Ответ</summary>

**A.** `synchronous_standby_names` пуст.

→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Спасёт ли реплика от `DROP TABLE`?

- A) Да
- B) Нет, он повторится на реплике
- C) Только синхронная
- D) Только логическая всегда

<details><summary>Ответ</summary>

**B.** Физическая реплика повторяет всё. Нужны бэкапы.

→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что означает `sync_state = sync`?

- A) Реплика догнала навсегда
- B) `COMMIT` ждёт подтверждения от этого standby
- C) Это логическая реплика
- D) Слот отключён

<details><summary>Ответ</summary>

**B.**

→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Отметь всё, что НЕ реплицируется логически

- [ ] A) DDL
- [ ] B) Значения последовательностей
- [ ] C) `TRUNCATE`
- [ ] D) Большие объекты

<details><summary>Ответ</summary>

**A, B, D.** `TRUNCATE` реплицируется.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Неактивный слот приводит к

- A) Удалению старого WAL
- B) Накоплению WAL
- C) Остановке чтения
- D) Ничему

<details><summary>Ответ</summary>

**B.** WAL хранится для потребителя.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найди ошибку: на издателе выполнили `ALTER TABLE t ADD COLUMN c int` и сразу начали писать в `c`.

<details><summary>Ответ</summary>

DDL не реплицируется: подписка встанет с ошибкой об отсутствующем столбце. Сначала добавить столбец на подписчике.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что нужно для `UPDATE` в публикации?

- A) Replica identity
- B) `FOR ALL TABLES`
- C) Синхронный режим
- D) Суперпользователь у каждого писателя

<details><summary>Ответ</summary>

**A.** Обычно это первичный ключ.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Ожидание синхронной реплики отменили. Транзакция:

- A) Откатилась
- B) Зафиксирована локально
- C) Зависла навсегда
- D) Зафиксирована на standby

<details><summary>Ответ</summary>

**B.** Об этом говорит `DETAIL` предупреждения.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что требуется для `pg_rewind`?

- A) `wal_log_hints` или контрольные суммы
- B) `wal_level=logical`
- C) Синхронная репликация
- D) Пустой кластер

<details><summary>Ответ</summary>

**A.**

→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос: запросы на standby отменяются из-за конфликта восстановления. Что делать?

<details><summary>Ключевые пункты ответа</summary>

- Причина: `VACUUM` на primary убрал нужные запросу версии.
- `max_standby_streaming_delay` — ценой отставания.
- `hot_standby_feedback` — ценой раздувания на primary.
- Отдельная реплика для долгих отчётов.

→ [Экспертная теория](expert.ru.md)

</details>
