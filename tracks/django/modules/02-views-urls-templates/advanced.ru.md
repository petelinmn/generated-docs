---
title: "02 · Представления, URL, шаблоны: продвинутая теория"
lang: ru
track: django
kind: module
doc: advanced
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Представления, URL, шаблоны: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Классы представлений

Функция с ветками `if request.method == ...` растёт быстро. Класс `View` вызывает метод по имени HTTP-метода (`get`, `post`), а на остальные отвечает 405 со списком разрешённых. Пример заодно показывает **Post/Redirect/Get**: после изменения данных отвечают перенаправлением, чтобы обновление страницы не отправило форму повторно.

```python
from django.conf import settings
from django.http import HttpResponse
from django.shortcuts import redirect
from django.urls import path, reverse
from django.views import View

settings.configure(ROOT_URLCONF=__name__, ALLOWED_HOSTS=["testserver"], LOGGING_CONFIG=None)

CART = []


class CartView(View):
    def get(self, request):
        return HttpResponse(f"items: {CART}")

    def post(self, request):
        CART.append(request.POST["item"])
        return redirect("cart")  # Post/Redirect/Get


urlpatterns = [path("cart/", CartView.as_view(), name="cart")]

import django
from django.test import Client

django.setup()
client = Client()
response = client.post("/cart/", {"item": "sencha"})
print(response.status_code, response["Location"])
print(client.get(response["Location"]).content.decode())
response = client.delete("/cart/")
print(response.status_code, response["Allow"])
```

```text
302 /cart/
items: ['sencha']
405 GET, POST, HEAD, OPTIONS
```

`OPTIONS` присутствует в `Allow`, потому что `View` реализует его сам. `redirect` принимает имя маршрута, URL или объект с `get_absolute_url`.

## Общие классы представлений

| Класс | Что делает | Что задать |
|---|---|---|
| `TemplateView` | рендерит шаблон | `template_name` |
| `RedirectView` | перенаправляет | `pattern_name` или `url` |
| `ListView` | список объектов модели | `model`, `paginate_by` |
| `DetailView` | один объект по `pk` или `slug` | `model` |
| `CreateView`, `UpdateView`, `DeleteView` | форма и изменение | `model`, `fields`, `success_url` |

Данные добавляют переопределением `get_context_data`, выборку — `get_queryset`. Модели появляются в [модуле 03](../03-models-and-migrations/basics.ru.md).

## Сокращения для 404

`get_object_or_404(Model, pk=pk)` и `get_list_or_404` заменяют пару «запросить и бросить `Http404`». В production (`DEBUG = False`) рендерится шаблон `404.html` из корня шаблонов.

## Свои фильтры и теги

Модуль в `приложение/templatetags/` регистрирует фильтры (преобразуют значение) и теги (вычисляют что-то). В шаблоне их подключают `{% load %}`.

```python
from django import template

register = template.Library()


@register.filter
def money(value, currency="RUB"):
    return f"{value:,}".replace(",", " ") + f" {currency}"


@register.simple_tag
def total(items):
    return sum(item["price"] * item["qty"] for item in items)
```

```python
from django.conf import settings

settings.configure(
    INSTALLED_APPS=["shop"],
    TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates", "APP_DIRS": True}],
)

import django
from django.template import Context, Template

django.setup()
items = [{"price": 500, "qty": 2}, {"price": 400, "qty": 1}]
template = Template(
    '{% load shop_tags %}{% total items as sum %}{{ sum|money }} / {{ sum|money:"EUR" }}\n'
    '{{ items|length }} position{{ items|length|pluralize }}, first: {{ items.0.price }}'
)
print(template.render(Context({"items": items})))
```

```text
1 400 RUB / 1 400 EUR
2 positions, first: 500
```

Фильтр принимает не больше одного аргумента; если нужно больше — пишут тег.

## Повторное использование разметки

| Средство | Когда |
|---|---|
| `{% extends %}` + `{% block %}` | общий каркас страниц; `{{ block.super }}` добавляет к содержимому родителя |
| `{% include "catalog/_card.html" with p=product %}` | повторяющийся фрагмент |
| `inclusion_tag` | фрагмент со своей подготовкой данных |

## Типичные ошибки

- `{% extends %}` не первым тегом шаблона — ошибка синтаксиса.
- Запросы к базе из шаблона в цикле (`{{ p.category.name }}`) — проблема N+1, разбирается в модуле 11.
- Забытый `{% csrf_token %}` в POST-форме — ответ 403 ([модуль 10 в дорожной карте](../../overview.ru.md)).

## Связанные материалы

- [01 · Проект и приложения](../01-project-and-apps/overview.ru.md)
- [Декораторы Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Трек FastAPI](../../../fastapi/overview.ru.md)

## Источники

- [Class-based views](https://docs.djangoproject.com/en/6.1/topics/class-based-views/)
- [Custom template tags and filters](https://docs.djangoproject.com/en/6.1/howto/custom-template-tags/)
- [Django shortcut functions](https://docs.djangoproject.com/en/6.1/topics/http/shortcuts/)
