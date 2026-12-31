---
title: "Exercises: 05 · Forms and the admin"
lang: en
track: django
kind: module
doc: exercises
slug: 05-forms-and-admin
part: 1
tags: [django, forms, validation, admin, csrf]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 05 · Forms and the admin

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A price range

**Task:** a filter form with optional `low` and `high`; `low` must not exceed `high`.

<details>
<summary>Hint</summary>


`clean` and a check against `None`: zero is a valid value.


</details>

<details>
<summary>Solution</summary>


```python
import bootstrap  # noqa: F401

from django import forms
from django.core.exceptions import ValidationError


class PriceForm(forms.Form):
    low = forms.IntegerField(required=False, min_value=0)
    high = forms.IntegerField(required=False, min_value=0)

    def clean(self):
        data = super().clean()
        low, high = data.get("low"), data.get("high")
        if low is not None and high is not None and low > high:
            raise ValidationError("low must not exceed high")
        return data


for data in ({"low": "100", "high": "500"}, {"low": "500", "high": "100"}, {}):
    form = PriceForm(data)
    print(form.is_valid(), form.non_field_errors())
```

```bash
python ex1.py
```

```text
True 
False <ul class="errorlist nonfield"><li>low must not exceed high</li></ul>
True
```


</details>

## 2. An order owner

**Task:** save an order `ModelForm`, setting the current user.

<details>
<summary>Hint</summary>


`commit=False`.


</details>

<details>
<summary>Solution</summary>


```python
order = form.save(commit=False)
order.owner = request.user
order.save()
form.save_m2m()
```


</details>

## 3. A "return to sale" action

**Task:** the reverse action of `hide`.

<details>
<summary>Hint</summary>


`@admin.action` and `update`.


</details>

<details>
<summary>Solution</summary>


```python
@admin.action(description="Show selected products")
def show(self, request, queryset):
    self.message_user(request, f"Shown: {queryset.update(active=True)}")
```

Do not forget to add `"show"` to `actions`.


</details>

## 4. A reusable validator

**Task:** a price must be a multiple of 10, in a form and in a model.

<details>
<summary>Hint</summary>


A function raising `ValidationError` in `validators`.


</details>

<details>
<summary>Solution</summary>


```python
def multiple_of_ten(value):
    if value % 10:
        raise ValidationError("%(value)s is not a multiple of 10", params={"value": value})


price = models.IntegerField(validators=[multiple_of_ten])
```


</details>
