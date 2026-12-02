---
title: "Архитектура плагинов"
lang: ru
track: software-design
kind: recipe
doc: overview
slug: plugin-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [plugin,extensibility,registry,reflection,discovery,versioning,dependency-inversion]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Архитектура плагинов

🌐 **Русский** · [English](overview.en.md)

> Рецепт: расширение приложения без правки ядра — контракт, реестр, обнаружение плагинов, изоляция сбоев и версии контракта.

## Коротко

**Плагин** — часть функциональности, которую подключают к ядру снаружи. Ядро определяет только **контракт** (интерфейс или протокол) и **хост**, который хранит и запускает плагины; конкретные плагины ядро не знает. Это [принцип открытости и закрытости](../../modules/01-solid/overview.ru.md) и [инверсия зависимостей](../../modules/07-dependency-injection/overview.ru.md) на уровне всего приложения. Рабочее решение добавляет три вещи: **обнаружение** (поиск плагинов по соглашению или атрибуту), **изоляцию сбоев** (плохой плагин не роняет хост) и **версию контракта** (несовместимый плагин отклоняется заранее).

## Ключевые идеи

- **Контракт принадлежит ядру,** плагины зависят от ядра, а не наоборот.
- **Реестр** сопоставляет имя и плагин и отвергает дубликаты.
- **Обнаружение** убирает ручную регистрацию: рефлексия по атрибуту (C#), пакеты по соглашению об именах (Python).
- **Сбой плагина не должен ронять хост:** перехват исключений и журнал.
- **Версия контракта** отсекает несовместимые плагины при загрузке.
- **Плагин выполняется с правами хоста:** песочницей это не заменить.
- **Не каждое расширение должно быть плагином:** для двух встроенных вариантов хватит [Strategy](../../modules/05-behavioral-patterns-1/overview.ru.md).

## Минимальный пример

```python
from typing import Protocol

class Plugin(Protocol):                                     # the core knows only this contract
    name: str
    def execute(self, text: str) -> str: ...

class PluginHost:
    def __init__(self): self._plugins: dict[str, Plugin] = {}

    def register(self, plugin: Plugin) -> None:
        if plugin.name in self._plugins:
            raise ValueError(f"duplicate plugin '{plugin.name}'")
        self._plugins[plugin.name] = plugin

    def run(self, name: str, text: str) -> str:
        if name not in self._plugins: raise KeyError(f"no plugin '{name}'")
        return self._plugins[name].execute(text)

    @property
    def names(self): return sorted(self._plugins)

# Plugins live "outside" the core and can be added without editing it
class Upper:
    name = "upper"
    def execute(self, text): return text.upper()

class Reverse:
    name = "reverse"
    def execute(self, text): return text[::-1]

host = PluginHost()
host.register(Upper())
host.register(Reverse())
print(f"plugins: {', '.join(host.names)}")
print(f"upper:   {host.run('upper', 'hello')}")
print(f"reverse: {host.run('reverse', 'hello')}")
try:
    host.register(Upper())
except ValueError as e:
    print(f"error: {e}")
```

```text
plugins: reverse, upper
upper:   HELLO
reverse: olleh
error: duplicate plugin 'upper'
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [минимальном решении](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что взять |
|---|---|
| Сторонние разработчики расширяют продукт | плагины |
| Набор возможностей зависит от установки | плагины и обнаружение |
| Два-три встроенных варианта | Strategy, без плагинов |
| Плагины от недоверенных авторов | изоляция процессом или контейнером |
| Один потребитель и одна реализация | просто класс |

- ❌ Не вводите плагины ради «гибкости»: контракт нужно поддерживать годами.
- ❌ Не выполняйте недоверенный код в процессе хоста.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | контракт, реестр, ручная регистрация |
| [2. Для продакшена](advanced.ru.md) | обнаружение, изоляция сбоев, версия контракта |
| [3. Масштаб и крайние случаи](expert.ru.md) | загрузка из папки, безопасность, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design plugin-architecture level 5` |
| 6. Тесты | пока не созданы — `/learn software-design plugin-architecture level 6` |

## Связанные материалы

- Принципы: [01 · SOLID](../../modules/01-solid/overview.ru.md), [07 · Внедрение зависимостей](../../modules/07-dependency-injection/overview.ru.md), [10 · Архитектурные шаблоны](../../modules/10-architectural-patterns/overview.ru.md)
- Другие рецепты: [Конвейер валидации](../validation-pipeline/overview.ru.md)
- В C#: [Рефлексия и генераторы исходного кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
