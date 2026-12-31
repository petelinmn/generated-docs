---
title: "10 · Security: expert"
lang: en
track: django
kind: module
doc: expert
slug: 10-security
part: 2
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## How CSRF protection works

The secret lies in the cookie `csrftoken`, and a form gets the same secret masked with random bytes, so the token looks different every time. The mask protects from the BREACH attack on compressed responses. Besides the token `Origin` is checked, and with HTTPS without it, `Referer`. At login the secret changes.

## HTTPS behind a proxy

A proxy decrypts TLS and passes the request over HTTP. For Django to know about it, `SECURE_PROXY_SSL_HEADER = ("HTTP_X_FORWARDED_PROTO", "https")` is set. The proxy must **overwrite** this header: otherwise a client forges it. Without the setting `SECURE_SSL_REDIRECT` gives an endless redirect.

## A settings reference

| Setting | What for |
|---|---|
| `ALLOWED_HOSTS` | a forged `Host` in links of letters |
| `SECRET_KEY_FALLBACKS` | changing the key without logging everyone out |
| `SECURE_HSTS_SECONDS` | the browser uses only HTTPS; hard to roll back |
| `SESSION_COOKIE_HTTPONLY` | a script cannot read the cookie (on) |
| `SECURE_CONTENT_TYPE_NOSNIFF` | forbids guessing the type (on) |
| `DATA_UPLOAD_MAX_MEMORY_SIZE` | the limit of a request body, 2.5 MB, without files |

## Gotchas

- `extra()`, `RawSQL`, `raw()` and `cursor.execute` with an f-string are all places of injections. A column name cannot be passed as a parameter: compare it with an allow list.
- `order_by(request.GET["sort"])` lets one sort by `user__password` and learn a secret from the order of rows: a list is needed.
- `filter(**request.GET.dict())` gives access to related fields in the same way.
- Escaping does not help inside `<script>` and in an attribute without quotes.
- A `ModelForm` with `fields = "__all__"` accepts the field `is_paid` as well.
- CSP with `'unsafe-inline'` for scripts protects from almost nothing.
- HSTS with `preload` and subdomains blocks a site that has a subdomain without HTTPS.

## Interview questions

<details>
<summary>What does Django protect from by itself?</summary>


XSS in templates, SQL through the ORM, CSRF, frames, guessing a hash through a slow algorithm.


</details>

<details>
<summary>What does `|safe` do?</summary>


Switches escaping off: the responsibility for the content is on the author.


</details>

<details>
<summary>Why is the ORM resistant to injections?</summary>


SQL and values are passed to the database separately.


</details>

<details>
<summary>Does an API with an `Authorization` header need a CSRF token?</summary>


No: a browser does not add this header by itself. With a cookie it does.


</details>

<details>
<summary>Why must `GET` not change data?</summary>


The token is not checked for it, and anyone may open a link, even a search engine.


</details>

<details>
<summary>What does a nonce give?</summary>


It allows a particular inline script without opening the others.


</details>

<details>
<summary>How does a signature differ from encryption?</summary>


The data is visible but cannot be changed unnoticed.


</details>

<details>
<summary>What does `DEBUG = True` reveal?</summary>


Code, paths, variables and a part of the settings on the error page.


</details>

<details>
<summary>What is IDOR?</summary>


Someone else's object by a number in the address; cured by selecting by the owner.


</details>

<details>
<summary>How to change `SECRET_KEY`?</summary>


A new key, the old one in `SECRET_KEY_FALLBACKS`, removed later.


</details>

## Code review checklist

- Every `|safe`, `mark_safe` and `csrf_exempt` is justified.
- There is no string substitution in SQL.
- Field names from a request are compared with a list.
- Objects are selected taking the owner into account.
- No secrets in the repository, `check --deploy` is a part of CI.

## Related materials

- [Authentication and permissions](../06-auth-and-permissions/overview.en.md)
- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [XSS](../../../application-security/modules/03-xss/overview.en.md)
- [Cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [Django: how CSRF protection works](https://docs.djangoproject.com/en/6.1/ref/csrf/#how-it-works)
- [Django: settings](https://docs.djangoproject.com/en/6.1/ref/settings/#security)
