---
title: "Словарь терминов: SQLAlchemy"
lang: ru
track: sqlalchemy
kind: track
doc: glossary
slug: sqlalchemy
tags: [sqlalchemy, glossary]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Словарь терминов: SQLAlchemy

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Engine SQLAlchemy

<!-- match: Engine, `Engine`, `create_engine` -->

Объект, представляющий базу: адрес, диалект и пул соединений. [Подробнее](modules/01-engine-and-connections/basics.ru.md)

## Пул соединений

<!-- match: пул соединений, пула соединений, пуле соединений -->

Набор открытых соединений, переиспользуемых вместо создания новых. [Подробнее](modules/01-engine-and-connections/basics.ru.md)

## Диалект SQLAlchemy

<!-- match: диалект, диалекта, диалектом -->

Слой, учитывающий особенности конкретной СУБД и драйвера. [Подробнее](modules/01-engine-and-connections/basics.ru.md)

## Savepoint

<!-- match: savepoint, `begin_nested` -->

Точка внутри транзакции, до которой можно откатить часть изменений. [Подробнее](modules/01-engine-and-connections/advanced.ru.md)

## SQLAlchemy Core

<!-- match: SQLAlchemy Core, `MetaData` -->

Нижний слой SQLAlchemy: таблицы и SQL-выражения без объектов предметной области. [Подробнее](modules/02-core-queries/basics.ru.md)

## Связанный параметр

<!-- match: связанный параметр, связанные параметры, связанными параметрами -->

Значение запроса, передаваемое отдельно от текста SQL. [Подробнее](modules/02-core-queries/expert.ru.md)

## ORM SQLAlchemy

<!-- match: `DeclarativeBase`, `Mapped`, `mapped_column` -->

Декларативное отображение классов на таблицы в SQLAlchemy. [Подробнее](modules/03-orm-mapping/basics.ru.md)

## Session

<!-- match: `Session` -->

Объект, отслеживающий изменения объектов и записывающий их в базу одной транзакцией. [Подробнее](modules/03-orm-mapping/basics.ru.md)

## relationship

<!-- match: `relationship`, `back_populates` -->

Объявление связи между объектами моделей. [Подробнее](modules/03-orm-mapping/basics.ru.md)

## Unit of work

<!-- match: unit of work, единица работы, единицы работы -->

Накопление изменений объектов и согласованная запись их в базу. [Подробнее](modules/04-session/basics.ru.md)

## Identity map

<!-- match: identity map -->

Словарь сессии «первичный ключ → объект»: одна строка — один объект. [Подробнее](modules/04-session/basics.ru.md)

## Flush

<!-- match: `flush` -->

Отправка накопленных изменений в базу без фиксации транзакции. [Подробнее](modules/04-session/basics.ru.md)

## Внешний ключ (ORM)

<!-- match: внешний ключ, внешнего ключа, внешние ключи, внешних ключей -->

Столбец со значением первичного ключа другой таблицы. [Подробнее](modules/05-relationships/basics.ru.md)

## Каскад (ORM)

<!-- match: каскад, каскады, каскада, каскадов -->

Правило, что происходит со связанными объектами при действии над родителем. [Подробнее](modules/05-relationships/basics.ru.md)

## N+1 запрос

<!-- match: N+1 -->

Один запрос за списком и ещё по запросу на каждый элемент. [Подробнее](modules/06-loading-strategies/basics.ru.md)

## Ленивая загрузка

<!-- match: ленивая загрузка, ленивой загрузки, ленивую загрузку -->

Чтение связанных объектов только при первом обращении. [Подробнее](modules/06-loading-strategies/basics.ru.md)

## Жадная загрузка

<!-- match: жадная загрузка, жадной загрузки, жадную загрузку -->

Чтение связанных объектов вместе с основными. [Подробнее](modules/06-loading-strategies/basics.ru.md)

## CTE

<!-- match: CTE, `cte` -->

Именованный подзапрос в начале запроса (`WITH`); может быть рекурсивным. [Подробнее](modules/07-advanced-queries/basics.ru.md)

## Оконная функция

<!-- match: оконная функция, оконной функции, оконные функции, оконную функцию, `over` -->

Вычисление по соседним строкам, которое не сжимает строки результата. [Подробнее](modules/07-advanced-queries/basics.ru.md)

## Upsert

<!-- match: upsert, `on_conflict_do_update` -->

Вставка, которая при конфликте ключа изменяет существующую строку одной атомарной командой. [Подробнее](modules/07-advanced-queries/basics.ru.md)

## Скалярный подзапрос

<!-- match: скалярный подзапрос, `scalar_subquery` -->

Подзапрос, который возвращает одно значение и используется как число или строка. [Подробнее](modules/07-advanced-queries/basics.ru.md)

## Alembic

<!-- match: Alembic, `alembic` -->

