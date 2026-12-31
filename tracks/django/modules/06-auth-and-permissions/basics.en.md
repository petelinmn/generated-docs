---
title: "06 · Authentication and permissions: basics"
lang: en
track: django
kind: module
doc: basics
slug: 06-auth-and-permissions
part: 1
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Authentication and permissions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-forms-and-admin/basics.en.md), [HTTP and cookies](../02-views-urls-templates/basics.en.md) · **Time:** ~2 h

## What this module is about

"Tea Stall" now has orders, and a customer must see only their own, while only support may refund money. For that the server has to recognise the user in every request and check what is allowed. By the end of the module the reader can:

- create users and check passwords;
- perform login and logout;
- protect views from outsiders;
- tell "not logged in", "no permission" and "someone else's object" apart.

## Model: a passport and a pass

**Authentication** is checking identity: a login and a password. **Authorisation** is checking the permission for an action.

HTTP does not remember previous requests. So after a login the server creates a **session** — its own record about the visitor — and gives the browser only its random key in a cookie. It is like a cloakroom tag.

```mermaid
sequenceDiagram
  participant B as Browser
  participant S as Django
  participant D as Database
  B->>S: POST /login/ (username, password)
  S->>D: check password hash, create session
  S-->>B: Set-Cookie sessionid=...
  B->>S: GET /orders/1/ with cookie
  S->>D: load session, then user
  S-->>B: order (request.user is known)
```

Two middleware do this unnoticed: `SessionMiddleware` reads the session, `AuthenticationMiddleware` adds `request.user`.

## Setup

The order model, `shop/models.py` (and an empty `shop/__init__.py`):

```python
from django.conf import settings
from django.db import models


class Order(models.Model):
    owner = models.ForeignKey(settings.AUTH_USER_MODEL, on_delete=models.CASCADE)
    total = models.IntegerField()

    class Meta:
        permissions = [("refund_order", "Can refund an order")]
```

The whole project in the `project.py` file:

```python
import django
from django.conf import settings

settings.configure(
    SECRET_KEY="only-for-experiments",
    ROOT_URLCONF=__name__,
    ALLOWED_HOSTS=["testserver"],
    INSTALLED_APPS=[
        "django.contrib.auth", "django.contrib.contenttypes", "django.contrib.sessions", "shop",
    ],
    MIDDLEWARE=[
        "django.contrib.sessions.middleware.SessionMiddleware",
        "django.contrib.auth.middleware.AuthenticationMiddleware",
    ],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)
django.setup()

from django.contrib.auth import authenticate, login, logout
from django.contrib.auth.decorators import login_required, permission_required
from django.core.management import call_command
from django.http import HttpResponse
from django.shortcuts import get_object_or_404
from django.urls import path
from django.views.decorators.http import require_POST

from shop.models import Order

call_command("migrate", run_syncdb=True, verbosity=0)


@require_POST
def sign_in(request):
    user = authenticate(request, username=request.POST.get("username"), password=request.POST.get("password"))
    if user is None:
        return HttpResponse("wrong username or password", status=401)
    login(request, user)
    return HttpResponse("ok")


@require_POST
def sign_out(request):
    logout(request)
    return HttpResponse("bye")


@login_required
def order_detail(request, pk):
    order = get_object_or_404(Order, pk=pk, owner=request.user)
    return HttpResponse(f"order {order.pk}: {order.total}")


@permission_required("shop.refund_order", raise_exception=True)
def refund(request, pk):
    return HttpResponse("refunded")


urlpatterns = [
    path("login/", sign_in),
    path("logout/", sign_out),
    path("orders/<int:pk>/", order_detail),
    path("orders/<int:pk>/refund/", refund),
]
```

In an ordinary project the listed applications and middleware are already enabled by `startproject`. The CSRF check from [module 05](../05-forms-and-admin/basics.en.md) (`CsrfViewMiddleware`) is left out here to keep the test client requests short; a real project has it enabled.

## Passwords

```python
import project  # noqa: F401

from django.contrib.auth import authenticate
from django.contrib.auth.models import User
from django.contrib.auth.password_validation import validate_password
from django.core.exceptions import ValidationError

anna = User.objects.create_user("anna", "anna@example.com", "green-tea-2026")
algorithm, iterations, salt, digest = anna.password.split("$")
print(algorithm, iterations, len(salt), len(digest))
print(anna.check_password("green-tea-2026"), anna.check_password("black-tea"))
print(authenticate(username="anna", password="green-tea-2026"))
print(authenticate(username="anna", password="wrong"))

anna.is_active = False
anna.save()
print("inactive:", authenticate(username="anna", password="green-tea-2026"))

from django.conf import settings

settings.AUTH_PASSWORD_VALIDATORS = [
    {"NAME": "django.contrib.auth.password_validation.MinimumLengthValidator"},
    {"NAME": "django.contrib.auth.password_validation.CommonPasswordValidator"},
]
try:
    validate_password("12345")
except ValidationError as error:
    print(error.messages)
```

