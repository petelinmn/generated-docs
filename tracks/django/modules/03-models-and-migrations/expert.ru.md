---
title: "03 · Модели и миграции: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · Модели и миграции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1,5 ч

## Справочник: параметры полей

| Параметр | Смысл |
|---|---|
| `null` | разрешить `NULL` в базе |
| `blank` | разрешить пустое значение при проверке |
| `default` | значение по умолчанию на стороне Python |
| `db_default` | значение по умолчанию в базе |
| `unique` | уникальный индекс |
| `db_index` | обычный индекс |
| `choices` | допустимые значения с подписями |
| `validators` | функции проверки для `full_clean` и форм |
| `editable` | показывать ли в формах |
| `db_column` | имя столбца |
| `help_text`, `verbose_name` | подписи |

## Наследование моделей

| Вид | Таблицы | Когда |
|---|---|---|
| абстрактная (`abstract = True`) | только у наследников | общие поля |
| многотабличная | своя у каждого, связаны `OneToOne` | редко: каждый запрос наследника требует соединения |
| прокси (`proxy = True`) | та же | другое поведение и порядок без новых столбцов |

```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.db import models


class Stamped(models.Model):
    created = models.DateTimeField(auto_now_add=True)

    class Meta:
        abstract = True
        app_label = "shop"


class Order(Stamped):
    number = models.IntegerField()

    class Meta:
        app_label = "shop"


class GiftOrder(Order):
    message = models.CharField(max_length=100)

    class Meta:
        app_label = "shop"


class PaidOrder(Order):
    class Meta:
        app_label = "shop"
        proxy = True


for model in (Order, GiftOrder, PaidOrder):
    print(model.__name__, model._meta.db_table, [f.name for f in model._meta.local_fields])
```

```text
Order shop_order ['id', 'created', 'number']
GiftOrder shop_giftorder ['order_ptr', 'message']
PaidOrder shop_order []
```

## Как миграции знают состояние

Autodetector не читает базу. Он восстанавливает «состояние проекта», прокручивая операции всех миграций в памяти, и сравнивает его с моделями. Поэтому:

- расхождение базы и миграций `makemigrations` не заметит;
- удаление файлов миграций ломает историю;
- `RunSQL` не меняет состояние, пока не переданы `state_operations`.

Применённые миграции записаны в таблице `django_migrations`. Порядок задаётся `dependencies`, а не именами файлов.

На PostgreSQL миграция выполняется в транзакции и откатывается целиком при ошибке; на MySQL изменения схемы транзакцией не откатываются. Для `CREATE INDEX CONCURRENTLY` миграцию делают неатомарной (`atomic = False`).

## Подвох: save() перезаписывает все столбцы

```python
import django
from django.conf import settings

settings.configure(DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}})
django.setup()

from django.db import connection, models


class Item(models.Model):
    name = models.CharField(max_length=20)
    stock = models.IntegerField(default=0)

    class Meta:
        app_label = "shop"


with connection.schema_editor() as editor:
    editor.create_model(Item)

Item.objects.create(name="Sencha", stock=10)
first = Item.objects.get(name="Sencha")
second = Item.objects.get(name="Sencha")
first.stock = 9
first.save()
second.name = "Sencha Premium"
second.save()                       # writes every column, including the stale stock
print(Item.objects.values().get())

first = Item.objects.get()
second = Item.objects.get()
first.stock = 7
first.save(update_fields=["stock"])
second.name = "Sencha"
second.save(update_fields=["name"])  # only the changed column
print(Item.objects.values().get())
```

```text
{'id': 1, 'name': 'Sencha Premium', 'stock': 10}
{'id': 1, 'name': 'Sencha', 'stock': 7}
```

Первый сценарий потерял списание со склада: второй объект записал устаревший `stock`. Для счётчиков используют `update_fields`, выражения `F()` или блокировку строки.

## Подвох: сигналы и массовые операции

`QuerySet.update()`, `bulk_create()` и `bulk_update()` не вызывают `save()`: не работают переопределённый `save`, сигналы `pre_save` и `post_save`, `auto_now`. `QuerySet.delete()` сигналы удаления вызывает, но метод `delete()` модели — нет.

## Вопросы с собеседований

<details>
<summary>Чем `null=True` отличается от `blank=True`?</summary>


`null` — про столбец базы, `blank` — про проверку значения в формах и `full_clean`.


</details>

<details>
<summary>`default` и `db_default`?</summary>


`default` подставляет Python при создании объекта; `db_default` — база, в том числе при вставке в обход ORM.


</details>

<details>
<summary>Что делают `makemigrations` и `migrate`?</summary>


Первая пишет файлы операций по разнице моделей и истории, вторая выполняет неприменённые операции в базе.


</details>

<details>
<summary>Можно ли править применённую миграцию?</summary>


Нет: базы, где она выполнена, не выполнят её повторно и разойдутся. Добавляют новую.


</details>

<details>
<summary>Почему в миграции данных нельзя импортировать модель?</summary>


Импортированная модель соответствует нынешнему коду, а таблица на этом шаге может не иметь новых столбцов.


</details>

<details>
<summary>Как переименовать поле без потери данных?</summary>


`makemigrations` предложит `RenameField`; нужно подтвердить переименование. Иначе будут удаление и добавление.


</details>

<details>
<summary>Когда использовать ограничения базы вместо проверок в коде?</summary>


Когда правило должно выполняться всегда: при конкуренции и при записи не только из этого кода.


</details>

<details>
<summary>Что такое прокси-модель?</summary>


Класс с тем же набором столбцов и другой логикой: порядок, менеджер, методы.


</details>

<details>
<summary>Почему многотабличное наследование часто считают ловушкой?</summary>


Неявное соединение таблиц на каждом обращении и вставки в две таблицы.


</details>

<details>
<summary>Что делает `related_name="+"`?</summary>


Отключает обратный доступ со связанной модели.


</details>

## Чек-лист code review

- Миграция есть в PR и соответствует изменению модели.
- `on_delete` выбран осознанно.
- Инварианты закреплены ограничениями базы.
- Деньги — `DecimalField`.
- Миграция данных обратима и использует `apps.get_model`.
- Изменение большой таблицы не блокирует её надолго.

## Связанные материалы

- [01 · Проект и приложения](../01-project-and-apps/overview.ru.md)
- [02 · Представления, URL, шаблоны](../02-views-urls-templates/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Трек SQLAlchemy](../../../sqlalchemy/overview.ru.md)

## Источники

- [Model field options](https://docs.djangoproject.com/en/6.1/ref/models/fields/#field-options)
- [Model inheritance](https://docs.djangoproject.com/en/6.1/topics/db/models/#model-inheritance)
- [Migration operations](https://docs.djangoproject.com/en/6.1/ref/migration-operations/)
