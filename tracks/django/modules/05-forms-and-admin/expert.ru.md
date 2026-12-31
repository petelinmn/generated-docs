---
title: "05 · Формы и админка: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 05-forms-and-admin
part: 1
tags: [django, forms, validation, admin, csrf]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Формы и админка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Порядок проверки

```mermaid
flowchart LR
  A["for each field: to_python"] --> B["validate"] --> C["run_validators"] --> D["clean_field"] --> E["Form.clean"] --> F["ModelForm: model full_clean"]
```

Поля проверяются в порядке объявления; `clean_b` может читать `cleaned_data["a"]`, только если `a` объявлено раньше и прошло проверку.

## Наборы форм

**Formset** — несколько одинаковых форм на странице.

```python
import bootstrap  # noqa: F401

from django import forms


class LineForm(forms.Form):
    product = forms.CharField()
    quantity = forms.IntegerField(min_value=1)


LineSet = forms.formset_factory(LineForm, extra=0, max_num=5, validate_max=True)
data = {
    "form-TOTAL_FORMS": "2", "form-INITIAL_FORMS": "0",
    "form-0-product": "sencha", "form-0-quantity": "2",
    "form-1-product": "assam", "form-1-quantity": "0",
}
lines = LineSet(data)
print(lines.is_valid())
for form in lines:
    print(form.prefix, dict(form.errors))
print(LineSet({}).is_valid(), LineSet({}).non_form_errors()[0][:30])
```

```bash
python formsets.py
```

```text
False
form-0 {}
form-1 {'quantity': ['Ensure this value is greater than or equal to 1.']}
False ManagementForm data is missing
```

- Служебные поля управления (`TOTAL_FORMS`, `INITIAL_FORMS`) обязательны.
- `validate_max` нужен, чтобы `max_num` стал правилом, а не только ограничением показа.
- Для связанных объектов есть `inlineformset_factory`.

## Права в админке

- Вход разрешён пользователям с `is_staff`.
- Просмотр, добавление, изменение и удаление проверяются правами модели.
- `has_change_permission(request, obj)` и `get_queryset` ограничивают доступ по строкам; одного скрытия из списка недостаточно.
- Адрес `/admin/` публично доступным без защиты не оставляют: ограничение по сети, двухфакторная аутентификация.

## Подвохи

- `initial` не является значением по умолчанию: при отправке пустого поля оно не подставится.
- `BooleanField(required=True)` требует отмеченного флажка.
- Отсутствующий в `POST` флажок означает `False`; отсутствующее текстовое поле `ModelForm` может заменить значением по умолчанию модели.
- `clean()` модели вызывается формой, но не `save()`.
- Действие админки получает весь отфильтрованный набор, если выбрано «все».

## Вопросы с собеседований

<details>
<summary>Чем связанная форма отличается от несвязанной?</summary>


У связанной есть данные; только её можно проверить.


</details>

<details>
<summary>Где лежат проверенные значения?</summary>


В `cleaned_data`.


</details>

<details>
<summary>Порядок `clean_field` и `clean`?</summary>


Сначала поля по очереди, затем `clean`.


</details>

<details>
<summary>Зачем `commit=False`?</summary>


Дополнить объект до сохранения.


</details>

<details>
<summary>Что такое Post/Redirect/Get?</summary>


Перенаправление после успешного `POST`.


</details>

<details>
<summary>От чего защищает CSRF-токен?</summary>


От отправки запроса чужим сайтом от имени пользователя.


</details>

<details>
<summary>Почему опасен `fields = "__all__"`?</summary>


Пользователь сможет задать поля, которые ему менять нельзя.


</details>

<details>
<summary>Вызывает ли `save()` проверку модели?</summary>


Нет.


</details>

<details>
<summary>Как убрать N+1 в списке админки?</summary>


`list_select_related` или `get_queryset` с предзагрузкой.


</details>

<details>
<summary>Как скрыть чужие объекты в админке?</summary>


`get_queryset` и проверки прав на объект.


</details>

## Чек-лист code review

- Ввод читается из `cleaned_data`.
- Поля `ModelForm` перечислены.
- Есть CSRF-токен, нет `csrf_exempt` без причины.
- Правила целостности продублированы ограничениями в базе.
- В админке нет N+1 и лишних прав.

## Связанные материалы

- [Views, URL и шаблоны](../02-views-urls-templates/overview.ru.md)
- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Модели Pydantic](../../../fastapi/modules/03-pydantic-models/overview.ru.md)

## Источники

- [Formsets](https://docs.djangoproject.com/en/6.1/topics/forms/formsets/)
- [Validating objects](https://docs.djangoproject.com/en/6.1/ref/models/instances/#validating-objects)
- [ModelAdmin methods](https://docs.djangoproject.com/en/6.1/ref/contrib/admin/#modeladmin-methods)
