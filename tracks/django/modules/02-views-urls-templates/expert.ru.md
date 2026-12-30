---
title: "02 · Представления, URL, шаблоны: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Представления, URL, шаблоны: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1,5 ч

## Справочник: маршруты

| Конвертер | Что пропускает | Тип в Python |
|---|---|---|
| `str` | непустая строка без `/` (по умолчанию) | `str` |
| `int` | ноль и положительные целые | `int` |
| `slug` | буквы, цифры, `-`, `_` (ASCII) | `str` |
| `uuid` | UUID в канонической форме | `UUID` |
| `path` | непустая строка, включая `/` | `str` |

Свой конвертер — класс с `regex`, `to_python` и `to_url`; `ValueError` из `to_python` означает «маршрут не подходит». `re_path` принимает регулярное выражение, и группы тогда приходят строками.

```python
from django.conf import settings
from django.urls import path, re_path, register_converter, resolve, reverse

settings.configure(ROOT_URLCONF=__name__)

import django


class SkuConverter:
    regex = "[A-Z]{2}-[0-9]{3}"

    def to_python(self, value):
        prefix, number = value.split("-")
        return prefix, int(number)

    def to_url(self, value):
        return f"{value[0]}-{value[1]:03d}"


register_converter(SkuConverter, "sku")


def view(request, **kwargs):
    pass


urlpatterns = [
    path("item/<sku:code>/", view, name="item"),
    path("page/<slug:slug>/", view, name="page"),
    re_path(r"^archive/(?P<year>[0-9]{4})/$", view, name="archive"),
]

django.setup()
print(resolve("/item/TE-007/").kwargs)
print(reverse("item", args=[("TE", 42)]))
print(resolve("/archive/2026/").kwargs)
```

```text
{'code': ('TE', 7)}
/item/TE-042/
{'year': '2026'}
```

## Подвох: порядок маршрутов

```python
from django.conf import settings
from django.urls import path, resolve

settings.configure(ROOT_URLCONF=__name__)

import django

django.setup()


def by_slug(request, slug):
    pass


def new(request):
    pass


urlpatterns = [
    path("tea/<slug:slug>/", by_slug),
    path("tea/new/", new),  # never reached
]

print(resolve("/tea/new/").func.__name__)
```

```text
by_slug
```

Более общий шаблон, поставленный выше, перехватывает частный. Частные маршруты пишут первыми.

## Поиск шаблонов

Загрузчики просматривают сначала каталоги из `DIRS`, затем — при `APP_DIRS = True` — `templates/` приложений в порядке `INSTALLED_APPS`. Выигрывает первый найденный файл: так переопределяют шаблоны админки и сторонних пакетов. При `DEBUG = False` скомпилированные шаблоны кешируются.

**Context processors** добавляют переменные в каждый шаблон, отрендеренный с `request`: `request`, `user`, `messages`, `csrf_token`. Свой процессор — функция `f(request) -> dict`; он выполняется на каждый рендер, поэтому должен быть дешёвым.

## Как работает as_view

`as_view()` возвращает обычную функцию. На каждый запрос она создаёт новый экземпляр, вызывает `setup()`, затем `dispatch()`, а тот выбирает метод из `http_method_names`. Аргументы `as_view(...)` становятся атрибутами экземпляра.

```python
from django.conf import settings
from django.http import HttpResponse
from django.test import RequestFactory
from django.views import View

settings.configure()


class Counter(View):
    hits = []          # class attribute: shared by all requests
    greeting = "hi"

    def get(self, request):
        self.hits.append(1)
        self.count = getattr(self, "count", 0) + 1  # instance attribute: new on every request
        return HttpResponse(f"{self.greeting}: class={len(self.hits)} instance={self.count}")


factory = RequestFactory()
view = Counter.as_view(greeting="hello")
for _ in range(2):
    print(view(factory.get("/")).content.decode())
print([c.__name__ for c in Counter.__mro__])
```

```text
hello: class=1 instance=1
hello: class=2 instance=1
['Counter', 'View', 'object']
```

