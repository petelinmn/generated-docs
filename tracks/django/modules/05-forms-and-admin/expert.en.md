---
title: "05 · Forms and the admin: expert"
lang: en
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

# 05 · Forms and the admin: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Validation order

```mermaid
flowchart LR
  A["for each field: to_python"] --> B["validate"] --> C["run_validators"] --> D["clean_field"] --> E["Form.clean"] --> F["ModelForm: model full_clean"]
```

Fields are checked in declaration order; `clean_b` can read `cleaned_data["a"]` only if `a` is declared earlier and passed.

## Formsets

A **formset** is several identical forms on a page.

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

- The management fields (`TOTAL_FORMS`, `INITIAL_FORMS`) are mandatory.
- `validate_max` is needed for `max_num` to become a rule rather than only a display limit.
- For related objects there is `inlineformset_factory`.

## Permissions in the admin

- Users with `is_staff` may log in.
- Viewing, adding, changing and deleting are checked by model permissions.
- `has_change_permission(request, obj)` and `get_queryset` limit access by row; hiding from the list alone is not enough.
- The `/admin/` address is not left publicly reachable without protection: a network restriction, two-factor authentication.

## Gotchas

- `initial` is not a default: it is not substituted when an empty field is submitted.
- `BooleanField(required=True)` requires a ticked checkbox.
- A checkbox missing from `POST` means `False`; for a missing text field a `ModelForm` may keep the model default.
- The model's `clean()` is called by a form but not by `save()`.
- An admin action receives the whole filtered set if "all" is chosen.

## Interview questions

<details>
<summary>How does a bound form differ from an unbound one?</summary>


A bound one has data; only it can be validated.


</details>

<details>
<summary>Where are the checked values?</summary>


In `cleaned_data`.


</details>

<details>
<summary>The order of `clean_field` and `clean`?</summary>


Fields one by one first, then `clean`.


</details>

<details>
<summary>Why `commit=False`?</summary>


To complete the object before saving.


</details>

<details>
<summary>What is Post/Redirect/Get?</summary>


A redirect after a successful `POST`.


</details>

<details>
<summary>What does the CSRF token protect from?</summary>


From another site sending a request on the user's behalf.


</details>

<details>
<summary>Why is `fields = "__all__"` dangerous?</summary>


The user can set fields they must not change.


</details>

<details>
<summary>Does `save()` run model validation?</summary>


No.


</details>

<details>
<summary>How to remove N+1 in an admin list?</summary>


`list_select_related` or `get_queryset` with preloading.


</details>

<details>
<summary>How to hide others' objects in the admin?</summary>


`get_queryset` and object permission checks.


</details>

## Code review checklist

- Input is read from `cleaned_data`.
- `ModelForm` fields are listed.
- There is a CSRF token and no unjustified `csrf_exempt`.
- Integrity rules are duplicated by database constraints.
- No N+1 and no excess rights in the admin.

## Related materials

- [Views, URLs and templates](../02-views-urls-templates/overview.en.md)
- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Pydantic models](../../../fastapi/modules/03-pydantic-models/overview.en.md)

## Sources

- [Formsets](https://docs.djangoproject.com/en/6.1/topics/forms/formsets/)
- [Validating objects](https://docs.djangoproject.com/en/6.1/ref/models/instances/#validating-objects)
- [ModelAdmin methods](https://docs.djangoproject.com/en/6.1/ref/contrib/admin/#modeladmin-methods)
