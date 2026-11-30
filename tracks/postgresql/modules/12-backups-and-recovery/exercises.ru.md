---
title: "Упражнения: резервные копии"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Упражнения: резервные копии

🌐 **Русский** · [English](exercises.en.md)

> Работайте в базе `shop` из [базовой теории](basics.ru.md), внутри контейнера.

## 1. 🟢 Только структура

**Задача:** выгрузите структуру таблицы `o` без данных.

<details><summary>Подсказка</summary>

`--schema-only` и `-t`.

</details>

<details><summary>Решение</summary>

```bash
pg_dump -U postgres --schema-only -t o shop
```

В выводе есть `CREATE TABLE`, ключи и внешний ключ на `c`, но самой `c` нет.

</details>

## 2. 🟡 Восстановить всё или ничего

**Задача:** восстановите `shop.dump` в новую базу так, чтобы любая ошибка отменяла всё.

<details><summary>Подсказка</summary>

`--single-transaction`.

</details>

<details><summary>Решение</summary>

```bash
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump
createdb -U postgres -T template0 atomic
pg_restore -U postgres -d atomic --single-transaction /tmp/shop.dump
```

`--single-transaction` нельзя сочетать с `-j`.

</details>

## 3. 🟡 Проверка копии

**Задача:** снимите физическую копию и проверьте её, затем испортите один файл и проверьте снова.

<details><summary>Подсказка</summary>

Допишите байт в `PG_VERSION` копии.

</details>

<details><summary>Решение</summary>

```bash
pg_basebackup -U postgres -D /tmp/check -c fast
pg_verifybackup /tmp/check
echo x >> /tmp/check/PG_VERSION
pg_verifybackup /tmp/check
```

Вторая проверка сообщает о несовпадении размера файла и завершается с ошибкой.

</details>

## 4. 🔴 PITR по времени

**Задача:** повторите сценарий из [продвинутой теории](advanced.ru.md), но с целью по времени вместо точки восстановления.

<details><summary>Подсказка</summary>

Запишите `SELECT now()` перед «аварией».

</details>

<details><summary>Решение</summary>

Замените строку цели на `recovery_target_time = '<значение now()>'` со смещением часового пояса. Остальные шаги те же; в каталог `/tmp/restore` копируйте свежую `base`, снятую **до** этого времени. После записи времени должна быть хотя бы одна зафиксированная транзакция в архиве, иначе цель не будет достигнута.

</details>
