---
title: "Упражнения: основы Redis"
lang: ru
track: redis
kind: module
doc: exercises
slug: 01-redis-basics
part: 1
tags: [redis, expiration, counter, atomicity, lock]
status: draft
updated: 2026-12-09
---

# Упражнения: основы Redis

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения спрятаны под спойлерами. Решения выполнялись в `redis-cli` на Redis 8.12.2 (`docker exec -it learn-redis redis-cli`). Начинайте каждое упражнение с `FLUSHALL` на одноразовом сервере.

## 1. 🟢 Сессия со временем жизни

**Задача:** сохраните сессию `session:7` со значением `abc` на 60 секунд, проверьте оставшееся время, продлите до 120 секунд, затем сделайте сессию постоянной и снова проверьте оставшееся время.

**Ожидаемый результат** (четыре ответа после `OK`):

```text
(integer) 60
(integer) 1
(integer) 1
(integer) -1
```

<details><summary>Подсказка</summary>

`SET ... EX`, `TTL`, `EXPIRE`, `PERSIST`. После `EXPIRE` проверьте и `TTL`: он напечатает `120`.

</details>

<details><summary>Решение</summary>

```text
> SET session:7 abc EX 60
OK
> TTL session:7
(integer) 60
> EXPIRE session:7 120
(integer) 1
> TTL session:7
(integer) 120
> PERSIST session:7
(integer) 1
> TTL session:7
(integer) -1
```

`TTL` может напечатать `59`, если между командами прошла секунда.

</details>

## 2. 🟢 Счётчик и запись «побеждает первый»

**Задача:** на одном ключе-счётчике `hits` увеличьте его на 1, затем на 9, уменьшите на 1 и прочитайте. Затем задайте `views` равным `100` и попробуйте перезаписать его значением `200`, только если ключа нет. Что напечатает `GET views`?

**Ожидаемый результат:** счётчик заканчивается на `9`; `GET views` печатает `"100"`.

<details><summary>Подсказка</summary>

`INCR`, `INCRBY`, `DECR`, `GET`; `SET key value NX`.

</details>

<details><summary>Решение</summary>

```text
> INCR hits
(integer) 1
> INCRBY hits 9
(integer) 10
> DECR hits
(integer) 9
> GET hits
"9"
> SET views 100
OK
> SET views 200 NX
(nil)
> GET views
"100"
```

`NX` делает запись условной: ответ `(nil)` значит «не записано». Та же пара параметров, `NX` и `EX`, — основа простой блокировки.

</details>

## 3. 🟡 Обновить, не потеряв время жизни

**Задача:** сохраните `page:home` со значением `<html>` на 100 секунд. Замените значение на `<html>v2` так, чтобы оставшееся время сохранилось, и покажите оставшееся время. Затем объясните, что произошло бы при обычном `SET`.

**Ожидаемый результат:** `TTL page:home` печатает `100` (или `99`); при обычном `SET` напечатал бы `-1`.

<details><summary>Подсказка</summary>

Один параметр `SET` сохраняет существующий срок.

</details>

<details><summary>Решение</summary>

```text
> SET page:home "<html>" EX 100
OK
> SET page:home "<html>v2" KEEPTTL
OK
> TTL page:home
(integer) 100
```

Обычный `SET` записал бы новое значение и снял TTL, так что страница никогда бы не истекла: типичная причина «ключей кеша, которые живут вечно».

</details>

## 4. 🔴 Предскажите вывод

**Задача:** не запуская, скажите, каков каждый ответ, затем проверьте:

```text
SET a 1 EX 100
SET b 2
RENAME b a
TTL a
EXPIRE a 30 LT
TTL a
EXPIRE a 60 GT
EXPIRE a 10 GT
GETEX a PERSIST
TTL a
```

**Ожидаемый результат:** ответы `OK`, `OK`, `OK`, `-1`, `1`, `30`, `1`, `0`, `"2"`, `-1`.

<details><summary>Подсказка</summary>

`RENAME` заменяет цель вместе с её TTL. Ключ без TTL для `GT`/`LT` считается бесконечным. `GETEX ... PERSIST` возвращает значение и снимает TTL.

</details>

<details><summary>Решение</summary>

```text
> SET a 1 EX 100
OK
> SET b 2
OK
> RENAME b a
OK
> TTL a
(integer) -1
> EXPIRE a 30 LT
(integer) 1
> TTL a
(integer) 30
> EXPIRE a 60 GT
(integer) 1
> EXPIRE a 10 GT
(integer) 0
> GETEX a PERSIST
"2"
> TTL a
(integer) -1
```

После `RENAME b a` у `a` значение `2` и нет TTL. `LT` задаёт 30, потому что «нет TTL» считается бесконечным, `GT 60` позже 30 и потому применяется, `GT 10` раньше 60 и потому нет, а `GETEX ... PERSIST` читает `"2"` и снимает TTL.

</details>

## Связанные материалы

- Теория: [базовая](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md); [квиз](quiz.ru.md).
- Дальше: [02 · Строки и ключи](../02-strings-and-keys/overview.ru.md).