Атрибуты экземпляра изолированы, атрибуты класса общие для всех запросов и потоков. Изменяемый атрибут класса — утечка состояния между пользователями.

## Подвох: вызываемые объекты в шаблоне

Шаблон вызывает вызываемое значение без аргументов. Метод с побочным эффектом выполнится от одного упоминания, если не помечен `alters_data = True`.

```python
from django.conf import settings

settings.configure(TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates"}])

import django
from django.template import Context, Template

django.setup()


class Cart:
    def count(self):
        return 3

    def clear(self):
        print("the cart was cleared!")

    def wipe(self):
        print("never called")

    wipe.alters_data = True


print(Template("count={{ cart.count }} [{{ cart.clear }}] [{{ cart.wipe }}]").render(Context({"cart": Cart()})))
```

```text
the cart was cleared!
count=3 [None] []
```

## Декораторы представлений

| Декоратор | Действие |
|---|---|
| `require_GET`, `require_POST`, `require_http_methods` | 405 на другие методы |
| `csrf_exempt`, `csrf_protect` | управление CSRF |
| `login_required`, `permission_required` | доступ |
| `cache_page`, `never_cache` | кеширование |
| `gzip_page` | сжатие |

Для классов декоратор оборачивают в `method_decorator` или применяют к результату `as_view()` в URLconf.

## Вопросы с собеседований

<details>
<summary>Чем `path` отличается от `re_path`?</summary>


`path` использует конвертеры и преобразует типы, `re_path` — регулярное выражение, аргументы остаются строками.


</details>

<details>
<summary>Что вернёт `reverse` для маршрута с несуществующим аргументом?</summary>


Бросит `NoReverseMatch`: ни один шаблон не подходит под переданные значения.


</details>

<details>
<summary>Функция или класс представления?</summary>


Функция проще читается для одной нестандартной операции. Класс удобен для наследования поведения и набора HTTP-методов.


</details>

<details>
<summary>Почему нельзя хранить состояние запроса в атрибуте класса?</summary>


Класс один на процесс; значения увидят другие запросы, в том числе чужих пользователей.


</details>

<details>
<summary>Что такое MRO-ловушка с mixin?</summary>


`LoginRequiredMixin` должен стоять левее базового класса представления, иначе его `dispatch` не выполнится первым.


</details>

<details>
<summary>Как Django защищает от XSS в шаблонах и где защита не действует?</summary>


Экранирует переменные. Не защищает `|safe`, `mark_safe`, `{% autoescape off %}`, значения внутри `<script>` и атрибутов без кавычек. Данные для JavaScript передают фильтром `json_script`.


</details>

<details>
<summary>Что делает `{{ block.super }}`?</summary>


Вставляет содержимое того же блока из родительского шаблона.


</details>

<details>
<summary>Как переопределить шаблон стороннего приложения?</summary>


Положить файл с тем же относительным путём в каталог из `DIRS` или в приложение, стоящее раньше в `INSTALLED_APPS`.


</details>

<details>
<summary>Зачем нужен Post/Redirect/Get?</summary>


Чтобы обновление страницы или кнопка «назад» не повторили изменяющий запрос.


</details>

<details>
<summary>Что произойдёт с отсутствующей переменной шаблона?</summary>


Подставится пустая строка (значение `string_if_invalid`). Опечатки поэтому не видны без тестов.


</details>

## Чек-лист code review

- Частные маршруты стоят раньше общих, у маршрутов есть имена.
- Нет изменяемых атрибутов класса представления.
- Изменяющие операции — только POST и с перенаправлением.
- `|safe` и `mark_safe` не применяются к пользовательским данным.
- В шаблонах нет запросов в цикле.

## Связанные материалы

- [01 · Проект и приложения](../01-project-and-apps/overview.ru.md)
- [Декораторы Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Трек FastAPI](../../../fastapi/overview.ru.md)

## Источники

- [URL dispatcher reference](https://docs.djangoproject.com/en/6.1/ref/urls/)
- [Template API](https://docs.djangoproject.com/en/6.1/ref/templates/api/)
- [Class-based views reference](https://docs.djangoproject.com/en/6.1/ref/class-based-views/base/)
