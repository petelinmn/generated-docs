---
title: "Упражнения: 05 · Формы и админка"
lang: ru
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

# Упражнения: 05 · Формы и админка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Диапазон цен

**Задача:** форма фильтра с необязательными `low` и `high`; `low` не больше `high`.

<details>
<summary>Подсказка</summary>


`clean` и проверка на `None`: ноль — допустимое значение.


</details>

<details>
<summary>Решение</summary>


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

## 2. Владелец заказа

**Задача:** сохраните `ModelForm` заказа, проставив текущего пользователя.

<details>
<summary>Подсказка</summary>


`commit=False`.


</details>

<details>
<summary>Решение</summary>


```python
order = form.save(commit=False)
order.owner = request.user
order.save()
form.save_m2m()
```


</details>

## 3. Действие «вернуть в продажу»

**Задача:** обратное действие к `hide`.

<details>
<summary>Подсказка</summary>


`@admin.action` и `update`.


</details>

<details>
<summary>Решение</summary>


```python
@admin.action(description="Show selected products")
def show(self, request, queryset):
    self.message_user(request, f"Shown: {queryset.update(active=True)}")
```

Не забудьте добавить `"show"` в `actions`.


</details>

## 4. Переиспользуемый валидатор

**Задача:** цена должна быть кратна 10, в форме и в модели.

<details>
<summary>Подсказка</summary>


Функция, бросающая `ValidationError`, в `validators`.


</details>

<details>
<summary>Решение</summary>


```python
def multiple_of_ten(value):
    if value % 10:
        raise ValidationError("%(value)s is not a multiple of 10", params={"value": value})


price = models.IntegerField(validators=[multiple_of_ten])
```


</details>
