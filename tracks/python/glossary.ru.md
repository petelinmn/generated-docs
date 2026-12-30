---
title: "Словарь терминов: Python"
lang: ru
track: python
kind: track
doc: glossary
slug: python
tags: [python, glossary]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Словарь терминов: Python

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## CPython

<!-- match: CPython -->

Основная реализация Python на C: компилирует код в байт-код и исполняет его. [Подробнее](modules/01-environment/basics.ru.md)

## REPL

<!-- match: REPL -->

Интерактивная консоль: вводите выражение и сразу видите результат. [Подробнее](modules/01-environment/basics.ru.md)

## Виртуальное окружение

<!-- match: виртуальное окружение, виртуального окружения, виртуальном окружении, venv -->

Отдельная папка с интерпретатором и пакетами проекта. [Подробнее](modules/01-environment/basics.ru.md)

## uv

<!-- match: =uv -->

Быстрый менеджер пакетов, окружений и версий Python. [Подробнее](modules/01-environment/basics.ru.md)

## PyPI

<!-- match: PyPI -->

Общий репозиторий пакетов Python. [Подробнее](modules/16-packaging/basics.ru.md)

## Изменяемый и неизменяемый

<!-- match: изменяемый, изменяемые, изменяемых, неизменяемый, неизменяемые, неизменяемых, mutable, immutable -->

Изменяемый объект (`list`, `dict`) меняют на месте, неизменяемый (`str`, `tuple`) — только заменяют новым. [Подробнее](modules/02-types-and-data-structures/basics.ru.md)

## Кортеж

<!-- match: кортеж, кортежа, кортежи, кортежей, `tuple` -->

Неизменяемая последовательность значений. [Подробнее](modules/02-types-and-data-structures/basics.ru.md)

## Хешируемость

<!-- match: хешируемый, хешируемые, хешируемых, hashable -->

Объект с неизменным хешем: может быть ключом `dict` или элементом `set`. [Подробнее](modules/02-types-and-data-structures/basics.ru.md)

## *args и **kwargs

<!-- match: `*args`, `**kwargs` -->

Приём произвольного числа позиционных (`*args`) и именованных (`**kwargs`) аргументов. [Подробнее](modules/03-control-flow-and-functions/basics.ru.md)

## Модуль и пакет

<!-- match: `__init__.py`, __init__.py, `sys.path` -->

Модуль — файл `.py`, пакет — папка модулей; `sys.path` определяет, где их ищут при `import`. [Подробнее](modules/04-modules-and-packages/basics.ru.md)

## Дандер-методы

<!-- match: dunder, дандер-методы, дандер-методов, специальные методы, специальных методов -->

Методы с двойным подчёркиванием (`__len__`, `__eq__`), через которые объект поддерживает синтаксис языка. [Подробнее](modules/17-data-model-internals/basics.ru.md)

## dataclass

<!-- match: dataclass, dataclasses -->

Декоратор, создающий `__init__`, `__repr__` и сравнение по аннотированным полям. [Подробнее](modules/05-oop/basics.ru.md)

## MRO

<!-- match: MRO, method resolution order -->

Порядок, в котором ищут метод по классам при наследовании. [Подробнее](modules/05-oop/basics.ru.md)

## property

<!-- match: `property`, `@property` -->

Атрибут, чтение и запись которого выполняют методы. [Подробнее](modules/05-oop/basics.ru.md)

## Менеджер контекста

<!-- match: менеджер контекста, менеджера контекста, менеджеры контекста, контекстный менеджер, контекстного менеджера, context manager -->

Объект для `with`: гарантированно выполняет подготовку и освобождение ресурса. [Подробнее](modules/06-exceptions-and-context-managers/basics.ru.md)

## Исключение

<!-- match: исключение, исключения, исключений, исключению -->

Объект ошибки, который прерывает выполнение и поднимается по вызовам, пока его не перехватят. [Подробнее](modules/06-exceptions-and-context-managers/basics.ru.md)

## ExceptionGroup

<!-- match: ExceptionGroup, `except*` -->

Несколько исключений одним объектом; разбирают конструкцией `except*`. [Подробнее](modules/06-exceptions-and-context-managers/basics.ru.md)

## Итератор

<!-- match: итератор, итератора, итераторы, итераторов, iterator -->

