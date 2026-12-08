---
title: "Внедрение зависимостей и инверсия управления"
lang: ru
track: software-design
kind: module
doc: overview
slug: 07-dependency-injection
part: 2
levels: [1, 2, 3, 4]
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-08
---

# Внедрение зависимостей и инверсия управления

🌐 **Русский** · [English](overview.en.md)

> Как объект получает то, от чего зависит: снаружи, а не создавая сам. Инъекция через конструктор, корень композиции, контейнер, время жизни служб и почему локатор служб считают антипаттерном.

## Коротко

**Внедрение зависимостей** (dependency injection, DI) — приём, при котором объект получает свои зависимости извне (чаще всего через конструктор), а не создаёт их сам. Это практическая реализация [принципа инверсии зависимостей](../01-solid/overview.ru.md): класс зависит от интерфейса, а конкретную реализацию подставляет тот, кто собирает программу. **Инверсия управления** (inversion of control, IoC) — более общая идея: не код вызывает библиотеку, а каркас вызывает код. **Контейнер** автоматизирует сборку графа объектов, **корень композиции** (composition root) — единственное место, где этот граф собирается.

## Ключевые идеи

- **Зависимость приходит снаружи**: класс объявляет, что ему нужно, в конструкторе, и его легко тестировать с подменой.
- **DI не равно контейнеру**: ручная сборка в `Main` — тоже DI.
- **Корень композиции**: конкретные классы известны только в одном месте, у входа в приложение.
- **У каждой службы своё время жизни**: singleton, scoped, transient; ошибки времени жизни дают трудные баги.
- **Локатор служб — антипаттерн**: он прячет зависимости и переносит ошибки в рантайм.
- **Много параметров конструктора — сигнал**: класс делает слишком много ([SRP](../01-solid/overview.ru.md)).
- **В Python контейнер нужен редко**: хватает параметров и функций.

## Минимальный пример

Зависимость не создаётся внутри, а передаётся в конструктор, поэтому в тесте её можно заменить:

```python
class Smtp:
    def send(self, to: str) -> str:
        return f"smtp -> {to}"


class SignupBad:
    def __init__(self) -> None:
        self._mailer = Smtp()                    # creates its own dependency: cannot be replaced

    def register(self, email: str) -> str:
        return self._mailer.send(email)


class FakeMailer:
    def __init__(self) -> None:
        self.sent = []

    def send(self, to: str) -> str:
        self.sent.append(to)
        return "fake"


class SignupGood:
    def __init__(self, mailer) -> None:          # the dependency comes from outside (constructor injection)
        self._mailer = mailer

    def register(self, email: str) -> str:
        return self._mailer.send(email)


print(SignupBad().register("a@x.io"))            # always real SMTP, even in a test
fake = FakeMailer()
SignupGood(fake).register("a@x.io")              # a test passes a fake
print(f"fake got: {','.join(fake.sent)}")
print(SignupGood(Smtp()).register("a@x.io"))
```

```text
smtp -> a@x.io
fake got: a@x.io
smtp -> a@x.io
```

Все примеры запускались на C# (.NET 11, `Microsoft.Extensions.DependencyInjection` 11.0.0) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Нужно | Подход |
|---|---|
| Подменять реализации (тест, другая среда) | внедрение через конструктор |
| Собрать большой граф объектов автоматически | контейнер |
| Небольшая программа или скрипт | ручная сборка в корне композиции |
| Получить объект «откуда угодно» | не нужно: это локатор служб |

- ❌ Не создавайте зависимости через `new` внутри бизнес-классов.
- ❌ Не передавайте контейнер в классы и не вызывайте `GetService` из бизнес-кода.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | внедрение через конструктор, корень композиции, контейнер, время жизни, локатор |
| [2. Продвинутая теория](advanced.ru.md) | способы внедрения, захваченные зависимости, циклы, несколько реализаций, DI в Python |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 07-dependency-injection level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 07-dependency-injection level 6` |

## Связанные материалы

- Пререквизиты: [01 · SOLID](../01-solid/overview.ru.md), [03 · Порождающие паттерны](../03-creational-patterns/overview.ru.md)
- Дальше: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/overview.ru.md)
- Аналоги: [12 · Антипаттерны](../12-anti-patterns/overview.ru.md) (Service Locator)
- В C#: [Внедрение зависимостей, конфигурация, логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md), [Архитектура приложений](../../../csharp/modules/21-architecture/overview.ru.md)
- В Python: [трек Python](../../../python/overview.ru.md)
- [Проектирование и идиомы Go](../../../golang/modules/19-design-and-idioms/overview.ru.md)
- [Проектирование и идиомы Rust](../../../rust/modules/20-design-and-idioms/overview.ru.md)
- [Angular: внедрение зависимостей](../../../angular/modules/05-dependency-injection/overview.ru.md)
- [Angular: динамические компоненты и DI](../../../angular/modules/17-dynamic-components-and-advanced-di/overview.ru.md)
- [Angular: архитектура](../../../angular/modules/19-architecture/overview.ru.md)
