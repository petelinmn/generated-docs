---
title: "06 · Authentication and permissions: expert"
lang: en
track: django
kind: module
doc: expert
slug: 06-auth-and-permissions
part: 2
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Authentication and permissions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Backends

`AUTHENTICATION_BACKENDS` is a list of classes. `authenticate` tries them in turn; permissions add up. Your own backend gives login by email or object permissions; a raised `PermissionDenied` stops the check.

## Sessions and cookies

| Setting | Default | Meaning |
|---|---|---|
| `SESSION_ENGINE` | database | where to store |
| `SESSION_COOKIE_AGE` | 2 weeks | lifetime |
| `SESSION_COOKIE_SECURE` | `False` | HTTPS only; enabled in production |
| `SESSION_COOKIE_HTTPONLY` | `True` | invisible to JavaScript |
| `SESSION_COOKIE_SAMESITE` | `Lax` | limits cross-site sending |
| `SESSION_EXPIRE_AT_BROWSER_CLOSE` | `False` | until the browser closes |

- `login` changes the session key: protection from session fixation.
- A password change ends the user's other sessions; to stay logged in, call `update_session_auth_hash`.
- Expired records in the database are cleaned by `clearsessions`.

## Protecting the login

Django does not limit the number of login attempts: a proxy, a third-party library or your own counter does. `python manage.py check --deploy` reminds of security settings.

## Gotchas

- Without a login `request.user` is `AnonymousUser`, not `None`; check `is_authenticated`.
- `login()` does not check the password: only the result of `authenticate` may be passed.
- The `next` parameter is checked with `url_has_allowed_host_and_scheme`, otherwise it is an open redirect.
- `SECRET_KEY` signs sessions and password reset tokens; it is rotated through `SECRET_KEY_FALLBACKS`.
- The number of hash iterations grows with Django versions; a hash is upgraded by itself on login.

## Interview questions

<details>
<summary>Authentication and authorisation?</summary>


Who it is and what they may do.


</details>

<details>
<summary>How are passwords stored?</summary>


A salted slow hash, PBKDF2 by default.


</details>

<details>
<summary>What is in the session cookie?</summary>


Only the key; the data is on the server.


</details>

<details>
<summary>What is IDOR?</summary>


Access to someone else's object by identifier due to a missing owner check.


</details>

<details>
<summary>Why did a permission not "appear" at once?</summary>


The cache on the user object.


</details>

<details>
<summary>What does `login` do?</summary>


Writes the user into the session and changes its key.


</details>

<details>
<summary>When to set a custom user model?</summary>


Before the first migration.


</details>

<details>
<summary>401, 403, 404?</summary>


Not identified; identified but not allowed; hiding existence.


</details>

<details>
<summary>How to end all sessions of a user?</summary>


Change the password or delete the session records.


</details>

<details>
<summary>Why `HttpOnly`?</summary>


So that a script during XSS cannot read the session key.


</details>

## Code review checklist

- Every view with an object checks the owner or a permission.
- Changes only by `POST` with CSRF.
- Passwords are not logged or assigned directly.
- `next` is checked.
- `Secure` cookies and HTTPS are enabled in production.

## Related materials

- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [Session security](https://docs.djangoproject.com/en/6.1/topics/http/sessions/#session-security)
- [Security in Django](https://docs.djangoproject.com/en/6.1/topics/security/)
- [Deployment checklist](https://docs.djangoproject.com/en/6.1/howto/deployment/checklist/)