Объект, выдающий элементы по одному через `next()`; после исчерпания пуст. [Подробнее](modules/07-iterators-and-generators/basics.ru.md)

## Итерируемый объект

<!-- match: итерируемый, итерируемые, итерируемого, iterable -->

Всё, по чему можно пройти `for`: из него получают итератор. [Подробнее](modules/07-iterators-and-generators/basics.ru.md)

## Генератор

<!-- match: генератор, генератора, генераторы, генераторов, генератором, generator, `yield` -->

Функция с `yield`: значения вычисляются по мере запроса, состояние сохраняется между ними. [Подробнее](modules/07-iterators-and-generators/basics.ru.md)

## Comprehension

<!-- match: comprehension, comprehensions, генератор списка, генераторы списков -->

Краткая запись построения коллекции: `[x * 2 for x in items]`. [Подробнее](modules/08-comprehensions-and-functional/basics.ru.md)

## Лямбда

<!-- match: лямбда, лямбды, лямбду, lambda -->

Анонимная функция из одного выражения. [Подробнее](modules/08-comprehensions-and-functional/basics.ru.md)

## Аннотации типов

<!-- match: аннотации типов, аннотаций типов, аннотация типа, type hint, type hints -->

Указания типов для анализаторов и редакторов; сам интерпретатор их не проверяет. [Подробнее](modules/09-type-hints/basics.ru.md)

## mypy

<!-- match: mypy, pyright -->

Статические анализаторы типов, проверяющие аннотации без запуска кода. [Подробнее](modules/09-type-hints/basics.ru.md)

## Protocol

<!-- match: =Protocol, структурная типизация, структурной типизации -->

Интерфейс по набору методов: подходит любой класс, у которого они есть, без наследования. [Подробнее](modules/09-type-hints/basics.ru.md)

## Декоратор

<!-- match: декоратор, декоратора, декораторы, декораторов, декоратором, decorator -->

Функция, принимающая функцию или класс и возвращающая замену; пишется через `@`. [Подробнее](modules/10-decorators-and-closures/basics.ru.md)

## Замыкание

<!-- match: замыкание, замыкания, замыканий, замыканию, closure -->

Функция вместе с переменными внешней функции, которые она использует. [Подробнее](modules/10-decorators-and-closures/basics.ru.md)

## Кодировка

<!-- match: кодировка, кодировки, кодировку, encoding -->

Правило перевода текста в байты, обычно UTF-8. [Подробнее](modules/11-files-and-io/basics.ru.md)

## pytest

<!-- match: pytest -->

Самый распространённый фреймворк тестирования Python. [Подробнее](modules/12-testing-pytest/basics.ru.md)

## Фикстура

<!-- match: фикстура, фикстуры, фикстур, фикстуру, fixture -->

Функция, готовящая данные или ресурс для теста; pytest подставляет её по имени параметра. [Подробнее](modules/12-testing-pytest/basics.ru.md)

## Mock

<!-- match: mock, mocks, мок, моки, моков, mocking -->

Подменный объект, который запоминает вызовы и возвращает заданное. [Подробнее](modules/13-testing-advanced/basics.ru.md)

## asyncio

<!-- match: asyncio -->

Стандартная библиотека асинхронного программирования на корутинах. [Подробнее](modules/14-asyncio/basics.ru.md)

## Корутина

<!-- match: корутина, корутины, корутин, корутину, coroutine -->

Функция `async def`: приостанавливается на `await`, уступая выполнение другим. [Подробнее](modules/14-asyncio/basics.ru.md)

## Event loop

<!-- match: event loop, цикл событий, цикла событий, цикле событий -->

Планировщик, который по очереди выполняет готовые корутины в одном потоке. [Подробнее](modules/14-asyncio/basics.ru.md)

## TaskGroup

<!-- match: TaskGroup -->

Группа задач asyncio: ждёт все и отменяет остальные, если одна упала. [Подробнее](modules/14-asyncio/basics.ru.md)

## GIL

<!-- match: GIL -->

Global Interpreter Lock: в обычной сборке CPython байт-код одновременно выполняет только один поток. [Подробнее](modules/15-concurrency/basics.ru.md)

## Free-threaded

<!-- match: free-threaded, free threading -->

Сборка CPython без GIL, в которой потоки работают параллельно. [Подробнее](modules/15-concurrency/basics.ru.md)

