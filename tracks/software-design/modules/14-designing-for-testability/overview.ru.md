---
title: "Проектирование для тестируемости"
lang: ru
track: software-design
kind: module
doc: overview
slug: 14-designing-for-testability
part: 3
levels: [1, 2, 3, 4]
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-08
---

# Проектирование для тестируемости

🌐 **Русский** · [English](overview.en.md)

> Код тестируется легко, когда зависимости видны и заменяемы, а логика отделена от ввода-вывода: швы, тестовые двойники, чистые функции, порты.

## Коротко

**Тестируемость** — свойство кода, которое позволяет проверить его быстро, детерминированно и изолированно. Её определяет дизайн, а не фреймворк тестов. Три приёма дают почти всё. **Шов** (seam) — место, где поведение подменяют без правки кода: параметр, интерфейс, делегат. **Тестовый двойник** (test double) — подмена зависимости: заглушка, шпион, подделка. **Чистая функция** — результат зависит только от аргументов, без побочных эффектов. Скрытые зависимости (текущее время, случайность, сеть, база) делают тест нестабильным. Выставьте их наружу через [внедрение зависимостей](../07-dependency-injection/overview.ru.md) и отделите логику от ввода-вывода, как в [портах и адаптерах](../10-architectural-patterns/overview.ru.md).

## Ключевые идеи

- **Скрытая зависимость — враг теста:** время, случайность, сеть, файлы.
- **Шов** делает зависимость заменяемой без правки кода.
- **Двойники:** заглушка (stub) возвращает ответ, шпион (spy) записывает вызовы, подделка (fake) — упрощённая рабочая реализация.
- **Чистая функция** тестируется без подготовки и без двойников.
- **Функциональное ядро, императивная оболочка:** правила в чистых функциях, ввод-вывод по краям.
- **Тест проверяет поведение,** а не внутреннюю реализацию.
- **Трудно тестировать — значит, дизайн связан:** это сигнал для рефакторинга.

## Минимальный пример

Часы как параметр: тест управляет временем.

```python
from datetime import datetime

# Hidden dependency on the clock: the result depends on when the test runs
class Greeter:
    def hello(self): return "good morning" if datetime.now().hour < 12 else "good afternoon"

# A seam: the clock is passed in, so a test controls it
class TestableGreeter:
    def __init__(self, now): self.now = now
    def hello(self): return "good morning" if self.now().hour < 12 else "good afternoon"

print(TestableGreeter(lambda: datetime(2026, 1, 1, 9)).hello())
print(TestableGreeter(lambda: datetime(2026, 1, 1, 15)).hello())
```

```text
good morning
good afternoon
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| Код зависит от времени, случайности, сети | вынести за шов |
| Логика вперемешку с вводом-выводом | выделить чистое ядро |
| Нужно проверить взаимодействие с внешней службой | двойник (шпион) |
| Простая функция без зависимостей | тестировать напрямую, без двойников |
| Критичное поведение интеграции | интеграционный тест, а не двойник |

- ❌ Не создавайте интерфейс ради каждой мелочи: шов нужен там, где зависимость мешает тесту.
- ❌ Не проверяйте детали реализации: тест сломается при рефакторинге.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | швы, внедрение часов, тестовые двойники |
| [2. Продвинутая теория](advanced.ru.md) | чистые функции, функциональное ядро, пирамида тестов, что мокать |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 14-designing-for-testability level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 14-designing-for-testability level 6` |

## Связанные материалы

- Пререквизиты: [07 · Внедрение зависимостей](../07-dependency-injection/overview.ru.md), [10 · Архитектурные шаблоны](../10-architectural-patterns/overview.ru.md), [13 · Паттерны и идиомы языков](../13-patterns-and-language-idioms/overview.ru.md)
- В C#: [Модульное тестирование](../../../csharp/modules/16-testing-unit/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)
- [Проектирование и идиомы Go](../../../golang/modules/19-design-and-idioms/overview.ru.md)
- [Тестирование в Rust](../../../rust/modules/07-testing/overview.ru.md)
- [Проектирование и идиомы Rust](../../../rust/modules/20-design-and-idioms/overview.ru.md)
- [Angular: тестирование](../../../angular/modules/13-testing/overview.ru.md)
- [Angular: архитектура](../../../angular/modules/19-architecture/overview.ru.md)
