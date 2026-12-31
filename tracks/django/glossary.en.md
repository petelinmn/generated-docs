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
