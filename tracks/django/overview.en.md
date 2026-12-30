---
title: "Django"
lang: en
track: django
kind: track
doc: overview
slug: django
tags: [django, python, web, orm]
versions: "Django 6.1, Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-30
---

# Django

🌐 [Русский](overview.ru.md) · **English**

## In short

Django is a batteries-included web framework for [Python](../python/overview.en.md): ORM, migrations, routing, templates, forms, authentication and an admin site. It fits when a site or an internal system over a relational database has to appear quickly. Django REST framework adds APIs on top.

**Prerequisites:** Python: modules 01–08; the basics of [SQL](../sql/overview.en.md) and HTTP.

## How to read the track

Read the modules in order: `basics` first in each, then `advanced`, `expert`, the quiz and exercises if wanted. The running example is the "Tea Shop" online store: catalogue, cart, orders.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Python | 3.12+, uv |
| Framework | Django 6.1 |
| Database | SQLite for experiments; PostgreSQL in Docker |
| Tests | `django.test`, pytest-django |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## Roadmap

The default level of detail for modules is **4** (theory and self-check, no `code/`), see [levels of detail](../../README.en.md#levels-of-detail).

### Part 1. Fundamentals

- [01 · Project and apps](modules/01-project-and-apps/overview.en.md) — `startproject`, `manage.py`, settings, the path of a request
- [02 · Views, URLs, templates](modules/02-views-urls-templates/overview.en.md) — function and class views, routes, template inheritance
- [03 · Models and migrations](modules/03-models-and-migrations/overview.en.md) — fields, relations, `makemigrations`, `migrate`
- [04 · QuerySets and queries](modules/04-querysets/overview.en.md) — laziness, filters, `F` and `Q`, aggregates
- [05 · Forms and admin](modules/05-forms-and-admin/overview.en.md) — validation, `ModelForm`, admin customisation

### Part 2. Advanced topics

- [06 · Authentication and permissions](modules/06-auth-and-permissions/overview.en.md) — users, sessions, groups, a custom user model
- [07 · Django REST framework](modules/07-rest-framework/overview.en.md) — serializers, viewsets, permissions, pagination
- [08 · Testing](modules/08-testing/overview.en.md) — `TestCase`, the test client, data factories, pytest-django
- [09 · Middleware, signals, cache](modules/09-middleware-signals-cache/overview.en.md) — the request pipeline, signals, caching levels
- [10 · Security](modules/10-security/overview.en.md) — CSRF, XSS, injection, CSP, production settings

### Part 3. Expert topics

- [11 · ORM performance](modules/11-orm-performance/overview.en.md) — N+1, `select_related`, `prefetch_related`, indexes, transactions
- [12 · Async and background tasks](modules/12-async-and-tasks/overview.en.md) — ASGI, async views, task queues
- [13 · Deployment](modules/13-deployment/overview.en.md) — WSGI and ASGI servers, static files, Docker, zero-downtime migrations

## Related tracks

- [Python](../python/overview.en.md)
- [FastAPI](../fastapi/overview.en.md)
- [SQL](../sql/overview.en.md)
- [PostgreSQL](../postgresql/overview.en.md)

## Sources

- [Django documentation](https://docs.djangoproject.com/en/6.1/)
- [Django REST framework](https://www.django-rest-framework.org/)
