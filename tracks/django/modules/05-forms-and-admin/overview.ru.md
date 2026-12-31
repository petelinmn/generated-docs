---
title: "05 · Формы и админка"
lang: ru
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

# 05 · Формы и админка

🌐 **Русский** · [English](overview.en.md)

> Форма описывает, какие данные ожидаются, проверяет их и превращает строки из запроса в значения Python. Админка строит панель управления по моделям.

## Коротко

Модуль разбирает `Form` и `ModelForm`, свои проверки, обработку формы в view с защитой от CSRF и настройку админки.

## Ключевые идеи

- Данные пользователя читают только из `cleaned_data` после `is_valid()`.
- `ModelForm` берёт поля и проверки из модели.
- После успешного `POST` делают перенаправление.
- `{% csrf_token %}` обязателен в каждой форме `POST`.
- Админка — инструмент для своих сотрудников, а не публичный сайт.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| HTML-форма сайта | `Form`, `ModelForm` |
| Проверка JSON в API | сериализаторы Django REST framework или Pydantic |
| Внутренняя панель управления данными | админка |
| Сложный сценарий для клиента | свои views и шаблоны |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Form`, `ModelForm`, проверка ввода, регистрация в админке |
| [2. Продвинутая теория](advanced.ru.md) | `clean`, форма в view, CSRF, настройка `ModelAdmin`, действия |
| [3. Экспертная теория](expert.ru.md) | порядок проверки, наборы форм, права в админке, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 05-forms-and-admin level 5` |
| 6. Тесты | пока не создан — `/learn django 05-forms-and-admin level 6` |

## Связанные материалы

- [Views, URL и шаблоны](../02-views-urls-templates/overview.ru.md)
- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Модели Pydantic](../../../fastapi/modules/03-pydantic-models/overview.ru.md)
- [08 · Тестирование (Django)](../08-testing/overview.ru.md)
