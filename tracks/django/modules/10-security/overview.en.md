---
title: "10 · Security"
lang: en
track: django
kind: module
doc: overview
slug: 10-security
part: 2
levels: [1, 2, 3, 4]
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Security

🌐 [Русский](overview.ru.md) · **English**

> By default Django closes XSS, SQL injection, CSRF and showing in someone else's frame. Holes appear where the protection is bypassed: `|safe`, SQL from f-strings, `csrf_exempt`, `DEBUG = True`.

## In short

The module shows attacks on a training shop, protection from them, CSP, checking redirects and settings for production.

## Key ideas

- Templates escape everything until asked not to.
- Values in SQL are passed as parameters.
- A changing request demands a secret form token.
- CSP limits the damage if XSS happened anyway.
- `check --deploy` lists forgotten settings.

## Minimal example

```python
import project  # noqa: F401

from django.template import Context, Template
from django.utils.html import format_html, json_script

note = "<script>steal()</script>"
context = Context({"note": note, "url": "javascript:steal()"})
print(Template("<p>{{ note }}</p>").render(context))
print(Template("<p>{{ note|safe }}</p>").render(context))
print(Template('<a href="{{ url }}">site</a>').render(context))
print(format_html("<b>{}</b>", note))
print(json_script({"note": note}, "data"))
```

## When to use it and when not

| Threat | Who is responsible |
|---|---|
| XSS in a template, SQL through the ORM, CSRF | Django |
| someone else's object by a number in the address | your permission check |
| a `javascript:` link in data | your check |
| guessing passwords | a rate limit |
| vulnerable packages | updates and `pip-audit` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | XSS, SQL injection, CSRF: what Django closes by itself |
| [2. Advanced](advanced.en.md) | CSP, redirects, uploads, signatures, `check --deploy` |
| [3. Expert](expert.en.md) | how CSRF works, HTTPS behind a proxy, a settings reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 10-security level 5` |
| 6. Tests | not created yet — `/learn django 10-security level 6` |

## Related materials

- [Authentication and permissions](../06-auth-and-permissions/overview.en.md)
- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [XSS](../../../application-security/modules/03-xss/overview.en.md)
- [Cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)
