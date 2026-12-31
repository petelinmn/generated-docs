---
title: "06 · Authentication and permissions: advanced"
lang: en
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

# 06 · Authentication and permissions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Permissions and groups

For every model Django creates the `add`, `change`, `delete`, `view` permissions; your own are declared in `Meta.permissions`. A permission name is `<app>.<codename>`.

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

- The permission was given to a group, the user got it through the group.
- Permissions are **cached** on the user object: after a change the object is read again (in a new request it happens by itself).
- An active superuser has any permission, even a non-existent one.

| Check | Where |
|---|---|
| `user.has_perm("shop.refund_order")` | in code |
| `@permission_required` | a function view |
| `PermissionRequiredMixin` | a class view |
| `{% if perms.shop.refund_order %}` | a template |

A button hidden in a template protects nothing: the check is needed in the view.

## Object access

The standard backend does not support per-object permissions: its `has_perm(perm, obj)` returns `False`. The "owner" rule is expressed by a selection:

```python
Order.objects.filter(owner=request.user)
```

It is convenient to keep it in one place — a manager method.

## A custom user model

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

- `AUTH_USER_MODEL` is set **before the first migration**: changing it later requires a manual transfer.
- Even without extra fields a new project is better off with its own model.
- Code uses `get_user_model()`, a `ForeignKey` uses `settings.AUTH_USER_MODEL`.

## Related materials

- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [Permissions and authorization](https://docs.djangoproject.com/en/6.1/topics/auth/default/#permissions-and-authorization)
- [Customizing authentication](https://docs.djangoproject.com/en/6.1/topics/auth/customizing/)
- [Substituting a custom User model](https://docs.djangoproject.com/en/6.1/topics/auth/customizing/#substituting-a-custom-user-model)
