---
title: "08 · Тестирование: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [django, testing, pytest, test-data, integration-tests]
versions: "Django 6.1, pytest-django 4.14, factory_boy 3.3; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Как устроена изоляция

`TestCase` открывает транзакцию на класс (для `setUpTestData`) и точку сохранения на каждый тест. Поэтому `atomic` внутри кода тоже становится точкой сохранения, а настоящего `COMMIT` нет. `TransactionTestCase` вместо отката очищает таблицы и потому медленнее; Django запускает такие тесты после обычных.

## Скорость

| Приём | Почему помогает |
|---|---|
| `--parallel` | процесс и база на каждое ядро |
| `--keepdb` | не создавать базу заново |
| `PASSWORD_HASHERS = [MD5PasswordHasher]` в тестовых настройках | настоящий хеш намеренно медленный |
| `setUpTestData` вместо `setUp` | данные создаются раз на класс |
| `SimpleTestCase` | нет транзакций |

## Миграции

Обычный прогон создаёт таблицы миграциями: ошибка в них заметна сразу. Забытую миграцию ловит `python manage.py makemigrations --check` в CI. Перенос данных проверяют `MigrationExecutor`: накатить до предыдущей, создать данные, накатить следующую.

## Подвохи

- SQLite в тестах и PostgreSQL в работе — разные базы: другие типы, регистр в `LIKE`, `select_for_update` молча не блокирует. Тестируйте на той же СУБД.
- `Client` по умолчанию не проверяет CSRF: `Client(enforce_csrf_checks=True)`.
- `DEBUG` в тестах всегда `False`, что бы ни стояло в настройках.
- Исключение в представлении клиент пробрасывает в тест; для проверки страницы 500 нужен `raise_request_exception=False`.
- Кэш между тестами не очищается: `cache.clear()` или `DummyCache`.
- После `IntegrityError` внутри `TestCase` нельзя делать запросы: оберните ожидаемую ошибку в `transaction.atomic()`.
- Первое письмо в прогоне может стоить секунд: Django узнаёт имя компьютера через DNS. Прогон из базовой теории потратил на это почти всё время, а pytest-django подставляет готовое имя, поэтому похожие проверки заняли меньше секунды.
- Порядок тестов не гарантирован; `--shuffle` находит зависимые.

## Вопросы с собеседований

<details>
<summary>Чем `TestCase` отличается от `TransactionTestCase`?</summary>


Первый откатывает транзакцию, второй действительно фиксирует и очищает таблицы.


</details>

<details>
<summary>Почему `on_commit` не срабатывает в `TestCase`?</summary>


Внешняя транзакция никогда не фиксируется.


</details>

<details>
<summary>`setUp` или `setUpTestData`?</summary>


Второй создаёт данные один раз на класс, быстрее.


</details>

<details>
<summary>Как проверить отправку письма?</summary>


`mail.outbox`: в тестах почтовый бэкенд хранит письма в памяти.


</details>

<details>
<summary>Как проверить права?</summary>


`force_login` разными пользователями и ожидание 403, 404 или перенаправления.


</details>

<details>
<summary>Как поймать N+1?</summary>


`assertNumQueries` с разным числом объектов.


</details>

<details>
<summary>Фабрики или фикстуры JSON?</summary>


Фабрики: данные рядом с тестом и переживают изменение модели.


</details>

<details>
<summary>Что подменять, а что нет?</summary>


Внешние сервисы и время — да; свою базу и ORM — нет.


</details>

<details>
<summary>Как ускорить набор?</summary>


Параллельность, быстрый хеш паролей, меньше базы, `--keepdb`.


</details>

<details>
<summary>Как проверить миграцию данных?</summary>


Накатить схему до неё, создать строки, применить и сравнить.


</details>

## Чек-лист code review

- Проверены отказ и права, а не только успех.
- Тест падает, если убрать исправление.
- Нет внешней сети и текущего времени.
- СУБД та же, что в работе.
- Данные создаются рядом с тестом.

## Связанные материалы

- [Django REST framework](../07-rest-framework/overview.ru.md)
- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [Интеграционные тесты ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md)

## Источники

- [Django: TransactionTestCase](https://docs.djangoproject.com/en/6.1/topics/testing/tools/#transactiontestcase)
- [Django: speeding up the tests](https://docs.djangoproject.com/en/6.1/topics/testing/overview/#speeding-up-the-tests)
