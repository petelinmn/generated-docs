---
title: "Упражнения: 08 · Кэширование и конкурентность"
lang: ru
track: rest
kind: module
doc: exercises
slug: 08-caching-and-concurrency
part: 2
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 08 · Кэширование и конкурентность

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения 2 и 3 меняют сервер из [базовой теории](basics.ru.md).

## 1. 🟢 Политики кэша

**Задача:** задайте `Cache-Control` для картинки с хешем в имени, списка товаров и профиля покупателя.

<details><summary>Подсказка</summary>

Меняется ли содержимое по этому адресу и кому оно принадлежит?

</details>

<details><summary>Решение</summary>

| Ресурс | Заголовок | Почему |
|---|---|---|
| `/img/sencha.3f9a.png` | `public, max-age=31536000, immutable` | новое содержимое получит новый адрес |
| `/products` | `public, max-age=60` | минутная задержка допустима |
| `/me` | `private, no-cache` | личное, всегда перепроверять |

`immutable` определён в RFC 8246. Для особо чувствительных данных вместо `no-cache` берут `no-store`.

</details>

## 2. 🟡 Правильный If-None-Match

**Задача:** поддержать список меток, префикс `W/` и `*`.

<details><summary>Подсказка</summary>

Разбейте значение по запятым и уберите `W/`.

</details>

<details><summary>Решение</summary>

```python
def matches(header, tag):
    """Weak comparison of If-None-Match: a list of tags or *."""
    if header is None:
        return False
    if header.strip() == "*":
        return True
    return tag in (item.strip().removeprefix("W/") for item in header.split(","))
```

В `do_GET`: `if matches(self.headers.get("If-None-Match"), tag):`. Запросы с `W/"x", W/"5c4e55cb"` и с `*` получают `304`.

</details>

## 3. 🔴 If-Match: *

**Задача:** `If-Match: *` должен проходить для существующего товара.

<details><summary>Подсказка</summary>

Отсутствующий товар уже получил `404` выше.

</details>

<details><summary>Решение</summary>

```python
            if expected not in ("*", etag(product)):
                return self.problem(412, "Precondition Failed")
```

`*` означает «измени, какой бы ни была версия», то есть отказ от защиты от потерянного обновления. API, которому она обязательна, может такой запрос отклонять.

</details>
