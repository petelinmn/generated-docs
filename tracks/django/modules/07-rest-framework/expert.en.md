---
title: "07 · Django REST framework: expert"
lang: en
track: django
kind: module
doc: expert
slug: 07-rest-framework
part: 2
tags: [django, django-rest-framework, rest-api, serialization, pagination]
versions: "Django 6.1, Django REST framework 3.18; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Django REST framework: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The path of a request

`dispatch` → parsing the body by `Content-Type` (**parsers**) → authentication → permissions → throttling → the method → serialization → choosing the response format (**renderers**). `exception_handler` turns the exceptions `APIException`, `Http404` and `PermissionDenied` into a response; the others give a 500.

| Class | What it gives |
|---|---|
| `APIView` | the methods `get`, `post` by hand |
| `GenericAPIView` | `queryset`, `serializer_class`, pages |
| `ListCreateAPIView` and others | ready pairs of operations |
| `ModelViewSet` | all operations, `@action` for your own |

## Validation in order

1. a field: the type and validators;
2. `validate_<field>`;
3. class validators (`UniqueTogetherValidator`);
4. `validate(self, data)` for rules between fields.

`serializer.data` before `is_valid()` and `validated_data` after it are different things. DRF does not call the model's `clean()`: its rules must be repeated or moved into a shared function.

## Limits and versions

`DEFAULT_THROTTLE_RATES = {"user": "100/min"}` counts requests in the Django cache: with an in-memory cache every process has its own counter, Redis is needed. The version is taken from the address (`NamespaceVersioning`) or a header; `request.version` is available in a view.

`drf-spectacular` builds an OpenAPI description: the command is `python manage.py spectacular --file schema.yml`.

> ⚠️ Verify: `drf-spectacular`, `django-filter` and simplejwt were not run in the module.

## Gotchas

- `UniqueValidator` checks with a query before saving: two simultaneous `POST`s both pass, and the second fails with `IntegrityError` → 500. Catch it and return 400.
- A class-level `queryset` is evaluated anew for every request, but `timezone.now()` in it is computed once at the start.
- A `SerializerMethodField` with a query inside is a hidden N+1.
- `PUT` without an optional field keeps the old value and does not clear it.
- `DecimalField` is given as a string so as not to lose precision (`COERCE_DECIMAL_TO_STRING`).
- The browsable API in production reveals too much and loads related objects into drop-down lists: leave only JSON.

## Interview questions

<details>
<summary>What does a serializer do?</summary>


Converts objects into plain data and validates input.


</details>

<details>
<summary>How does an `APIView` differ from a viewset?</summary>


The former describes HTTP methods, the latter actions on a resource, and a router builds the addresses.


</details>

<details>
<summary>Where are object permissions checked?</summary>


In `get_object()`; a list needs a filtered `queryset`.


</details>

<details>
<summary>403 or 404 for someone else's object?</summary>


404 if the very fact of existence is secret.


</details>

<details>
<summary>How to avoid N+1?</summary>


`select_related` and `prefetch_related` in `get_queryset`, a test for the number of queries.


</details>

<details>
<summary>What is dangerous about `fields = "__all__"`?</summary>


New model fields get into the API by themselves.


</details>

<details>
<summary>How to accept nested objects?</summary>


Override `create`/`update` in a transaction, or use separate addresses.


</details>

<details>
<summary>Why is uniqueness needed in the database as well?</summary>


The check in a serializer does not protect from simultaneous requests.


</details>

<details>
<summary>How to change an API without breaking clients?</summary>


Add optional things, use versions for the incompatible, announce a shutdown date.


</details>

<details>
<summary>When is DRF superfluous?</summary>


A couple of simple responses or a service without Django models.


</details>

## Code review checklist

- Fields are listed, service ones are read-only.
- Foreign objects are filtered out in `get_queryset`.
- The number of queries does not grow with the number of rows.
- There are pages and a limit on their size.
- Rules between fields and uniqueness are checked.

## Related materials

- [Authentication and permissions](../06-auth-and-permissions/overview.en.md)
- [Querysets](../04-querysets/overview.en.md)
- [Pydantic models](../../../fastapi/modules/03-pydantic-models/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [DRF: validators](https://www.django-rest-framework.org/api-guide/validators/)
- [DRF: throttling](https://www.django-rest-framework.org/api-guide/throttling/)
- [DRF: exceptions](https://www.django-rest-framework.org/api-guide/exceptions/)
