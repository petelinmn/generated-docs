---
title: "09 · Middleware, сигналы, кэш: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 09-middleware-signals-cache
part: 2
tags: [django, middleware, signals, caching, cache-invalidation]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Middleware, сигналы, кэш: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Хуки middleware

| Метод класса | Когда |
|---|---|
| `__init__(get_response)` | один раз при запуске; `MiddlewareNotUsed` отключает |
| `__call__(request)` | каждый запрос |
| `process_view(request, view, args, kwargs)` | перед представлением, адрес уже разобран |
| `process_exception(request, exception)` | исключение в представлении |
| `process_template_response` | ответ с `render()`, до рендеринга |

Исключение из представления превращается в ответ 500 **внутри** цепочки: каждое звено обёрнуто, поэтому `get_response` не бросает его, а возвращает ответ. `try/except` вокруг `get_response` исключений представления не увидит.

## Порядок стандартных

`SecurityMiddleware` → `UpdateCacheMiddleware` → `GZipMiddleware` → `SessionMiddleware` → `CommonMiddleware` → `CsrfViewMiddleware` → `AuthenticationMiddleware` → `FetchFromCacheMiddleware`. `AuthenticationMiddleware` опирается на сессию, поэтому стоит после неё.

## Лавина промахов

Когда популярный ключ истёк, сотни запросов одновременно идут в базу (cache stampede). Приёмы:

- пересчитывает один, кто взял `cache.add("rebuild", …)`, остальные получают старое значение;
- случайная добавка к сроку жизни, чтобы ключи не истекали разом;
- пересчёт по расписанию до истечения.

## Справочник кэша

| Вызов | Что делает |
|---|---|
| `get(key, default)` | `None` неотличим от отсутствия без своего `default` |
| `set_many`, `get_many` | один сетевой вызов |
| `add` | записать, если нет |
| `incr` | атомарно в Redis; без ключа — `ValueError` |
| `touch` | продлить срок |
| `version=` | часть ключа: смена версии отменяет старое |

## Подвохи

- `cache.clear()` в Redis выполняет `FLUSHDB`: удаляет **все** ключи базы, даже чужие. `KEY_PREFIX` не спасает.
- `Vary: Accept-Language` при `USE_I18N = True` в ключ не попадает: Django берёт в него язык, выбранный `LocaleMiddleware`. Без этой middleware читатели получат страницу на чужом языке.
- Значения сохраняются через `pickle`: доступ на запись в Redis равен выполнению кода.
- `LocMemCache` при нескольких процессах даёт разные ответы от запроса к запросу.
- Исключение в получателе сигнала прерывает `save()`; `send_robust` собирает ошибки, но модели его не используют.
- `loaddata` тоже посылает сигналы, с `raw=True`: связанные объекты могут ещё не существовать.
- Middleware с синхронным кодом в асинхронном приложении заставляет Django переключать потоки.

## Вопросы с собеседований

<details>
<summary>Что такое middleware?</summary>


Обёртка вокруг обработки запроса: меняет запрос, ответ или отвечает сама.


</details>

<details>
<summary>Почему важен порядок?</summary>


Он задаёт вложенность: зависящие от сессии идут после неё, а замыкающие видят меньше.


</details>

<details>
<summary>Когда сигналы не сработают?</summary>


`update`, `bulk_create`, `bulk_update`, сырой SQL и `DB_CASCADE`.


</details>

<details>
<summary>Почему сигналы критикуют?</summary>


Поток выполнения неявный: по коду `save()` не видно, что ещё случится.


</details>

<details>
<summary>Зачем `on_commit`?</summary>


Чтобы не действовать по данным, которые откатятся, и не вернуть старое в кэш.


</details>

<details>
<summary>Как сбрасывать кэш?</summary>


Явно после изменения, версией ключа и сроком жизни как страховкой.


</details>

<details>
<summary>Что такое cache stampede?</summary>


Одновременный пересчёт после истечения; лечится блокировкой и разбросом сроков.


</details>

<details>
<summary>Чем ETag отличается от `cache_page`?</summary>


ETag экономит передачу, `cache_page` — вычисление.


</details>

<details>
<summary>Почему `LocMemCache` не годится для нескольких процессов?</summary>


У каждого своя память, сброс виден только одному.


</details>

<details>
<summary>Что нельзя кэшировать общим ключом?</summary>


Всё, что зависит от пользователя, прав или языка, если этого нет в ключе.


</details>

## Чек-лист code review

- У каждого ключа есть срок и событие сброса.
- Ключ содержит всё, от чего зависит ответ.
- Сброс выполняется в `on_commit`.
- Массовые операции не полагаются на сигналы.
- Middleware не ходит в базу без нужды.

## Связанные материалы

- [Представления, URL, шаблоны](../02-views-urls-templates/overview.ru.md)
- [Кэширование в Redis](../../../redis/modules/05-caching/overview.ru.md)
- [Кэширование в проектировании систем](../../../system-design/modules/03-caching/overview.ru.md)
- [Ошибки и middleware в FastAPI](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [Django: middleware ordering](https://docs.djangoproject.com/en/6.1/ref/middleware/#middleware-ordering)
- [Django: signals reference](https://docs.djangoproject.com/en/6.1/ref/signals/)
