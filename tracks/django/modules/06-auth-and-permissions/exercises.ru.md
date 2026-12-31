---
title: "Упражнения: 06 · Аутентификация и права"
lang: ru
track: django
kind: module
doc: exercises
slug: 06-auth-and-permissions
part: 1
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 06 · Аутентификация и права

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Два хэша

**Задача:** убедитесь, что один пароль даёт разные хэши, и оба проверяются.

<details>
<summary>Подсказка</summary>


`make_password` и `check_password`.


</details>

<details>
<summary>Решение</summary>


```python
import project  # noqa: F401

from django.contrib.auth.hashers import check_password, make_password

first, second = make_password("tea"), make_password("tea")
print(first != second, check_password("tea", first), check_password("tea", second))
```

```bash
python ex1.py
```

```text
True True True
```


</details>

## 2. Список своих заказов

**Задача:** view, показывающий только заказы вошедшего пользователя.

<details>
<summary>Подсказка</summary>


`login_required` и фильтр.


</details>

<details>
<summary>Решение</summary>


```python
@login_required
def my_orders(request):
    orders = Order.objects.filter(owner=request.user).values_list("pk", "total")
    return HttpResponse(str(list(orders)))
```


</details>

## 3. Смена пароля

**Задача:** смените пароль вошедшего пользователя, не разлогинив его.

<details>
<summary>Подсказка</summary>


`set_password` и `update_session_auth_hash`.


</details>

<details>
<summary>Решение</summary>


```python
request.user.set_password(new_password)
request.user.save()
update_session_auth_hash(request, request.user)
```

Перед этим проверьте старый пароль и вызовите `validate_password`; готовая форма — `PasswordChangeForm`.


</details>

## 4. Вход по почте

**Задача:** свой бэкенд, принимающий почту вместо имени.

<details>
<summary>Подсказка</summary>


Наследуйте `ModelBackend` и переопределите `authenticate`.


</details>

<details>
<summary>Решение</summary>


```python
class EmailBackend(ModelBackend):
    def authenticate(self, request, username=None, password=None, **kwargs):
        user = get_user_model().objects.filter(email__iexact=username).first()
        if user and user.check_password(password) and self.user_can_authenticate(user):
            return user
        return None
```

Почта при этом должна быть уникальной. Без пользователя проверка быстрее, что позволяет угадывать адреса по времени ответа.


</details>
