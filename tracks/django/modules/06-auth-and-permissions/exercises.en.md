---
title: "Exercises: 06 · Authentication and permissions"
lang: en
track: django
kind: module
doc: exercises
slug: 06-auth-and-permissions
part: 2
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 06 · Authentication and permissions

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Two hashes

**Task:** make sure one password gives different hashes and both verify.

<details>
<summary>Hint</summary>


`make_password` and `check_password`.


</details>

<details>
<summary>Solution</summary>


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

## 2. A list of own orders

**Task:** a view showing only the logged-in user's orders.

<details>
<summary>Hint</summary>


`login_required` and a filter.


</details>

<details>
<summary>Solution</summary>


```python
@login_required
def my_orders(request):
    orders = Order.objects.filter(owner=request.user).values_list("pk", "total")
    return HttpResponse(str(list(orders)))
```


</details>

## 3. Changing the password

**Task:** change the logged-in user's password without logging them out.

<details>
<summary>Hint</summary>


`set_password` and `update_session_auth_hash`.


</details>

<details>
<summary>Solution</summary>


```python
request.user.set_password(new_password)
request.user.save()
update_session_auth_hash(request, request.user)
```

Check the old password and call `validate_password` first; the ready form is `PasswordChangeForm`.


</details>

## 4. Login by email

**Task:** your own backend accepting an email instead of a name.

<details>
<summary>Hint</summary>


Inherit `ModelBackend` and override `authenticate`.


</details>

<details>
<summary>Solution</summary>


```python
class EmailBackend(ModelBackend):
    def authenticate(self, request, username=None, password=None, **kwargs):
        user = get_user_model().objects.filter(email__iexact=username).first()
        if user and user.check_password(password) and self.user_can_authenticate(user):
            return user
        return None
```

The email must then be unique. Without a user the check is faster, which allows guessing addresses by response time.


</details>
