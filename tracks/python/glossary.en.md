---
title: "Glossary: Python"
lang: en
track: python
kind: track
doc: glossary
slug: python
tags: [python, glossary]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Glossary: Python

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## CPython

<!-- match: CPython -->

The reference Python implementation in C: it compiles code to bytecode and runs it. [More](modules/01-environment/basics.en.md)

## REPL

<!-- match: REPL -->

The interactive console: type an expression and see the result at once. [More](modules/01-environment/basics.en.md)

## Virtual environment

<!-- match: virtual environment, virtual environments, venv -->

A separate folder with the interpreter and packages of one project. [More](modules/01-environment/basics.en.md)

## uv

<!-- match: =uv -->

A fast manager of Python packages, environments and versions. [More](modules/01-environment/basics.en.md)

## PyPI

<!-- match: PyPI -->

The public Python package index. [More](modules/16-packaging/basics.en.md)

## Mutable and immutable

<!-- match: mutable, immutable -->

A mutable object (`list`, `dict`) changes in place; an immutable one (`str`, `tuple`) can only be replaced. [More](modules/02-types-and-data-structures/basics.en.md)

## Tuple

<!-- match: tuple, tuples -->

An immutable sequence of values. [More](modules/02-types-and-data-structures/basics.en.md)

## Hashable

<!-- match: hashable -->

An object with a stable hash: it can be a `dict` key or a `set` element. [More](modules/02-types-and-data-structures/basics.en.md)

## *args and **kwargs

<!-- match: `*args`, `**kwargs` -->

Accepting any number of positional (`*args`) and keyword (`**kwargs`) arguments. [More](modules/03-control-flow-and-functions/basics.en.md)

## Module and package

<!-- match: `__init__.py`, __init__.py, `sys.path` -->

A module is a `.py` file, a package a folder of modules; `sys.path` decides where `import` looks. [More](modules/04-modules-and-packages/basics.en.md)

## Dunder methods

<!-- match: dunder, dunder methods, special methods -->

Double-underscore methods (`__len__`, `__eq__`) through which objects support language syntax. [More](modules/17-data-model-internals/basics.en.md)

## dataclass

<!-- match: dataclass, dataclasses -->

A decorator that generates `__init__`, `__repr__` and equality from annotated fields. [More](modules/05-oop/basics.en.md)

## MRO

<!-- match: MRO, method resolution order -->

The order in which classes are searched for a method under inheritance. [More](modules/05-oop/basics.en.md)

## property

<!-- match: `property`, `@property` -->

An attribute whose reading and writing run methods. [More](modules/05-oop/basics.en.md)

## Context manager

<!-- match: context manager, context managers -->

An object for `with`: it guarantees setup and release of a resource. [More](modules/06-exceptions-and-context-managers/basics.en.md)

## Exception

<!-- match: exception, exceptions -->

An error object that interrupts execution and travels up the calls until caught. [More](modules/06-exceptions-and-context-managers/basics.en.md)

## ExceptionGroup

<!-- match: ExceptionGroup, `except*` -->

Several exceptions in one object, handled with `except*`. [More](modules/06-exceptions-and-context-managers/basics.en.md)

## Iterator

<!-- match: iterator, iterators -->

An object that yields elements one by one through `next()`; once exhausted it stays empty. [More](modules/07-iterators-and-generators/basics.en.md)

## Iterable

<!-- match: iterable, iterables -->

Anything `for` can walk: an iterator is obtained from it. [More](modules/07-iterators-and-generators/basics.en.md)

## Generator

<!-- match: generator, generators, `yield` -->

A function with `yield`: values are computed on demand and state is kept between them. [More](modules/07-iterators-and-generators/basics.en.md)

## Comprehension

<!-- match: comprehension, comprehensions, генератор списка, генераторы списков -->

A short form for building a collection: `[x * 2 for x in items]`. [More](modules/08-comprehensions-and-functional/basics.en.md)

## Lambda

<!-- match: lambda, lambdas -->

An anonymous single-expression function. [More](modules/08-comprehensions-and-functional/basics.en.md)

## Type hints

<!-- match: type hint, type hints, type annotation, type annotations -->

Type declarations for checkers and editors; the interpreter does not enforce them. [More](modules/09-type-hints/basics.en.md)

## mypy

<!-- match: mypy, pyright -->

Static type checkers that verify annotations without running the code. [More](modules/09-type-hints/basics.en.md)

## Protocol

<!-- match: =Protocol, structural typing -->

An interface defined by methods: any class that has them fits, without inheritance. [More](modules/09-type-hints/basics.en.md)

## Decorator

<!-- match: decorator, decorators -->

A function that takes a function or class and returns a replacement; applied with `@`. [More](modules/10-decorators-and-closures/basics.en.md)

## Closure

<!-- match: closure, closures -->

A function together with the outer function's variables it uses. [More](modules/10-decorators-and-closures/basics.en.md)