Инструмент миграций для SQLAlchemy: история схемы как цепочка файлов Python. [Подробнее](modules/08-alembic/basics.ru.md)

## Ревизия

<!-- match: ревизия, ревизии, ревизию, ревизий -->

Один шаг истории схемы: файл с функциями `upgrade` и `downgrade` и номером предыдущего шага. [Подробнее](modules/08-alembic/basics.ru.md)

## Автогенерация миграций

<!-- match: автогенерация, автогенерации, автогенерацию, `--autogenerate` -->

Черновик миграции из сравнения моделей с базой; требует проверки человеком. [Подробнее](modules/08-alembic/basics.ru.md)

## Вершина истории

<!-- match: `head`, `heads` -->

Последняя ревизия цепочки; две вершины означают расходящиеся ветки. [Подробнее](modules/08-alembic/expert.ru.md)

## AsyncSession

<!-- match: `AsyncSession`, `async_sessionmaker` -->

Сессия SQLAlchemy для `asyncio`: каждое обращение к базе требует `await`. [Подробнее](modules/09-asyncio/basics.ru.md)

## MissingGreenlet

<!-- match: `MissingGreenlet`, `greenlet_spawn has not been called` -->

Ошибка: скрытый запрос (обычно ленивая загрузка) там, где нельзя подождать базу. [Подробнее](modules/09-asyncio/basics.ru.md)

## awaitable_attrs

<!-- match: `awaitable_attrs`, `AsyncAttrs` -->

Явная загрузка связи одного объекта: `await order.awaitable_attrs.lines`. [Подробнее](modules/09-asyncio/basics.ru.md)

## Транзакция на тест

<!-- match: транзакция на тест, внешняя транзакция, внешнюю транзакцию, внешней транзакции -->

Тест работает внутри транзакции, которую в конце откатывают: данные не остаются. [Подробнее](modules/10-testing/basics.ru.md)

## join_transaction_mode

<!-- match: `join_transaction_mode`, `create_savepoint` -->

Как сессия ведёт себя в чужой транзакции; `create_savepoint` не даёт `commit` закрыть внешнюю. [Подробнее](modules/10-testing/basics.ru.md)

## Наследование в одной таблице

<!-- match: одна таблица, одной таблице -->

Все классы иерархии лежат в одной таблице; лишние для вида столбцы равны `NULL`. [Подробнее](modules/11-inheritance-and-custom-types/basics.ru.md)

## Дискриминатор

<!-- match: дискриминатор, дискриминатора, `polymorphic_on` -->

Столбец, по значению которого ORM выбирает класс строки. [Подробнее](modules/11-inheritance-and-custom-types/basics.ru.md)

## TypeDecorator

<!-- match: `TypeDecorator` -->

Свой тип столбца: переводит значение на пути в базу и обратно. [Подробнее](modules/11-inheritance-and-custom-types/basics.ru.md)

## Hybrid

<!-- match: `hybrid_property`, hybrid -->

Свойство, которое для объекта считается в Python, а в запросе превращается в SQL. [Подробнее](modules/11-inheritance-and-custom-types/basics.ru.md)

## Потерянное обновление

<!-- match: потерянное обновление, потерянного обновления -->

Двое прочитали одно значение, и запись второго стёрла запись первого. [Подробнее](modules/12-concurrency/basics.ru.md)

## Пессимистичная блокировка

<!-- match: пессимистичная блокировка, пессимистичной блокировки, `with_for_update` -->

Строка блокируется при чтении, остальные ждут конца транзакции. [Подробнее](modules/12-concurrency/basics.ru.md)

## Оптимистичная блокировка

<!-- match: оптимистичная блокировка, оптимистичной блокировке, `version_id_col` -->

Конфликт обнаруживается при записи по номеру версии строки. [Подробнее](modules/12-concurrency/basics.ru.md)

## Рекомендательная блокировка

<!-- match: рекомендательная блокировка, рекомендательной блокировки -->

Блокировка числа, а не строки: договорённость между копиями программы. [Подробнее](modules/12-concurrency/expert.ru.md)

## Write skew

<!-- match: write skew, аномалия записи -->

Две транзакции читают общее, меняют разные строки и вместе нарушают правило. [Подробнее](modules/12-concurrency/expert.ru.md)

## max_overflow

<!-- match: `max_overflow`, `pool_size` -->

`pool_size` — постоянные соединения пула, `max_overflow` — временные сверх них. [Подробнее](modules/13-performance-and-pooling/basics.ru.md)

## pool_pre_ping

<!-- match: `pool_pre_ping` -->

Проверка соединения перед выдачей из пула: мёртвое заменяется новым. [Подробнее](modules/13-performance-and-pooling/advanced.ru.md)

## Кэш компиляции

<!-- match: кэш компиляции, кэша компиляции -->

Память о тексте SQL для запросов одинаковой структуры; значения передаются отдельно. [Подробнее](modules/13-performance-and-pooling/advanced.ru.md)
