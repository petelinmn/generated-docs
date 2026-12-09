---
title: "Упражнения: персистентность"
lang: ru
track: redis
kind: module
doc: exercises
slug: 06-persistence
part: 2
tags: [redis, persistence, rdb, aof]
status: draft
updated: 2026-12-09
---

# Упражнения: персистентность

🌐 **Русский** · [English](exercises.en.md)

> Выполняйте в одноразовом контейнере: `docker run -d --name redis-p -p 6380:6379 redis:8`, затем `docker exec -it redis-p redis-cli` (см. [обзор трека](../../overview.ru.md)). Сначала попробуйте сами; подсказки и решения — под спойлерами. После работы удалите контейнер: `docker rm -f redis-p`.

## 1. Сколько потеряет сбой?

Запишите ключ, посмотрите число несохранённых записей, сохраните синхронно и посмотрите снова.

<details><summary>Подсказка</summary>

`INFO persistence` и поле `rdb_changes_since_last_save`. См. [снимки RDB](basics.ru.md#снимки-rdb).

</details>

<details><summary>Решение</summary>

```text
> SET a 1
OK
> INFO persistence
...
rdb_changes_since_last_save:1
rdb_saves:0
...
> SAVE
OK
> INFO persistence
...
rdb_changes_since_last_save:0
rdb_saves:1
...
```

Используйте `SAVE` только на тестовом экземпляре: она блокирует сервер. На настоящем берите `BGSAVE`.

</details>

## 2. Изменить правила снимков

Прочитайте текущие правила `save` и задайте правило «через 60 секунд, если изменился хотя бы 1 ключ».

<details><summary>Подсказка</summary>

`CONFIG GET save`, `CONFIG SET save "60 1"`.

</details>

<details><summary>Решение</summary>

```text
> CONFIG GET save
1) "save"
2) "3600 1 300 100 60 10000"
> CONFIG SET save "60 1"
OK
> CONFIG GET save
1) "save"
2) "60 1"
```

Изменение теряется при перезапуске, если его нет и в конфигурации (`CONFIG REWRITE` требует файл конфигурации).

</details>

## 3. Включить AOF на лету

Проверьте, включён ли AOF, включите его и подтвердите в `INFO persistence`. Затем сразу попробуйте `BGREWRITEAOF` и объясните ответ.

<details><summary>Подсказка</summary>

`CONFIG SET appendonly yes` запускает фоновое переписывание, строящее первый базовый файл. См. [файл только для добавления](basics.ru.md#файл-только-для-добавления).

</details>

<details><summary>Решение</summary>

```text
> CONFIG GET appendonly
1) "appendonly"
2) "no"
> CONFIG SET appendonly yes
OK
> INFO persistence
...
aof_enabled:1
...
> BGREWRITEAOF
(error) ERR Background append only file rewriting already in progress
```

Само включение AOF запускает переписывание, создающее базовый файл, поэтому второе сразу же отвергается. После перезапуска настройка исчезнет, если её нет в конфигурации или в команде запуска.

</details>

## 4. Выбрать политику fsync

Нельзя потерять ни одной подтверждённой записи даже при сбое питания, а замедление записей допустимо. Задайте политику и прочитайте её. Назовите значение по умолчанию и что оно может потерять.

<details><summary>Подсказка</summary>

`appendfsync`. См. [как выбирается долговечность AOF](advanced.ru.md#как-выбирается-долговечность-aof).

</details>

<details><summary>Решение</summary>

```text
> CONFIG SET appendfsync always
OK
> CONFIG GET appendfsync
1) "appendfsync"
2) "always"
```

`always` вызывает `fsync` перед ответом на каждую пачку команд, поэтому используйте конвейеры, чтобы распределить цену. По умолчанию — `everysec`, который может потерять около секунды записей после сбоя питания или ОС. Для защиты сильнее одного диска добавьте репликацию.

</details>