```bash
python users.py
```

```text
pbkdf2_sha256 1500000 22 44
True False
anna
None
inactive: None
['This password is too short. It must contain at least 8 characters.', 'This password is too common.']
```

Walkthrough:

- `create_user` stores not the password but a **hash**: the algorithm, the number of iterations, the salt and the result.
- A **salt** is a random addition: two equal passwords have different hashes.
- `authenticate` returns a user or `None` and does not say what exactly is wrong.
- An inactive user (`is_active=False`) cannot log in.
- **Password validators** do not run by themselves in `create_user`: Django forms call them, or code does through `validate_password`.

## Login and protecting views

```python
import logging

from project import Order

from django.contrib.auth.models import User
from django.test import Client

logging.disable(logging.WARNING)

anna = User.objects.create_user("anna", password="green-tea-2026")
boris = User.objects.create_user("boris", password="black-tea-2026")
mine = Order.objects.create(owner=anna, total=450)
other = Order.objects.create(owner=boris, total=900)

client = Client()
response = client.get(f"/orders/{mine.pk}/")
print(response.status_code, response["Location"])
print(client.post("/login/", {"username": "anna", "password": "nope"}).status_code)

response = client.post("/login/", {"username": "anna", "password": "green-tea-2026"})
cookie = response.cookies["sessionid"]
print(response.status_code, len(cookie.value), cookie["httponly"], cookie["samesite"])
print(client.session["_auth_user_id"] == str(anna.pk))

print(client.get(f"/orders/{mine.pk}/").content.decode())
print("foreign order:", client.get(f"/orders/{other.pk}/").status_code)
print("refund:", client.get(f"/orders/{mine.pk}/refund/").status_code)

client.post("/logout/")
print("after logout:", client.get(f"/orders/{mine.pk}/").status_code)
```

```bash
python web.py
```

```text
302 /accounts/login/?next=/orders/1/
401
200 32 True Lax
True
order 1: 450
foreign order: 404
refund: 403
after logout: 302
```

Walkthrough:

- Without a login `login_required` redirected to the login page, remembering the address in `next`.
- After `login` a `sessionid` cookie arrived with the `HttpOnly` (unavailable to scripts) and `SameSite=Lax` flags.
- Someone else's order gave 404: the selection `owner=request.user` does not find it. So an outsider does not learn that the order exists.
- Without the refund permission the answer is 403.
- `logout` removed the session.

Login and logout are accepted by `POST` only: following a link must not perform them. In a real project these views already exist: `django.contrib.auth.urls`.

## When to use

**The built-in authentication fits** an ordinary site: login, sessions, password change and reset are already written.

**It is not enough alone** when login through a corporate or social provider, a second factor or API tokens are needed.

| Way to remember a user | Where the state is | Revoking access |
|---|---|---|
| a server session | database or cache | delete the record |
| a signed token (JWT) | at the client | hard until it expires |
| an API key | database | delete the key |

## Try it yourself

<details>
<summary>Remove `owner=request.user` from `order_detail`. What does `foreign order` print?</summary>


200: Anna sees Boris's order. This is the **IDOR** vulnerability — access to an object by guessing its identifier.


</details>

<details>
<summary>What changes if `raise_exception=True` is removed?</summary>


A logged-in user without the permission gets a redirect to login (302) instead of 403.


</details>

## Beginner mistakes

- ❌ `User(password="...")` or `user.password = ...` → ✅ `create_user`, `set_password`.
- ❌ Only `login_required` on an object page → ✅ filter by owner.
- ❌ Different messages "no such login" and "wrong password" → ✅ one common message.
- ❌ Logout by `GET` → ✅ `POST`.

## Summary

- Passwords are stored as hashes.
- A session links the requests of one user.
- Login, permission and object ownership are checked separately.

**Next:** the application is complete in features; the next step is serving data to programs, not only to people. That is [module 07 in the roadmap](../../overview.en.md).

## Related materials

- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [User authentication in Django](https://docs.djangoproject.com/en/6.1/topics/auth/default/)
- [Password management](https://docs.djangoproject.com/en/6.1/topics/auth/passwords/)
- [How to use sessions](https://docs.djangoproject.com/en/6.1/topics/http/sessions/)
