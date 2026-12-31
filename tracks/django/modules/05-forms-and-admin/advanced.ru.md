---
title: "05 · Формы и админка: продвинутая теория"
lang: ru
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

# 05 · Формы и админка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Свои проверки

| Уровень | Метод | Когда |
|---|---|---|
| одно поле | `clean_<field>` | проверка и нормализация значения |
| несколько полей | `clean` | правило связывает поля |
| переиспользуемое | функция в `validators=[...]` | одно правило для многих форм и моделей |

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

- `clean_product` вернул нормализованное значение.
- Поле с ошибкой исчезает из `cleaned_data`, поэтому в `clean` читают через `get`.
- `add_error` привязывает сообщение к полю, `raise ValidationError` в `clean` — ко всей форме (ключ `__all__`).
- `params` подставляет значения в сообщение: так оно переводится корректно.

## ModelForm

- `form.save(commit=False)` возвращает объект, не записывая: можно задать владельца, затем `save()` и `save_m2m()`.
- `instance=product` превращает форму в редактирование.
- Проверки уникальности модели выполняются в `is_valid()`, но гонку закрывает только ограничение в базе.

## Настройка ModelAdmin

| Атрибут | Действие |
|---|---|
| `list_display`, `list_editable` | столбцы и правка прямо в списке |
| `list_filter`, `search_fields`, `date_hierarchy` | навигация |
| `list_select_related` | избавляет список от N+1 |
| `readonly_fields`, `fields`, `fieldsets` | форма объекта |
| `autocomplete_fields` | поиск вместо огромного списка |
| `inlines` | связанные объекты на той же странице |
| `get_queryset` | какие строки видит пользователь |

```python
class OrderLineInline(admin.TabularInline):
    model = OrderLine
    extra = 0


@admin.register(Order)
class OrderAdmin(admin.ModelAdmin):
    inlines = [OrderLineInline]
    list_select_related = ["customer"]
```

Действие с `queryset.update` не вызывает `save()` и сигналы сохранения: если они важны, объекты сохраняют по одному.

## Связанные материалы

- [Views, URL и шаблоны](../02-views-urls-templates/overview.ru.md)
- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Модели Pydantic](../../../fastapi/modules/03-pydantic-models/overview.ru.md)

## Источники

- [Form and field validation](https://docs.djangoproject.com/en/6.1/ref/forms/validation/)
- [ModelAdmin options](https://docs.djangoproject.com/en/6.1/ref/contrib/admin/#modeladmin-options)
- [Admin actions](https://docs.djangoproject.com/en/6.1/ref/contrib/admin/actions/)
