---
title: "06 · Аутентификация и права: базовая теория"
lang: ru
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

# 06 · Аутентификация и права: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-forms-and-admin/basics.ru.md), [HTTP и cookie](../02-views-urls-templates/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В «Лавке чая» появились заказы, и покупатель должен видеть только свои, а вернуть деньги может только поддержка. Для этого сервер должен узнавать пользователя в каждом запросе и проверять, что ему разрешено. К концу модуля читатель умеет:

- создавать пользователей и проверять пароли;
- выполнять вход и выход;
- защищать views от посторонних;
- отличать «не вошёл», «нет права» и «чужой объект».

## Модель: паспорт и пропуск

**Аутентификация** (authentication) — проверка личности: логин и пароль. **Авторизация** (authorization) — проверка разрешения на действие.

HTTP не помнит прошлых запросов. Поэтому после входа сервер заводит **сессию** (session) — запись о посетителе у себя, а браузеру выдаёт в cookie только её случайный ключ. Это как номерок в гардеробе.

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

Две middleware делают это незаметно: `SessionMiddleware` читает сессию, `AuthenticationMiddleware` добавляет `request.user`.

## Подготовка

Модель заказа, `shop/models.py` (и пустой `shop/__init__.py`):

```python
from django.conf import settings
from django.db import models


class Order(models.Model):
    owner = models.ForeignKey(settings.AUTH_USER_MODEL, on_delete=models.CASCADE)
    total = models.IntegerField()

    class Meta:
        permissions = [("refund_order", "Can refund an order")]
```

Весь проект в файле `project.py`:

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

В обычном проекте перечисленные приложения и middleware уже включены командой `startproject`. Проверка CSRF из [модуля 05](../05-forms-and-admin/basics.ru.md) (`CsrfViewMiddleware`) здесь не подключена, чтобы запросы тестового клиента оставались короткими; в настоящем проекте она включена.

## Пароли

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

Разбор:

- `create_user` хранит не пароль, а **хэш**: алгоритм, число итераций, соль и результат.
- **Соль** — случайная добавка: у двух одинаковых паролей хэши различаются.
- `authenticate` возвращает пользователя или `None` и не говорит, что именно неверно.
- Неактивный пользователь (`is_active=False`) войти не может.
- **Валидаторы пароля** не выполняются сами в `create_user`: их вызывают формы Django или код через `validate_password`.

## Вход и защита views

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

Разбор:

- Без входа `login_required` перенаправил на страницу входа, запомнив адрес в `next`.
- После `login` пришла cookie `sessionid` с флагами `HttpOnly` (недоступна скриптам) и `SameSite=Lax`.
- Чужой заказ дал 404: выборка `owner=request.user` не находит его. Так посторонний не узнаёт, что заказ существует.
- Без права возврата — 403.
- `logout` удалил сессию.

Вход и выход приняты только методом `POST`: переход по ссылке не должен их выполнять. В настоящем проекте эти view уже есть: `django.contrib.auth.urls`.

## Когда использовать

**Встроенная аутентификация подходит** обычному сайту: вход, сессии, смена и сброс пароля уже написаны.

**Мало её одной**, когда нужен вход через корпоративный или социальный провайдер, второй фактор или токены для API.

| Способ помнить пользователя | Где состояние | Отозвать доступ |
|---|---|---|
| сессия на сервере | база или кэш | удалить запись |
| подписанный токен (JWT) | у клиента | сложно до истечения срока |
| API-ключ | база | удалить ключ |

## Попробуйте сами

<details>
<summary>Уберите `owner=request.user` из `order_detail`. Что напечатает `foreign order`?</summary>


200: Анна увидит заказ Бориса. Это уязвимость **IDOR** — доступ к объекту по перебору идентификатора.


</details>

<details>
<summary>Что изменится, если убрать `raise_exception=True`?</summary>


Вошедший пользователь без права получит перенаправление на вход (302) вместо 403.


</details>

## Ошибки новичка

- ❌ `User(password="...")` или `user.password = ...` → ✅ `create_user`, `set_password`.
- ❌ Только `login_required` на странице объекта → ✅ фильтр по владельцу.
- ❌ Разные сообщения «нет такого логина» и «неверный пароль» → ✅ одно общее.
- ❌ Выход по `GET` → ✅ `POST`.

## Итоги

- Пароли хранятся хэшами.
- Сессия связывает запросы одного пользователя.
- Вход, право и владение объектом проверяются отдельно.

**Дальше:** приложение готово по функциям; следующий шаг — отдавать данные программам, а не только людям. Об этом [модуль 07 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md)

## Источники

- [User authentication in Django](https://docs.djangoproject.com/en/6.1/topics/auth/default/)
- [Password management](https://docs.djangoproject.com/en/6.1/topics/auth/passwords/)
- [How to use sessions](https://docs.djangoproject.com/en/6.1/topics/http/sessions/)
