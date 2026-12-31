---
title: "Квиз: 11 · Redis и кэширование"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Redis и кэширование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `Get` вернул `redis.Nil`. Что делать?

- A) вернуть 500
- B) повторить запрос
- C) прочитать из базы и записать в кэш
- D) перезапустить клиента

<details>
<summary>Ответ</summary>


**C.** Это обычный промах. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Цена изменилась. В каком порядке действовать?

<details>
<summary>Ответ</summary>


База, затем удалить ключ. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем срок жизни, если ключ удаляют при изменении?

<details>
<summary>Ответ</summary>


Ограничивает ущерб, если удаление не удалось или его забыли. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Можно ли продать последнюю пачку по остатку из кэша?

<details>
<summary>Ответ</summary>


Нет: он может быть устаревшим, решает база. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем версия в имени ключа?

<details>
<summary>Ответ</summary>


Старые записи другого формата не прочтёт новая программа. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Раз в пять минут база получает всплеск одинаковых запросов. Что это?

<details>
<summary>Ответ</summary>


Давка при истечении ключа; `singleflight`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Redis недоступен, страница открывается 5 секунд. Что исправить?

<details>
<summary>Ответ</summary>


Короткие `DialTimeout` и `ReadTimeout`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Защищает ли `Pipelined` от чужих команд между своими?

<details>
<summary>Ответ</summary>


Нет, для этого `TxPipelined` или Lua. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Зачем в замке случайное значение?

<details>
<summary>Ответ</summary>


Чтобы не удалить замок, который уже взял другой. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Боты запрашивают несуществующие номера. Кэш не помогает. Почему?

<details>
<summary>Ответ</summary>


Отсутствие не кэшируется; сохраняйте его на короткий срок. → [Экспертная теория](expert.ru.md)


</details>
