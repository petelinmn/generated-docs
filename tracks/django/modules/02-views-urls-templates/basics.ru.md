---
title: "02 · Представления, URL, шаблоны: базовая теория"
lang: ru
track: django
kind: module
doc: basics
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Представления, URL, шаблоны: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-project-and-apps/basics.ru.md): проект, приложение, URLconf; основы HTML · **Время:** ~2 ч

## О чём этот модуль

В модуле 01 представление отдавало фиксированную строку. Каталогу «Лавки чая» нужны страница списка и страница товара, поэтому адрес должен нести параметр, а HTML — строиться по данным. К концу модуля читатель умеет:

- передавать параметры из URL в представление;
- рендерить HTML из шаблона;
- использовать наследование шаблонов, `for`, `if` и `url`;
- возвращать 404.

## Модель: бланк и данные

**Шаблон** (template) — HTML с пустыми местами и простыми конструкциями. **Контекст** — словарь с данными для этих мест. Представление выбирает бланк, заполняет и отдаёт. Логика остаётся в Python, разметка — в HTML.

```mermaid
flowchart LR
  U["/catalog/1/"] --> R["URLconf: <int:pk>"] --> V["view(request, pk=1)"]
  V --> C["context"]
  T["template"] --> H["HTML"]
  C --> H
```

## Всё вместе

Пример однофайловый: настройки, шаблоны, представления и маршруты в одном файле. В проекте шаблоны лежат в `catalog/templates/catalog/*.html`, а настройка `APP_DIRS = True` находит их сама; здесь они заданы словарём, чтобы файл запускался без папок.

```python
from django.conf import settings
from django.http import Http404
from django.shortcuts import render
from django.urls import path

PRODUCTS = {1: {"name": "Sencha", "price": 500, "in_stock": True},
            2: {"name": "Assam", "price": 400, "in_stock": False}}

TEMPLATES = {
    "base.html": "<title>{% block title %}Tea{% endblock %}</title>\n<main>{% block content %}{% endblock %}</main>",
    "list.html": (
        '{% extends "base.html" %}{% block title %}Catalog{% endblock %}'
        "{% block content %}<ul>\n{% for id, p in products.items %}"
        '<li><a href="{% url \'detail\' id %}">{{ p.name }}</a> {{ p.price }}'
        "{% if not p.in_stock %} (sold out){% endif %}</li>\n"
        "{% empty %}<li>Nothing yet</li>{% endfor %}</ul>{% endblock %}"
    ),
}

settings.configure(
    ROOT_URLCONF=__name__,
    ALLOWED_HOSTS=["testserver"],
    LOGGING_CONFIG=None,
    TEMPLATES=[{
        "BACKEND": "django.template.backends.django.DjangoTemplates",
        "OPTIONS": {"loaders": [("django.template.loaders.locmem.Loader", TEMPLATES)]},
    }],
)


def product_list(request):
    return render(request, "list.html", {"products": PRODUCTS})


def product_detail(request, pk):
    if pk not in PRODUCTS:
        raise Http404("No such product")
    return render(request, "base.html")


urlpatterns = [
    path("catalog/", product_list, name="list"),
    path("catalog/<int:pk>/", product_detail, name="detail"),
]

import django
from django.test import Client

django.setup()
client = Client()
print(client.get("/catalog/").content.decode())
for url in ["/catalog/1/", "/catalog/9/", "/catalog/abc/"]:
    print(url, client.get(url).status_code)
```

```text
<title>Catalog</title>
<main><ul>
<li><a href="/catalog/1/">Sencha</a> 500</li>
<li><a href="/catalog/2/">Assam</a> 400 (sold out)</li>
</ul></main>
/catalog/1/ 200
/catalog/9/ 404
/catalog/abc/ 404
```

Разбор:

- `<int:pk>` пропускает только цифры и передаёт представлению число. `/catalog/abc/` не совпал ни с одним маршрутом — 404 без вызова кода.
- `/catalog/9/` совпал, но товара нет: представление бросает `Http404`.
- `{% extends "base.html" %}` берёт каркас и заменяет в нём блоки `title` и `content`.
- `{% url 'detail' id %}` строит адрес по имени маршрута.
- Assam помечен «sold out» условием `{% if %}`.

## Шаблоны в проекте

В проекте шаблоны — отдельные файлы в папке `templates` внутри приложения. Внутри неё создают ещё одну папку с именем приложения: все каталоги `templates` просматриваются как один, и без неё `list.html` каталога и `list.html` заказов перекрыли бы друг друга.

```text
catalog/
├── __init__.py
└── templates/
    └── catalog/
        ├── list.html
        └── _item.html
```

`list.html`:

