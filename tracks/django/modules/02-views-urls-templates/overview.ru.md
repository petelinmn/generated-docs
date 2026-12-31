---
title: "02 · Представления, URL, шаблоны"
lang: ru
track: django
kind: module
doc: overview
slug: 02-views-urls-templates
part: 1
levels: [1, 2, 3, 4]
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Представления, URL, шаблоны

🌐 **Русский** · [English](overview.en.md)

> URL сопоставляется с шаблоном пути, совпавшее представление получает параметры и чаще всего отдаёт HTML, собранный из шаблона и контекста.

## Коротко

Модуль разбирает три части обработки запроса: маршруты с конвертерами и именами, представления-функции и представления-классы, шаблоны с наследованием и автоэкранированием.

## Ключевые идеи

- `path("catalog/<int:pk>/", view, name="detail")`: тип проверяется до вызова представления.
- Маршруты проверяются по порядку, первое совпадение выигрывает.
- `render` соединяет запрос, шаблон и словарь контекста.
- Переменные шаблона экранируются автоматически.
- `View.as_view()` создаёт новый объект на каждый запрос.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Страница с нестандартной логикой | функция |
| Несколько методов HTTP на одном адресе, общий код | класс `View` |
| Типовые список, карточка, форма | общие классы представлений |
| JSON API | [Django REST framework](../../overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | параметры пути, `render`, переменные и теги, наследование |
| [2. Продвинутая теория](advanced.ru.md) | классы представлений, `redirect`, формы 404, фильтры и свои теги |
| [3. Экспертная теория](expert.ru.md) | справочник, поиск шаблонов, `as_view`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 02-views-urls-templates level 5` |
| 6. Тесты | пока не создан — `/learn django 02-views-urls-templates level 6` |

## Связанные материалы

- [01 · Проект и приложения](../01-project-and-apps/overview.ru.md)
- [Декораторы Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Трек FastAPI](../../../fastapi/overview.ru.md)
- [09 · Middleware, сигналы, кэш (Django)](../09-middleware-signals-cache/overview.ru.md)
