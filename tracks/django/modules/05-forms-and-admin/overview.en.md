---
title: "05 · Forms and the admin"
lang: en
track: django
kind: module
doc: overview
slug: 05-forms-and-admin
part: 1
levels: [1, 2, 3, 4]
tags: [django, forms, validation, admin, csrf]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Forms and the admin

🌐 [Русский](overview.ru.md) · **English**

> A form describes what data is expected, checks it and turns strings from a request into Python values. The admin builds a control panel from the models.

## In short

The module covers `Form` and `ModelForm`, custom validation, processing a form in a view with CSRF protection and configuring the admin.

## Key ideas

- User data is read only from `cleaned_data` after `is_valid()`.
- `ModelForm` takes fields and checks from the model.
- A successful `POST` is followed by a redirect.
- `{% csrf_token %}` is mandatory in every `POST` form.
- The admin is a tool for your own staff, not a public site.

## Minimal example

```python
import django
from django.conf import settings

settings.configure(INSTALLED_APPS=[], USE_I18N=False)
django.setup()
```

```python
import bootstrap  # noqa: F401

from django import forms


class OrderForm(forms.Form):
    email = forms.EmailField()
    product = forms.ChoiceField(choices=[("sencha", "Sencha"), ("assam", "Assam")])
    quantity = forms.IntegerField(min_value=1, max_value=10)
    comment = forms.CharField(required=False, max_length=200)


good = OrderForm({"email": "anna@example.com", "product": "sencha", "quantity": "2"})
print(good.is_valid())
print(good.cleaned_data)

bad = OrderForm({"email": "anna", "product": "puer", "quantity": "50"})
print(bad.is_valid())
for field, errors in bad.errors.items():
    print(field, list(errors))

print(OrderForm().is_bound, bad.is_bound)
print(str(bad["quantity"]))
```

```bash
python forms_basic.py
```

```text
True
{'email': 'anna@example.com', 'product': 'sencha', 'quantity': 2, 'comment': ''}
False
email ['Enter a valid email address.']
product ['Select a valid choice. puer is not one of the available choices.']
quantity ['Ensure this value is less than or equal to 10.']
False True
<input type="number" name="quantity" value="50" min="1" max="10" required aria-invalid="true" aria-describedby="id_quantity_error" id="id_quantity">
```

## When to use it and when not

| Task | Tool |
|---|---|
| An HTML form of a site | `Form`, `ModelForm` |
| JSON validation in an API | Django REST framework serializers or Pydantic |
| An internal data control panel | the admin |
| A complex customer scenario | your own views and templates |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `Form`, `ModelForm`, input validation, registering in the admin |
| [2. Advanced](advanced.en.md) | `clean`, a form in a view, CSRF, `ModelAdmin` settings, actions |
| [3. Expert](expert.en.md) | validation order, formsets, admin permissions, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 05-forms-and-admin level 5` |
| 6. Tests | not created yet — `/learn django 05-forms-and-admin level 6` |

## Related materials

- [Views, URLs and templates](../02-views-urls-templates/overview.en.md)
- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Pydantic models](../../../fastapi/modules/03-pydantic-models/overview.en.md)
- [08 · Testing (Django)](../08-testing/overview.en.md)
