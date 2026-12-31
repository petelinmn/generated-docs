---
title: "Квиз: 09 · Middleware, сигналы, кэш"
lang: ru
track: django
kind: module
doc: quiz
slug: 09-middleware-signals-cache
part: 2
tags: [django, middleware, signals, caching, cache-invalidation]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Middleware, сигналы, кэш

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая middleware последней увидит ответ?

- A) последняя в списке
- B) первая в списке
- C) любая
- D) никакая

<details>
<summary>Ответ</summary>


**B.** Обёртки вложены: внешняя первой видит запрос и последней — ответ. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Когда `get_or_set` вызовет функцию?

<details>
<summary>Ответ</summary>


Только при промахе. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Цену изменили в базе. Что покажет кэш?

<details>
<summary>Ответ</summary>


Старую, пока ключ не сбросят или не выйдет срок. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему в кэш кладут `list(...)`, а не QuerySet?

<details>
<summary>Ответ</summary>


Чтобы сохранить готовые данные явно; ленивый объект ещё ничего не прочитал. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Можно ли по кэшу решать, есть ли товар?

<details>
<summary>Ответ</summary>


Нет: он может быть устаревшим, решение принимает база. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Пришлёт ли `update()` сигнал `post_save`?

<details>
<summary>Ответ</summary>


Нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем `Vary: X-Currency`?

<details>
<summary>Ответ</summary>


Чтобы версии для разных значений заголовка хранились отдельно. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что экономит ответ 304?

<details>
<summary>Ответ</summary>


Передачу тела, а не всю работу сервера. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Поймает ли `try/except` вокруг `get_response` ошибку представления?

<details>
<summary>Ответ</summary>


Нет, вернётся ответ 500; нужен `process_exception`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасен `cache.clear()` в общем Redis?

<details>
<summary>Ответ</summary>


Удаляет все ключи базы, включая чужие. → [Экспертная теория](expert.ru.md)


</details>
