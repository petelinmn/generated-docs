---
title: "09 · Middleware, signals, cache: expert"
lang: en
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

# 09 · Middleware, signals, cache: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Middleware hooks

| Class method | When |
|---|---|
| `__init__(get_response)` | once at the start; `MiddlewareNotUsed` switches it off |
| `__call__(request)` | every request |
| `process_view(request, view, args, kwargs)` | before the view, the address is already resolved |
| `process_exception(request, exception)` | an exception in the view |
| `process_template_response` | a response with `render()`, before rendering |

An exception from a view becomes a 500 response **inside** the chain: every link is wrapped, so `get_response` does not raise it but returns a response. A `try/except` around `get_response` does not see the exceptions of a view.

## The order of the standard ones

`SecurityMiddleware` → `UpdateCacheMiddleware` → `GZipMiddleware` → `SessionMiddleware` → `CommonMiddleware` → `CsrfViewMiddleware` → `AuthenticationMiddleware` → `FetchFromCacheMiddleware`. `AuthenticationMiddleware` relies on the session and therefore stands after it.

## An avalanche of misses

When a popular key has expired, hundreds of requests go to the database at once (a cache stampede). Techniques:

- only the one who took `cache.add("rebuild", …)` recomputes, the others get the old value;
- a random addition to the lifetime so that keys do not expire together;
- recomputing on a schedule before expiry.

## A cache reference

| Call | What it does |
|---|---|
| `get(key, default)` | `None` is indistinguishable from absence without your own `default` |
| `set_many`, `get_many` | one network call |
| `add` | write if there is none |
| `incr` | atomic in Redis; without a key it is a `ValueError` |
| `touch` | prolong the lifetime |
| `version=` | a part of the key: changing the version cancels the old |

## Gotchas

- `cache.clear()` in Redis runs `FLUSHDB`: it removes **all** keys of the database, even someone else's. `KEY_PREFIX` does not help.
- With `USE_I18N = True`, `Vary: Accept-Language` does not get into the key: Django puts the language chosen by `LocaleMiddleware` there. Without this middleware readers get a page in someone else's language.
- Values are stored through `pickle`: write access to Redis equals running code.
- `LocMemCache` with several processes gives different answers from request to request.
- An exception in a signal receiver interrupts `save()`; `send_robust` collects errors, but models do not use it.
- `loaddata` also sends signals, with `raw=True`: related objects may not exist yet.
- Middleware with synchronous code in an asynchronous application makes Django switch threads.

## Interview questions

<details>
<summary>What is middleware?</summary>


A wrapper around request handling: it changes the request, the response, or answers by itself.


</details>

<details>
<summary>Why does the order matter?</summary>


It defines the nesting: those depending on the session go after it, and the closing ones see less.


</details>

<details>
<summary>When do signals not fire?</summary>


`update`, `bulk_create`, `bulk_update`, raw SQL and `DB_CASCADE`.


</details>

<details>
<summary>Why are signals criticized?</summary>


The flow is implicit: the code of `save()` does not show what else will happen.


</details>

<details>
<summary>Why `on_commit`?</summary>


In order not to act on data that is rolled back and not to return the old into the cache.


</details>

<details>
<summary>How to drop a cache?</summary>


Explicitly after a change, with a key version, and with a lifetime as insurance.


</details>

<details>
<summary>What is a cache stampede?</summary>


Simultaneous recomputation after expiry; cured with a lock and a spread of lifetimes.


</details>

<details>
<summary>How does an ETag differ from `cache_page`?</summary>


An ETag saves the transfer, `cache_page` the computation.


</details>

<details>
<summary>Why is `LocMemCache` not suitable for several processes?</summary>


Each has its own memory, dropping is visible to only one.


</details>

<details>
<summary>What must not be cached under a shared key?</summary>


Everything that depends on the user, permissions or language, if it is not in the key.


</details>

## Code review checklist

- Every key has a lifetime and a dropping event.
- A key contains everything the response depends on.
- Dropping runs in `on_commit`.
- Bulk operations do not rely on signals.
- Middleware does not go to the database without need.

## Related materials

- [Views, URLs, templates](../02-views-urls-templates/overview.en.md)
- [Caching in Redis](../../../redis/modules/05-caching/overview.en.md)
- [Caching in system design](../../../system-design/modules/03-caching/overview.en.md)
- [Errors and middleware in FastAPI](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [Django: middleware ordering](https://docs.djangoproject.com/en/6.1/ref/middleware/#middleware-ordering)
- [Django: signals reference](https://docs.djangoproject.com/en/6.1/ref/signals/)