## Encoding

<!-- match: encoding -->

The rule that turns text into bytes, usually UTF-8. [More](modules/11-files-and-io/basics.en.md)

## pytest

<!-- match: pytest -->

The most widely used Python testing framework. [More](modules/12-testing-pytest/basics.en.md)

## Fixture

<!-- match: fixture, fixtures -->

A function preparing data or a resource for a test; pytest injects it by parameter name. [More](modules/12-testing-pytest/basics.en.md)

## Mock

<!-- match: mock, mocks, mocking -->

A stand-in object that records calls and returns what you set. [More](modules/13-testing-advanced/basics.en.md)

## asyncio

<!-- match: asyncio -->

The standard library for asynchronous programming with coroutines. [More](modules/14-asyncio/basics.en.md)

## Coroutine

<!-- match: coroutine, coroutines -->

An `async def` function: it pauses at `await` and lets others run. [More](modules/14-asyncio/basics.en.md)

## Event loop

<!-- match: event loop -->

The scheduler that runs ready coroutines one at a time in a single thread. [More](modules/14-asyncio/basics.en.md)

## TaskGroup

<!-- match: TaskGroup -->

A group of asyncio tasks: it waits for all and cancels the rest if one fails. [More](modules/14-asyncio/basics.en.md)

## GIL

<!-- match: GIL -->

Global Interpreter Lock: in the standard CPython build only one thread runs bytecode at a time. [More](modules/15-concurrency/basics.en.md)

## Free-threaded

<!-- match: free-threaded, free threading -->

A CPython build without the GIL, where threads run in parallel. [More](modules/15-concurrency/basics.en.md)

## multiprocessing

<!-- match: multiprocessing, ProcessPoolExecutor -->

Parallelism with separate processes, each with its own interpreter and memory. [More](modules/15-concurrency/basics.en.md)

## Wheel

<!-- match: =wheel, `wheel`, `.whl` -->

The ready-to-install Python package format. [More](modules/16-packaging/basics.en.md)

## pyproject.toml

<!-- match: pyproject.toml -->

The file with project metadata, dependencies and tool settings. [More](modules/16-packaging/basics.en.md)

## Descriptor

<!-- match: descriptor, descriptors -->
<!-- in: modules/17-data-model-internals, modules/05-oop -->

An object with `__get__`/`__set__` that controls access to a class attribute. [More](modules/17-data-model-internals/basics.en.md)

## Metaclass

<!-- match: metaclass, metaclasses -->

A class whose instances are classes. [More](modules/17-data-model-internals/basics.en.md)

## __slots__

<!-- match: __slots__ -->

A fixed set of attributes without an instance dictionary: less memory. [More](modules/17-data-model-internals/basics.en.md)

## Reference counting

<!-- match: reference counting, reference count, refcount -->

CPython frees an object when no references remain; a separate collector handles cycles. [More](modules/17-data-model-internals/basics.en.md)

## Bytecode

<!-- match: bytecode -->

The intermediate instructions the interpreter executes. [More](modules/18-performance/basics.en.md)

## Profiler

<!-- match: profiler, profiling -->

A tool showing where a program spends time or memory. [More](modules/18-performance/basics.en.md)

## FastAPI

<!-- match: FastAPI -->

A web framework that uses type hints for validation and API documentation. [More](modules/19-web-fastapi/basics.en.md)

## ASGI

<!-- match: ASGI, uvicorn -->

The interface between async web applications and servers; uvicorn is such a server. [More](modules/19-web-fastapi/basics.en.md)

## Pydantic

<!-- match: Pydantic -->

A library that validates and converts data according to type hints. [More](libraries/pydantic/basics.en.md)

## ORM

<!-- match: ORM, SQLAlchemy -->

Mapping database tables to Python objects. [More](modules/20-databases/basics.en.md)

## DataFrame

<!-- match: DataFrame, pandas, Polars -->

A table with named columns for data analysis. [More](modules/21-data-analysis/basics.en.md)

## NumPy

<!-- match: NumPy -->

The library of fast multidimensional arrays. [More](modules/21-data-analysis/basics.en.md)

## Middleware

<!-- match: middleware -->

A layer that processes every request before and after the handler. [More](modules/19-web-fastapi/basics.en.md)

## JWT

<!-- match: JWT -->

A signed token with data about a user; the signature prevents tampering but does not hide the contents. [More](recipes/fastapi-auth/basics.en.md)

## Regular expression

<!-- match: regular expression, regular expressions, regex -->

A text template for searching, extracting and replacing. [More](modules/11a-regex/basics.en.md)

## ReDoS

<!-- match: =ReDoS -->

A program hanging because of exponential backtracking in a regular expression. [More](modules/11a-regex/basics.en.md)

## Naive and aware time

<!-- match: naive datetime, naive time, aware -->

A naive value does not know its time zone, an aware one does. [More](modules/11b-dates-and-time/basics.en.md)
