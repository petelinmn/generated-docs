---
title: "Упражнения: хеши, списки и множества"
lang: ru
track: redis
kind: module
doc: exercises
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, queue]
status: draft
updated: 2026-12-09
---

# Упражнения: хеши, списки и множества

🌐 **Русский** · [English](exercises.en.md)

> Выполняйте команды в `redis-cli` в контейнере `redis:8` (см. [обзор трека](../../overview.ru.md)). Сначала попробуйте сами; подсказки и решения — под спойлерами. Начинайте с `FLUSHALL` в одноразовом экземпляре.

## 1. Профиль со счётчиком входов

Сохраните профиль `p` с `name` Bob и `logins` 0. Зарегистрируйте два входа и прочитайте оба поля одной командой.

<details><summary>Подсказка</summary>

`HSET` — создать, `HINCRBY` — считать, `HMGET` — прочитать несколько полей. См. [хеши](basics.ru.md#хеши).

</details>

<details><summary>Решение</summary>

```text
> HSET p name Bob logins 0
(integer) 2
> HINCRBY p logins 1
(integer) 1
> HINCRBY p logins 1
(integer) 2
> HMGET p name logins
1) "Bob"
2) "2"
```

`HINCRBY` атомарна, поэтому одновременные входы не теряются, а остальной профиль не затрагивается.

</details>

## 2. Два последних события

Храните два самых свежих события в `recent`, новые первыми. Добавьте по очереди `a`, `b`, `c` и покажите, что остались только `c` и `b`.

<details><summary>Подсказка</summary>

`LPUSH` добавляет в голову; `LTRIM key 0 1` оставляет первые два элемента.

</details>

<details><summary>Решение</summary>

```text
> LPUSH recent a
(integer) 1
> LPUSH recent b
(integer) 2
> LPUSH recent c
(integer) 3
> LTRIM recent 0 1
OK
> LRANGE recent 0 -1
1) "c"
2) "b"
```

В приложении отправляйте `LPUSH` и `LTRIM` вместе конвейером или транзакцией (модуль 07), чтобы список оставался в пределах лимита.

</details>

## 3. Очередь, не теряющая задачу

Положите `j1` и `j2` в `jobs`. Возьмите задачу так, чтобы она не потерялась при гибели рабочего, завершите её и покажите, что осталась одна задача. Затем покажите, как возвращают зависшую задачу.

<details><summary>Подсказка</summary>

`LMOVE jobs processing LEFT RIGHT` забирает; `LREM processing 1 job` завершает; `LMOVE processing jobs RIGHT LEFT` возвращает. См. [надёжную очередь](advanced.ru.md#надёжная-очередь-на-lmove).

</details>

<details><summary>Решение</summary>

```text
> RPUSH jobs j1 j2
(integer) 2
> LMOVE jobs processing LEFT RIGHT
"j1"
> LRANGE processing 0 -1
1) "j1"
> LREM processing 1 j1
(integer) 1
> LLEN jobs
(integer) 1
> LMOVE jobs processing LEFT RIGHT
"j2"
> LMOVE processing jobs RIGHT LEFT
"j2"
> LRANGE jobs 0 -1
1) "j2"
```

Пока `j1` обрабатывается, она лежит в `processing`, так что «уборщик» может её найти и вернуть. Доставка — хотя бы один раз: обработка должна быть идемпотентной.

</details>

## 4. Публикации по двум тегам

У публикаций 1, 2, 3 есть тег `redis`; у 2, 3, 4 — `cache`. Найдите публикации с обоими тегами и посчитайте их, не передавая идентификаторы.

<details><summary>Подсказка</summary>

Множество на тег; `SINTER` и `SINTERCARD`. См. [алгебру множеств](advanced.ru.md#алгебра-множеств-для-настоящих-задач).

</details>

<details><summary>Решение</summary>

```text
> SADD tag:redis post:1 post:2 post:3
(integer) 3
> SADD tag:cache post:2 post:3 post:4
(integer) 3
> SINTER tag:redis tag:cache
1) "post:2"
2) "post:3"
> SINTERCARD 2 tag:redis tag:cache
(integer) 2
```

Порядок элементов в `SINTER` не определён. Чтобы кешировать результат, запишите его `SINTERSTORE` и задайте новому ключу TTL.

</details>
