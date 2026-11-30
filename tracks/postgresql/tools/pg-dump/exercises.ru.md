---
title: "Упражнения: pg_dump"
lang: ru
track: postgresql
kind: library
doc: exercises
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Упражнения: pg_dump

🌐 **Русский** · [English](exercises.en.md)

> База `lab` с таблицей `items`.

## 1. 🟢 Посмотрите оглавление

**Задача:** сделайте архив и выведите его содержимое.

<details><summary>Решение</summary>

```bash
pg_dump -Fc -f lab.dump lab
pg_restore -l lab.dump
```

</details>

## 2. 🟡 Разнести по секциям

**Задача:** восстановите структуру, данные и индексы тремя шагами.

<details><summary>Решение</summary>

```bash
createdb staged
pg_restore -d staged --section=pre-data lab.dump
pg_restore -d staged --section=data lab.dump
pg_restore -d staged --section=post-data lab.dump
```

Индексы и ограничения находятся в `post-data` и строятся после загрузки.

</details>

## 3. 🔴 Скрипт копии

**Задача:** скрипт, делающий дамп с датой в имени и проверяющий, что архив читается.

<details><summary>Решение</summary>

```bash
set -eu
f="lab-$(date +%F).dump"
pg_dump -Fc -f "$f" lab
pg_restore -l "$f" > /dev/null
echo "ok $f"
```

Чтение оглавления не заменяет пробного восстановления.

</details>
