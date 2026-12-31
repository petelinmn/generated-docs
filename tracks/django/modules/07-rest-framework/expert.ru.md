---
title: "07 · Django REST framework: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 07-rest-framework
part: 2
tags: [django, django-rest-framework, rest-api, serialization, pagination]
versions: "Django 6.1, Django REST framework 3.18; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Django REST framework: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Путь запроса

`dispatch` → разбор тела по `Content-Type` (**parsers**) → аутентификация → права → лимит частоты → метод → сериализация → выбор формата ответа (**renderers**). Исключения `APIException`, `Http404` и `PermissionDenied` превращает в ответ `exception_handler`; остальные дают 500.

| Класс | Что даёт |
|---|---|
| `APIView` | методы `get`, `post` вручную |
| `GenericAPIView` | `queryset`, `serializer_class`, страницы |
| `ListCreateAPIView` и другие | готовые пары операций |
| `ModelViewSet` | все операции, `@action` для своих |

## Проверка данных по порядку

1. поле: тип и валидаторы;
2. `validate_<поле>`;
3. валидаторы класса (`UniqueTogetherValidator`);
4. `validate(self, data)` для правил между полями.

`serializer.data` до `is_valid()` и `validated_data` после — разные вещи. `clean()` модели DRF не вызывает: правила из неё нужно повторить или перенести в общую функцию.

## Лимиты и версии

`DEFAULT_THROTTLE_RATES = {"user": "100/min"}` считает запросы в кэше Django: с кэшем в памяти у каждого процесса свой счётчик, нужен Redis. Версию берут из адреса (`NamespaceVersioning`) или заголовка; `request.version` доступна в представлении.

Описание OpenAPI строит `drf-spectacular`: команда `python manage.py spectacular --file schema.yml`.

> ⚠️ Проверить: `drf-spectacular`, `django-filter` и simplejwt в модуле не запускались.

## Подвохи

- `UniqueValidator` проверяет запросом до сохранения: два одновременных `POST` оба пройдут, и второй упадёт с `IntegrityError` → 500. Ловите её и возвращайте 400.
- `queryset` на уровне класса вычисляется заново для каждого запроса, но `timezone.now()` в нём посчитается один раз при запуске.
- `SerializerMethodField` с запросом внутри — скрытый N+1.
- `PUT` без необязательного поля оставляет старое значение, а не очищает его.
- `DecimalField` отдаётся строкой, чтобы не терять точность (`COERCE_DECIMAL_TO_STRING`).
- Просматриваемый API (browsable API) в production выдаёт лишнее и грузит связанные объекты в выпадающие списки: оставьте только JSON.

## Вопросы с собеседований

<details>
<summary>Что делает сериализатор?</summary>


Преобразует объекты в простые данные и проверяет входные.


</details>

<details>
<summary>Чем `APIView` отличается от viewset?</summary>


Первый описывает методы HTTP, второй — действия над ресурсом, а адреса строит маршрутизатор.


</details>

<details>
<summary>Где проверяются права на объект?</summary>


В `get_object()`; для списка нужен отфильтрованный `queryset`.


</details>

<details>
<summary>403 или 404 для чужого объекта?</summary>


404, если сам факт существования секретен.


</details>

<details>
<summary>Как избежать N+1?</summary>


`select_related` и `prefetch_related` в `get_queryset`, тест на число запросов.


</details>

<details>
<summary>Чем опасно `fields = "__all__"`?</summary>


Новые поля модели сами попадают в API.


</details>

<details>
<summary>Как принять вложенные объекты?</summary>


Переопределить `create`/`update` в транзакции или отдельные адреса.


</details>

<details>
<summary>Почему уникальность нужна и в базе?</summary>


Проверка в сериализаторе не защищает от одновременных запросов.


</details>

<details>
<summary>Как менять API без поломки клиентов?</summary>


Добавлять необязательное, версии для несовместимого, срок отключения.


</details>

<details>
<summary>Когда DRF лишний?</summary>


Пара простых ответов или сервис без моделей Django.


</details>

## Чек-лист code review

- Поля перечислены, служебные — только для чтения.
- Чужие объекты отфильтрованы в `get_queryset`.
- Число запросов не растёт с числом строк.
- Есть страницы и предел их размера.
- Правила между полями и уникальность проверены.

## Связанные материалы

- [Аутентификация и права](../06-auth-and-permissions/overview.ru.md)
- [Запросы](../04-querysets/overview.ru.md)
- [Модели Pydantic](../../../fastapi/modules/03-pydantic-models/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [DRF: validators](https://www.django-rest-framework.org/api-guide/validators/)
- [DRF: throttling](https://www.django-rest-framework.org/api-guide/throttling/)
- [DRF: exceptions](https://www.django-rest-framework.org/api-guide/exceptions/)
