---
title: "Упражнения: кеширование"
lang: ru
track: redis
kind: module
doc: exercises
slug: 05-caching
part: 1
tags: [redis, caching, cache-stampede, eviction]
status: draft
updated: 2026-12-09
---

# Упражнения: кеширование

🌐 **Русский** · [English](exercises.en.md)

> Выполняйте команды в `redis-cli` в контейнере `redis:8` (см. [обзор трека](../../overview.ru.md)). Сначала попробуйте сами; подсказки и решения — под спойлерами. Начинайте с `FLUSHALL` в одноразовом экземпляре.

## 1. Блокировка, чтобы перезагружал только один запрос

Возьмите 5-секундную блокировку `lock:user:7` так, чтобы успешным был только первый из двух вызывающих, затем снимите её.

<details><summary>Подсказка</summary>

`SET key value NX PX milliseconds`. См. [лавину кеша](advanced.ru.md#лавина-кеша).

</details>

<details><summary>Решение</summary>

```text
> SET lock:user:7 1 NX PX 5000
OK
> SET lock:user:7 1 NX PX 5000
(nil)
> PTTL lock:user:7
(integer) 4999
> DEL lock:user:7
(integer) 1
```

Первый вызывающий получает `OK` и загружает данные; второй получает `(nil)` и ждёт. Если первый упадёт, блокировка истечёт сама. Безопасное снятие с токеном владельца — в [рецепте распределённой блокировки](../../recipes/distributed-lock/overview.ru.md).

</details>

## 2. Запомнить, что записи нет

Поиск пользователя 99 ничего не нашёл в базе. Закешируйте этот факт на 30 секунд.

<details><summary>Подсказка</summary>

Пустая строка с `EX 30`. См. [негативное кеширование](advanced.ru.md#негативное-кеширование).

</details>

<details><summary>Решение</summary>

```text
> SET user:99 "" EX 30
OK
> GET user:99
""
> TTL user:99
(integer) 30
```

Ваш код должен отличать пустую строку (известно, что нет) от `nil` (ещё не закешировано). Удаляйте ключ, когда запись создаётся.

</details>

## 3. Выбрать политику вытеснения

Переключите экземпляр на политику, подходящую чистому кешу, проверьте настройку и верните значение по умолчанию.

<details><summary>Подсказка</summary>

`CONFIG SET maxmemory-policy`, `CONFIG GET`. См. [что делает Redis, когда память заполнена](advanced.ru.md#что-делает-redis-когда-память-заполнена).

</details>

<details><summary>Решение</summary>

```text
> CONFIG SET maxmemory-policy allkeys-lru
OK
> CONFIG GET maxmemory-policy
1) "maxmemory-policy"
2) "allkeys-lru"
> CONFIG SET maxmemory-policy noeviction
OK
```

Политика важна только когда задан `maxmemory` (по умолчанию `0` — без лимита), поэтому настоящий кеш задаёт оба. Закрепляйте их в `redis.conf`; изменения `CONFIG SET` теряются при перезапуске, если не сохранить их через `CONFIG REWRITE`.

</details>

## 4. Посчитать долю попаданий

Сбросьте статистику, сделайте два попадания и два промаха и вычислите долю.

<details><summary>Подсказка</summary>

`CONFIG RESETSTAT`, затем `INFO stats` и найдите `keyspace_hits` и `keyspace_misses`.

</details>

<details><summary>Решение</summary>

```text
> CONFIG RESETSTAT
OK
> SET a 1
OK
> GET a
"1"
> GET a
"1"
> GET zzz
(nil)
> GET yyy
(nil)
> INFO stats
...
keyspace_hits:2
keyspace_misses:2
...
```

Доля — 2 / (2 + 2) = 50%. Эти счётчики — на сервер, а не на функцию.

</details>
