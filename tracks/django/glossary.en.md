---
title: "Glossary: Django"
lang: en
track: django
kind: track
doc: glossary
slug: django
tags: [django, glossary]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Glossary: Django

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Django app

<!-- match: Django app, Django apps, `AppConfig` -->

A Python package with one area of responsibility, enabled through `INSTALLED_APPS`. [More](modules/01-project-and-apps/basics.en.md)

## URLconf

<!-- match: URLconf, `urlpatterns` -->

The list of "path pattern — view" pairs Django uses to choose a handler. [More](modules/01-project-and-apps/basics.en.md)

## Django view

<!-- match: `HttpResponse` -->

A function or class that receives a request and returns a response. [More](modules/01-project-and-apps/basics.en.md)

## Path converter

<!-- match: path converter, path converters -->

A route rule (`<int:pk>`) that validates part of the path and converts it to a Python type. [More](modules/02-views-urls-templates/basics.en.md)

## Django template

<!-- match: `render`, `{% extends %}` -->

HTML with variables and tags, rendered with a context. [More](modules/02-views-urls-templates/basics.en.md)

## Template context

<!-- match: template context, context processors -->

The dictionary of values a template can use while rendering. [More](modules/02-views-urls-templates/basics.en.md)

## Django model

<!-- match: Django model, Django models, `models.Model` -->

A class that corresponds to a database table; its objects correspond to rows. [More](modules/03-models-and-migrations/basics.en.md)

## Django migration

<!-- match: `makemigrations`, `migrate`, data migration -->

A file of schema or data change operations applied in dependency order. [More](modules/03-models-and-migrations/basics.en.md)

## on_delete

<!-- match: `on_delete` -->

The rule for referencing rows when an object is deleted. [More](modules/03-models-and-migrations/advanced.en.md)

## QuerySet

<!-- match: `QuerySet`, QuerySet -->

A lazy description of a query against a Django model. [More](modules/04-querysets/basics.en.md)

## N+1

<!-- match: N+1 -->

The problem of one query for a list and one more per element. [More](modules/04-querysets/advanced.en.md)

## ModelForm

<!-- match: `ModelForm`, ModelForm -->

A Django form whose fields are built from a model. [More](modules/05-forms-and-admin/basics.en.md)

## Django admin

<!-- match: admin site, the admin -->

Ready pages for managing model objects. [More](modules/05-forms-and-admin/basics.en.md)

## Django session

<!-- match: session, sessions -->

Visitor data kept on the server, linked to a key in a cookie. [More](modules/06-auth-and-permissions/basics.en.md)

## IDOR

<!-- match: IDOR -->

Access to another's object by changing an identifier, due to a missing permission check. [More](modules/06-auth-and-permissions/basics.en.md)

## Serializer

<!-- match: serializer, serializers -->

A DRF class: turns objects into JSON and validates input. [More](modules/07-rest-framework/basics.en.md)

## Viewset

<!-- match: viewset, viewsets, `ModelViewSet` -->

A DRF class joining the operations on one resource. [More](modules/07-rest-framework/basics.en.md)

## DRF router

<!-- match: `DefaultRouter` -->

Builds operation addresses from registered viewsets. [More](modules/07-rest-framework/basics.en.md)

## Test client

<!-- match: `Client`, `self.client`, test client -->

Sends requests to a Django application without a server and a network. [More](modules/08-testing/basics.en.md)

## Data factory

<!-- match: factory, factories, `DjangoModelFactory` -->

Creates an object for a test with sensible defaults. [More](modules/08-testing/advanced.en.md)

## setUpTestData

<!-- match: `setUpTestData` -->

Preparing data once per test class. [More](modules/08-testing/basics.en.md)

## Django middleware

<!-- match: `MIDDLEWARE`, `get_response` -->

A wrapper around handling every request: it changes the request, the response, or answers by itself. [More](modules/09-middleware-signals-cache/basics.en.md)

## Signal

<!-- match: `post_save`, `pre_save`, `post_delete` -->

A notification about a model event. It does not come for `update` and `bulk_create`. [More](modules/09-middleware-signals-cache/advanced.en.md)

## on_commit

<!-- match: `on_commit` -->

Runs a function after a transaction is committed. [More](modules/09-middleware-signals-cache/advanced.en.md)

## CSRF token

<!-- match: CSRF token, `csrf_token`, `csrfmiddlewaretoken` -->

A form secret: proves that a request was sent from a page of your site. [More](modules/10-security/basics.en.md)

## XSS

<!-- match: =XSS -->

Someone else's script on your page acting on behalf of a visitor. [More](modules/10-security/basics.en.md)

## CSP

<!-- match: =CSP, `SECURE_CSP` -->

A header with the list of sources from which a browser may take scripts and other resources. [More](modules/10-security/advanced.en.md)

## Fetch mode

<!-- match: `fetch_mode`, `FETCH_PEERS`, `FETCH_RAISE` -->

What to do on access to an unfetched field: query for one object, for the whole selection, or forbid it (Django 6.1). [More](modules/11-orm-performance/basics.en.md)

## Partial index

<!-- match: partial index -->

An index over only the rows that satisfy a condition. [More](modules/11-orm-performance/advanced.en.md)

## Lost update

<!-- match: lost change, lost changes, lost update -->

Two operations read one value, and the second write erased the first. [More](modules/11-orm-performance/advanced.en.md)

## Background task

<!-- match: background task, background tasks, `enqueue` -->

Work that a separate process does after the user has been answered. [More](modules/12-async-and-tasks/basics.en.md)

## ASGI

<!-- match: =ASGI -->

A protocol between a server and a Python application with support for asynchrony and long connections. [More](modules/12-async-and-tasks/advanced.en.md)

## Idempotency

<!-- match: idempotency, idempotent -->

Repeating an operation does not change the outcome. [More](modules/12-async-and-tasks/advanced.en.md)

## WSGI

<!-- match: =WSGI -->

An agreement on how a server calls a synchronous Python application. [More](modules/13-deployment/basics.en.md)

## Gunicorn

<!-- match: =Gunicorn, `gunicorn` -->

An application server: distributes requests between worker processes with Django. [More](modules/13-deployment/basics.en.md)

## collectstatic

<!-- match: `collectstatic` -->

A command collecting the static files of all applications into one folder for a release. [More](modules/13-deployment/basics.en.md)
