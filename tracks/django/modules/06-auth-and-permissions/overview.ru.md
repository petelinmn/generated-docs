---
title: "06 · Аутентификация и права"
lang: ru
track: django
kind: module
doc: overview
slug: 06-auth-and-permissions
part: 2
levels: [1, 2, 3, 4]
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Аутентификация и права

🌐 **Русский** · [English](overview.en.md)

> Аутентификация отвечает, кто перед нами, авторизация — что этому пользователю можно. В Django есть пользователи, пароли, сессии и права из коробки.

## Коротко

Модуль разбирает хранение паролей, вход и выход, защиту views, права и группы, доступ к чужим объектам и свою модель пользователя.

## Ключевые идеи

- Пароль хранится только в виде хэша с солью.
- Вход запоминается в сессии; в cookie лежит её ключ.
- `login_required` проверяет вход, но не владельца объекта.
- Права выдают группам, а не людям по одному.
- Свою модель пользователя задают до первой миграции.

## Минимальный пример

```python
from django.conf import settings
from django.db import models


class Order(models.Model):
    owner = models.ForeignKey(settings.AUTH_USER_MODEL, on_delete=models.CASCADE)
    total = models.IntegerField()

    class Meta:
        permissions = [("refund_order", "Can refund an order")]
```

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Сайт на Django | встроенная аутентификация и сессии |
| Вход через внешнего провайдера | OpenID Connect поверх неё (сторонняя библиотека) |
| API для мобильных клиентов | токены (например, средствами Django REST framework) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пользователи, пароли, вход, сессии, `login_required` |
| [2. Продвинутая теория](advanced.ru.md) | права и группы, доступ к объектам, своя модель пользователя |
| [3. Экспертная теория](expert.ru.md) | бэкенды, кэш прав, защита сессии, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 06-auth-and-permissions level 5` |
| 6. Тесты | пока не создан — `/learn django 06-auth-and-permissions level 6` |

## Связанные материалы

- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md)
- [07 · Django REST framework (Django)](../07-rest-framework/overview.ru.md)
- [10 · Безопасность (Django)](../10-security/overview.ru.md)
- [08 · Аутентификация и авторизация (FastAPI)](../../../fastapi/modules/08-security/overview.ru.md)
