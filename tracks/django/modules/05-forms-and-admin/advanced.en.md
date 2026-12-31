---
title: "05 · Forms and the admin: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 05-forms-and-admin
part: 1
tags: [django, forms, validation, admin, csrf]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Forms and the admin: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Custom validation

| Level | Method | When |
|---|---|---|
| one field | `clean_<field>` | checking and normalising a value |
| several fields | `clean` | a rule links fields |
| reusable | a function in `validators=[...]` | one rule for many forms and models |

```python
import bootstrap  # noqa: F401

from django import forms
from django.core.exceptions import ValidationError

STOCK = {"sencha": 3, "assam": 10}


class OrderForm(forms.Form):
    product = forms.CharField()
    quantity = forms.IntegerField(min_value=1)
    promo = forms.CharField(required=False)

    def clean_product(self):
        name = self.cleaned_data["product"].strip().lower()
        if name not in STOCK:
            raise ValidationError("Unknown product %(name)s", params={"name": name})
        return name  # the returned value replaces the field value

    def clean(self):
        data = super().clean()
        product, quantity = data.get("product"), data.get("quantity")
        if product and quantity and quantity > STOCK[product]:
            self.add_error("quantity", f"Only {STOCK[product]} left")
        if data.get("promo") and quantity == 1:
            raise ValidationError("Promo codes need at least two items")
        return data


for data in (
    {"product": "  Sencha ", "quantity": "2"},
    {"product": "sencha", "quantity": "5"},
    {"product": "puer", "quantity": "1", "promo": "TEA"},
):
    form = OrderForm(data)
    form.is_valid()
    print(form.cleaned_data, dict(form.errors))
```

```bash
python forms_clean.py
```

```text
{'product': 'sencha', 'quantity': 2, 'promo': ''} {}
{'product': 'sencha', 'promo': ''} {'quantity': ['Only 3 left']}
{'quantity': 1, 'promo': 'TEA'} {'product': ['Unknown product puer'], '__all__': ['Promo codes need at least two items']}
```

- `clean_product` returned a normalised value.
- A field with an error disappears from `cleaned_data`, so `clean` reads through `get`.
- `add_error` attaches a message to a field, `raise ValidationError` in `clean` to the whole form (the `__all__` key).
- `params` substitutes values into a message: that way it translates correctly.

## ModelForm

- `form.save(commit=False)` returns the object without writing: an owner can be set, then `save()` and `save_m2m()`.
- `instance=product` turns the form into editing.
- Model uniqueness checks run in `is_valid()`, but only a database constraint closes the race.

## Configuring ModelAdmin

| Attribute | Effect |
|---|---|
| `list_display`, `list_editable` | columns and editing right in the list |
| `list_filter`, `search_fields`, `date_hierarchy` | navigation |
| `list_select_related` | removes N+1 from the list |
| `readonly_fields`, `fields`, `fieldsets` | the object form |
| `autocomplete_fields` | search instead of a huge dropdown |
| `inlines` | related objects on the same page |
| `get_queryset` | which rows the user sees |

```python
class OrderLineInline(admin.TabularInline):
    model = OrderLine
    extra = 0


@admin.register(Order)
class OrderAdmin(admin.ModelAdmin):
    inlines = [OrderLineInline]
    list_select_related = ["customer"]
```

An action with `queryset.update` does not call `save()` or save signals: if they matter, objects are saved one by one.

## Related materials

- [Views, URLs and templates](../02-views-urls-templates/overview.en.md)
- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Pydantic models](../../../fastapi/modules/03-pydantic-models/overview.en.md)

## Sources

- [Form and field validation](https://docs.djangoproject.com/en/6.1/ref/forms/validation/)
- [ModelAdmin options](https://docs.djangoproject.com/en/6.1/ref/contrib/admin/#modeladmin-options)
- [Admin actions](https://docs.djangoproject.com/en/6.1/ref/contrib/admin/actions/)
