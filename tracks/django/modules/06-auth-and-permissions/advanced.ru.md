---
title: "06 · Аутентификация и права: продвинутая теория"
lang: ru
track: django
kind: module
doc: advanced
slug: 06-auth-and-permissions
part: 2
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Аутентификация и права: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Права и группы

Для каждой модели Django создаёт права `add`, `change`, `delete`, `view`; свои объявляют в `Meta.permissions`. Имя права — `<app>.<codename>`.

```python
import project  # noqa: F401

from django.contrib.auth.models import Group, Permission, User

anna = User.objects.create_user("anna", password="x-long-password-1")
print(sorted(p.codename for p in Permission.objects.filter(content_type__app_label="shop")))
print(anna.has_perm("shop.refund_order"))

support = Group.objects.create(name="support")
support.permissions.add(Permission.objects.get(codename="refund_order"))
anna.groups.add(support)
print("same object:", anna.has_perm("shop.refund_order"))

anna = User.objects.get(pk=anna.pk)  # permissions are cached on the instance
print("reloaded:", anna.has_perm("shop.refund_order"))
print(anna.get_group_permissions())

root = User.objects.create_superuser("root", "root@example.com", "x-long-password-2")
print(root.has_perm("shop.anything_at_all"))
```

```bash
python perms.py
```

```text
['add_order', 'change_order', 'delete_order', 'refund_order', 'view_order']
False
same object: False
reloaded: True
{'shop.refund_order'}
True
```

- Право дано группе, пользователь получил его через группу.
- Права **кэшируются** на объекте пользователя: после изменения объект читают заново (в новом запросе это происходит само).
- Активный суперпользователь имеет любые права, даже несуществующие.

| Проверка | Где |
|---|---|
| `user.has_perm("shop.refund_order")` | в коде |
| `@permission_required` | функция view |
| `PermissionRequiredMixin` | класс view |
| `{% if perms.shop.refund_order %}` | шаблон |

Скрытая в шаблоне кнопка не защищает: проверка нужна в view.

## Доступ к объектам

Стандартный бэкенд не поддерживает права на отдельный объект: `has_perm(perm, obj)` у него вернёт `False`. Правило «владелец» выражают выборкой:

```python
Order.objects.filter(owner=request.user)
```

Удобно держать его в одном месте — в методе менеджера.

## Своя модель пользователя

```python
from django.contrib.auth.models import AbstractUser
from django.db import models


class User(AbstractUser):
    phone = models.CharField(max_length=20, blank=True)
```

```python
import django
from django.conf import settings

settings.configure(
    AUTH_USER_MODEL="accounts.User",
    INSTALLED_APPS=["django.contrib.auth", "django.contrib.contenttypes", "accounts"],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)
django.setup()

from django.contrib.auth import get_user_model
from django.core.management import call_command

call_command("migrate", run_syncdb=True, verbosity=0)
User = get_user_model()
user = User.objects.create_user("anna", password="green-tea-2026", phone="+1000")
print(User._meta.label, user.phone, user.check_password("green-tea-2026"))
```

```bash
python run.py
```

```text
accounts.User +1000 True
```

- `AUTH_USER_MODEL` задают **до первой миграции**: смена позже требует ручного переноса.
- Даже без лишних полей в новом проекте стоит завести свою модель.
- В коде используют `get_user_model()`, в `ForeignKey` — `settings.AUTH_USER_MODEL`.

## Связанные материалы

- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md)

## Источники

- [Permissions and authorization](https://docs.djangoproject.com/en/6.1/topics/auth/default/#permissions-and-authorization)
- [Customizing authentication](https://docs.djangoproject.com/en/6.1/topics/auth/customizing/)
- [Substituting a custom User model](https://docs.djangoproject.com/en/6.1/topics/auth/customizing/#substituting-a-custom-user-model)