```django
<h1>{{ title }}</h1>
<ul>{% for product in products %}
  {% include "catalog/_item.html" %}{% endfor %}
</ul>
```

Повторяющийся фрагмент вынесен в `_item.html` и подключается тегом `include`; он видит переменные цикла.

```django
<li>{{ product.name|upper }}: {{ product.price }}</li>
```

`render_to_string` — то же, что `render`, но возвращает строку без объекта ответа; так удобно проверять шаблон или готовить письмо.

```python
from django.conf import settings

settings.configure(
    INSTALLED_APPS=["catalog"],
    TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates", "APP_DIRS": True}],
)

import django
from django.template.loader import render_to_string

django.setup()
products = [{"name": "Sencha", "price": 500}, {"name": "Assam", "price": 400}]
print(render_to_string("catalog/list.html", {"title": "Tea", "products": products}))
```

```text
<h1>Tea</h1>
<ul>
  <li>SENCHA: 500</li>

  <li>ASSAM: 400</li>

</ul>
```

Настройка `APP_DIRS` нашла шаблон по пути `catalog/list.html` внутри установленного приложения. Если убрать `catalog` из `INSTALLED_APPS`, будет `TemplateDoesNotExist`.

## Язык шаблонов

| Конструкция | Пример |
|---|---|
| переменная | `{{ product.name }}` |
| фильтр | `{{ name\|upper }}`, `{{ price\|default:"—" }}` |
| тег | `{% for %}…{% empty %}…{% endfor %}`, `{% if %}…{% endif %}` |
| наследование | `{% extends %}`, `{% block %}`, `{% include %}` |
| комментарий | `{# text #}` |

Точка в `{{ a.b }}` пробует по очереди ключ словаря, атрибут, индекс списка. Отсутствующая переменная даёт пустую строку, а не ошибку. Значения по умолчанию экранируются: HTML из данных не исполнится.

```python
from django.conf import settings

settings.configure(TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates"}])

import django
from django.template import Context, Template

django.setup()
template = Template("plain: {{ text }}\nsafe: {{ text|safe }}\nmissing: [{{ nothing }}]")
print(template.render(Context({"text": "<script>alert(1)</script>"})))
```

```text
plain: &lt;script&gt;alert(1)&lt;/script&gt;
safe: <script>alert(1)</script>
missing: []
```

Фильтр `safe` отключает защиту. Его применяют только к разметке, в происхождении которой нет сомнений, иначе получается XSS-уязвимость.

## Когда использовать

**Подходит:** серверный рендеринг сайтов и внутренних систем, письма, простые отчёты.

**Не подходит:** интерфейс с большим количеством состояния на клиенте — берут [React](../../../react/overview.ru.md) и API.

| Способ | Где HTML | Когда |
|---|---|---|
| Шаблоны Django | на сервере | контентные сайты, админки |
| SPA + API | в браузере | сложный интерактив |
| Шаблоны + htmx | на сервере, фрагментами | умеренный интерактив без SPA |

## Попробуйте сами

<details>
<summary>Что выведет шаблон списка, если `PRODUCTS = {}`?</summary>


Сработает ветка `{% empty %}`: `<li>Nothing yet</li>`.


</details>

<details>
<summary>Что будет, если переименовать маршрут `detail` в `product`, а шаблон не менять?</summary>


`NoReverseMatch` при рендеринге списка: тег `url` не найдёт имя. Ошибка проявится только на странице, где тег выполняется.


</details>

## Ошибки новичка

- ❌ Писать адреса строками в шаблонах → ✅ `{% url %}` по имени.
- ❌ Выносить вычисления в шаблон → ✅ готовить данные в представлении.
- ❌ Класть шаблон в `templates/list.html` → ✅ `templates/catalog/list.html`, иначе одноимённые файлы приложений перекроют друг друга.
- ❌ `|safe` на пользовательском вводе → ✅ оставить автоэкранирование.

## Итоги

- Конвертеры пути проверяют и преобразуют параметры.
- `render(request, template, context)` — обычный конец представления.
- Шаблоны наследуются блоками; логика в них минимальна.
- `Http404` — стандартный способ сказать «не найдено».

**Дальше:** данные пока лежат в словаре. [Модуль 03](../03-models-and-migrations/overview.ru.md) переносит их в базу.

## Связанные материалы

- [01 · Проект и приложения](../01-project-and-apps/overview.ru.md)
- [Декораторы Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Трек FastAPI](../../../fastapi/overview.ru.md)

## Источники

- [URL dispatcher](https://docs.djangoproject.com/en/6.1/topics/http/urls/)
- [Templates](https://docs.djangoproject.com/en/6.1/topics/templates/)
- [The Django template language](https://docs.djangoproject.com/en/6.1/ref/templates/language/)