## multiprocessing

<!-- match: multiprocessing, ProcessPoolExecutor -->

Параллельность на отдельных процессах: у каждого свой интерпретатор и память. [Подробнее](modules/15-concurrency/basics.ru.md)

## Wheel

<!-- match: =wheel, `wheel`, `.whl` -->

Готовый к установке формат пакета Python. [Подробнее](modules/16-packaging/basics.ru.md)

## pyproject.toml

<!-- match: pyproject.toml -->

Файл с метаданными проекта, зависимостями и настройками инструментов. [Подробнее](modules/16-packaging/basics.ru.md)

## Дескриптор

<!-- match: дескриптор, дескриптора, дескрипторы, дескрипторов, descriptor -->
<!-- in: modules/17-data-model-internals, modules/05-oop -->

Объект с `__get__`/`__set__`, управляющий доступом к атрибуту класса. [Подробнее](modules/17-data-model-internals/basics.ru.md)

## Метакласс

<!-- match: метакласс, метакласса, метаклассы, метаклассов, metaclass -->

Класс, создающий классы. [Подробнее](modules/17-data-model-internals/basics.ru.md)

## __slots__

<!-- match: __slots__ -->

Фиксированный набор атрибутов без словаря экземпляра: меньше памяти. [Подробнее](modules/17-data-model-internals/basics.ru.md)

## Подсчёт ссылок

<!-- match: подсчёт ссылок, подсчёта ссылок, счётчик ссылок, счётчика ссылок, reference counting, refcount -->

CPython освобождает объект, когда на него не осталось ссылок; циклы убирает отдельный сборщик. [Подробнее](modules/17-data-model-internals/basics.ru.md)

## Байт-код

<!-- match: байт-код, байт-кода, байт-коде, bytecode -->

Промежуточные инструкции, которые исполняет интерпретатор. [Подробнее](modules/18-performance/basics.ru.md)

## Профилировщик

<!-- match: профилировщик, профилировщика, профайлер, профилирование, профилирования, profiler, profiling -->

Инструмент, показывающий, где программа тратит время или память. [Подробнее](modules/18-performance/basics.ru.md)

## FastAPI

<!-- match: FastAPI -->

Веб-фреймворк, использующий аннотации типов для проверки данных и документации API. [Подробнее](modules/19-web-fastapi/basics.ru.md)

## ASGI

<!-- match: ASGI, uvicorn -->

Стандарт связи асинхронных веб-приложений с сервером; uvicorn — такой сервер. [Подробнее](modules/19-web-fastapi/basics.ru.md)

## Pydantic

<!-- match: Pydantic -->

Библиотека проверки и преобразования данных по аннотациям типов. [Подробнее](libraries/pydantic/basics.ru.md)

## ORM

<!-- match: ORM, SQLAlchemy -->

Отображение таблиц базы на объекты Python. [Подробнее](modules/20-databases/basics.ru.md)

## DataFrame

<!-- match: DataFrame, pandas, Polars -->

Таблица с именованными колонками для анализа данных. [Подробнее](modules/21-data-analysis/basics.ru.md)

## NumPy

<!-- match: NumPy -->

Библиотека быстрых многомерных массивов. [Подробнее](modules/21-data-analysis/basics.ru.md)

## Middleware

<!-- match: middleware -->

Прослойка, обрабатывающая каждый запрос до и после обработчика. [Подробнее](modules/19-web-fastapi/basics.ru.md)

## JWT

<!-- match: JWT -->

Подписанный токен с данными о пользователе; подпись защищает от подмены, но не скрывает содержимое. [Подробнее](recipes/fastapi-auth/basics.ru.md)

## Регулярное выражение

<!-- match: регулярное выражение, регулярные выражения, регулярных выражений, регулярка, регулярки -->

Шаблон текста для поиска, извлечения и замены. [Подробнее](modules/11a-regex/basics.ru.md)

## ReDoS

<!-- match: =ReDoS -->

Зависание программы из-за экспоненциального перебора в регулярном выражении. [Подробнее](modules/11a-regex/basics.ru.md)

## Наивное и aware время

<!-- match: наивный datetime, наивное время, наивные значения, aware -->

Наивное значение не знает часового пояса, aware — знает. [Подробнее](modules/11b-dates-and-time/basics.ru.md)
