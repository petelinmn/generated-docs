---
title: "05 · Формы и админка: базовая теория"
lang: ru
track: django
kind: module
doc: basics
slug: 05-forms-and-admin
part: 1
tags: [django, forms, validation, admin, csrf]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Формы и админка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [views и шаблоны](../02-views-urls-templates/basics.ru.md), [модели](../03-models-and-migrations/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Покупатель «Лавки чая» оформляет заказ, а сотрудник добавляет товары. В обоих случаях сервер получает набор строк, которым нельзя доверять. Django решает две задачи: **формы** проверяют ввод, **админка** даёт сотрудникам готовые страницы для работы с моделями. К концу модуля читатель умеет:

- описывать форму и читать проверенные значения;
- строить форму по модели и обрабатывать её в view;
- объяснить, от чего защищает CSRF-токен;
- настраивать список объектов в админке.

## Модель: контролёр на входе

**Форма** (form) — контролёр: принимает то, что прислали, проверяет по правилам и пропускает дальше уже преобразованные значения. Остальной код работает только с тем, что прошло контроль.

```mermaid
flowchart LR
  P["request.POST<br/>strings"] --> F["Form(data)"] --> V{"is_valid()"}
  V -->|"yes"| C["cleaned_data<br/>Python values"] --> S["save / act"]
  V -->|"no"| E["errors"] --> T["same page with messages"]
```

- Форма без данных — **несвязанная** (unbound): её только показывают.
- Форма с данными — **связанная** (bound): её можно проверить.

## Подготовка

Для форм достаточно минимальной настройки, файл `bootstrap.py`:

```python
import django
from django.conf import settings

settings.configure(INSTALLED_APPS=[], USE_I18N=False)
django.setup()
```

## Первая форма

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

Разбор:

- Поле формы задаёт тип и правила; все поля по умолчанию обязательны.
- `"2"` из запроса превратилось в число `2`; незаданный `comment` — в пустую строку.
- `errors` — по списку сообщений на поле: проверяются **все** поля сразу.
- `ChoiceField` отклонил значение не из списка, даже если его подставили вручную.
- `str(bad["quantity"])` — готовый HTML поля с введённым значением и атрибутами.

## Форма по модели в view

Чтобы не описывать поля дважды, `ModelForm` берёт их из модели. Модель, `shop/models.py` (и пустой `shop/__init__.py`):

```python
from django.db import models


class Product(models.Model):
    name = models.CharField(max_length=50, unique=True)
    price = models.IntegerField()
    active = models.BooleanField(default=True)

    def __str__(self):
        return self.name
```

Проект в одном файле `shopsite.py`: настройки, форма, view и адреса. Шаблон задан строкой, чтобы всё было на виду.

```python
import django
from django.conf import settings

settings.configure(
    DEBUG=True,
    SECRET_KEY="only-for-experiments",
    ROOT_URLCONF=__name__,
    ALLOWED_HOSTS=["testserver"],
    INSTALLED_APPS=[
        "django.contrib.admin", "django.contrib.auth", "django.contrib.contenttypes",
        "django.contrib.sessions", "django.contrib.messages", "shop",
    ],
    MIDDLEWARE=[
        "django.contrib.sessions.middleware.SessionMiddleware",
        "django.middleware.csrf.CsrfViewMiddleware",
        "django.contrib.auth.middleware.AuthenticationMiddleware",
        "django.contrib.messages.middleware.MessageMiddleware",
    ],
    TEMPLATES=[{
        "BACKEND": "django.template.backends.django.DjangoTemplates",
        "APP_DIRS": True,
        "OPTIONS": {"context_processors": [
            "django.template.context_processors.request",
            "django.contrib.auth.context_processors.auth",
            "django.contrib.messages.context_processors.messages",
        ]},
    }],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
    STATIC_URL="/static/",
)
django.setup()

from django import forms
from django.contrib import admin
from django.core.management import call_command
from django.http import HttpResponse
from django.middleware.csrf import get_token
from django.shortcuts import redirect
from django.template import Context, Engine
from django.urls import path

from shop.models import Product

call_command("migrate", run_syncdb=True, verbosity=0)


class ProductForm(forms.ModelForm):
    class Meta:
        model = Product
        fields = ["name", "price"]


PAGE = Engine().from_string(
    '<form method="post">{% csrf_token %}{{ form.as_div }}<button>Save</button></form>'
)


def add_product(request):
    form = ProductForm(request.POST or None)
    if request.method == "POST" and form.is_valid():
        form.save()
        return redirect("add")  # Post/Redirect/Get
    return HttpResponse(PAGE.render(Context({"form": form, "csrf_token": get_token(request)})))


urlpatterns = [path("add/", add_product, name="add"), path("admin/", admin.site.urls)]
```

Админка из следующего раздела тоже подключена здесь; её файл `shop/admin.py` показан ниже. Проверка `check.py` тестовым клиентом, который требует CSRF:

```python
import logging
import re

from shopsite import Product

from django.test import Client

logging.disable(logging.WARNING)  # hide the log line about the rejected request

client = Client(enforce_csrf_checks=True)

page = client.get("/add/").content.decode()
token = re.search(r'name="csrfmiddlewaretoken" value="([^"]+)"', page).group(1)
print("fields:", re.findall(r'name="(\w+)"', page)[1:])

print("without token:", client.post("/add/", {"name": "Sencha", "price": "450"}).status_code)
response = client.post("/add/", {"name": "Sencha", "price": "450", "csrfmiddlewaretoken": token})
print("valid:", response.status_code, response["Location"], Product.objects.count())

response = client.post("/add/", {"name": "Sencha", "price": "abc", "csrfmiddlewaretoken": token})
print("invalid:", response.status_code, re.findall(r"<li>(.*?)</li>", response.content.decode()))
```

```text
python check.py
```

```text
fields: ['name', 'price']
without token: 403
valid: 302 /add/ 1
invalid: 200 ['Product with this Name already exists.', 'Enter a whole number.']
```

Разбор:

- `ProductForm(request.POST or None)` — один код для показа и отправки.
- Ошибочная отправка возвращает ту же страницу с сообщением и кодом 200.
- Успешная сохраняет объект и отвечает 302: обновление страницы не повторит `POST`. Этот приём называют **Post/Redirect/Get**.
- `fields` перечисляет разрешённые поля: `active` из формы задать нельзя.

## CSRF

**CSRF** — подделка запроса: чужой сайт заставляет браузер вошедшего пользователя отправить форму на ваш сайт, и браузер приложит его cookie. Django требует в форме секретный токен, которого чужой сайт не знает. Без него — 403.

## Админка

**Админка** — готовые страницы списка, добавления и изменения объектов. Модель регистрируют в `shop/admin.py`:

```python
from django.contrib import admin

from shop.models import Product


@admin.register(Product)
class ProductAdmin(admin.ModelAdmin):
    list_display = ["name", "price", "active"]
    list_filter = ["active"]
    search_fields = ["name"]
    actions = ["hide"]

    @admin.action(description="Hide selected products")
    def hide(self, request, queryset):
        count = queryset.update(active=False)
        self.message_user(request, f"Hidden: {count}")
```

Проверка `admincheck.py`:

```python
import re

from shopsite import Product

from django.contrib.auth.models import User
from django.test import Client

Product.objects.bulk_create([Product(name="Sencha", price=450), Product(name="Assam", price=320)])
client = Client()
print(client.get("/admin/shop/product/").status_code)

client.force_login(User.objects.create_superuser("admin", "admin@example.com", "secret-password-1"))


def rows(url):
    html = client.get(url).content.decode()
    return re.findall(r'<th class="field-name"><a href="[^"]+">([^<]+)</a>', html)


print(rows("/admin/shop/product/"))
print(rows("/admin/shop/product/?q=ass"))

ids = list(Product.objects.values_list("pk", flat=True))
response = client.post("/admin/shop/product/", {"action": "hide", "_selected_action": ids}, follow=True)
print(re.findall(r">(Hidden: \d+)<", response.content.decode()))
print(list(Product.objects.values_list("active", flat=True)))
print(rows("/admin/shop/product/?active__exact=1"))
```

```text
python admincheck.py
```

```text
302
['Assam', 'Sencha']
['Assam']
['Hidden: 2']
[False, False]
[]
```

Разбор:

- Без входа `/admin/` перенаправляет на страницу входа (302).
- `search_fields` добавил поиск, `list_filter` — фильтр.
- **Действие** (action) применяется к выбранным строкам.

В обычном проекте администратора создают командой `python manage.py createsuperuser`.

## Когда использовать

**Формы нужны** всюду, где HTML-страница принимает данные. **Админка подходит** сотрудникам, которым нужен доступ к данным.

**Не подходит** админка покупателям: у неё свои права и внешний вид, и сложные бизнес-сценарии в ней неудобны.

| Способ проверки | Где | Что даёт |
|---|---|---|
| `Form` | HTML-страницы | поля, ошибки, HTML |
| валидаторы и `full_clean` модели | любое сохранение через формы | правила рядом с данными |
| ограничения в базе | всегда | последняя защита |

## Попробуйте сами

<details>
<summary>Уберите `max_value=10` из первой формы. Что изменится?</summary>


Количество 50 пройдёт проверку; в `errors` останутся `email` и `product`.


</details>

<details>
<summary>Добавьте `"active"` в `fields` формы `ProductForm`. Что увидит пользователь?</summary>


Появится флажок. Если его не отметить, сохранится `False`: снятый флажок не присылается вовсе.


</details>

## Ошибки новичка

- ❌ Читать `request.POST` после проверки → ✅ только `cleaned_data`.
- ❌ `fields = "__all__"` → ✅ перечислять поля.
- ❌ Забыть `{% csrf_token %}` → ✅ в каждой форме `POST`.
- ❌ Отдавать 200 после сохранения → ✅ перенаправление.

## Итоги

- Форма проверяет и преобразует ввод.
- `ModelForm` строится по модели.
- CSRF-токен защищает от чужих отправок.
- Админка настраивается классом `ModelAdmin`.

**Дальше:** кто имеет право добавлять товары и видеть чужие заказы? [Модуль 06](../06-auth-and-permissions/overview.ru.md) — пользователи и права.

## Связанные материалы

- [Views, URL и шаблоны](../02-views-urls-templates/overview.ru.md)
- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Модели Pydantic](../../../fastapi/modules/03-pydantic-models/overview.ru.md)

## Источники

- [Working with forms](https://docs.djangoproject.com/en/6.1/topics/forms/)
- [Model forms](https://docs.djangoproject.com/en/6.1/topics/forms/modelforms/)
- [The Django admin site](https://docs.djangoproject.com/en/6.1/ref/contrib/admin/)
- [CSRF protection](https://docs.djangoproject.com/en/6.1/ref/csrf/)
