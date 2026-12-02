---
title: "Конвейер валидации на Chain of Responsibility"
lang: ru
track: software-design
kind: recipe
doc: overview
slug: validation-pipeline
part: 2
levels: [1, 2, 3, 4]
tags: [validation,chain-of-responsibility,pipeline,rules,fail-fast,severity]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Конвейер валидации на Chain of Responsibility

🌐 **Русский** · [English](overview.en.md)

> Рецепт: проверка входных данных как цепочка независимых правил — от списка функций до конвейера с серьёзностью, зависимостями и остановкой при сбое.

## Коротко

Проверка данных быстро превращается в длинный метод с вложенными `if`. Лучше выделить **правила**: каждое проверяет одно и возвращает список замечаний. Правила собираются в **конвейер** (цепочку), который либо собирает все ошибки, либо останавливается на первой. Это [Chain of Responsibility](../../modules/06-behavioral-patterns-2/overview.ru.md): звено проверяет своё и решает, передавать ли дальше. Рабочее решение различает **ошибки и предупреждения**, выносит внешние проверки (уникальность в базе) за интерфейс и позволяет останавливать цепочку, если дальнейшие правила не имеют смысла.

## Ключевые идеи

- **Правило — маленькая независимая проверка** одного свойства.
- **Результат — список замечаний,** а не исключение: пользователю нужны все ошибки сразу.
- **Сбор всех ошибок или остановка на первой:** выбор зависит от стоимости правил и смысла.
- **Звено может остановить цепочку,** если последующие правила предполагают его успех.
- **Серьёзность:** предупреждения не блокируют, ошибки блокируют.
- **Внешние зависимости правил** (база, сервис) выставляются интерфейсом, чтобы правило тестировалось.
- **Для типового случая** есть библиотеки ([FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)): знание устройства помогает ими пользоваться.

## Минимальный пример

```python
from dataclasses import dataclass

@dataclass
class SignUp:
    email: str
    password: str
    age: int

# A rule is a function: it returns an error message or None
rules = [
    lambda s: None if "@" in s.email else "email must contain '@'",
    lambda s: None if len(s.password) >= 8 else "password must be at least 8 characters",
    lambda s: None if s.age >= 18 else "age must be 18 or more",
]

def validate(s):                                                  # collect all errors
    return [e for e in (r(s) for r in rules) if e]

def first_error(s):                                               # fail fast
    return next((e for e in (r(s) for r in rules) if e), None)

bad = SignUp("ann.example.com", "123", 16)
print(f"all errors:  {' | '.join(validate(bad))}")
print(f"first error: {first_error(bad)}")
print(f"valid input: {len(validate(SignUp('a@x.io', 'longenough', 30)))} errors")
```

```text
all errors:  email must contain '@' | password must be at least 8 characters | age must be 18 or more
first error: email must contain '@'
valid input: 0 errors
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [минимальном решении](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что взять |
|---|---|
| Много независимых правил по одному объекту | конвейер правил |
| Правила зависят друг от друга | цепочка с остановкой |
| Две-три простые проверки | обычные `if` |
| Типовые правила веб-форм | библиотека валидации |
| Бизнес-инвариант сущности | внутри сущности, а не во внешнем конвейере |

- ❌ Не заменяйте инварианты домена внешней валидацией: сущность должна защищать себя сама ([DDD](../../modules/11-domain-driven-design/overview.ru.md)).
- ❌ Не бросайте исключение на первой ошибке, если пользователю нужен полный список.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | правила-функции, сбор всех ошибок, остановка на первой |
| [2. Для продакшена](advanced.ru.md) | серьёзность, правила с зависимостями, обобщённый конвейер |
| [3. Масштаб и крайние случаи](expert.ru.md) | порядок и остановка, асинхронные правила, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design validation-pipeline level 5` |
| 6. Тесты | пока не созданы — `/learn software-design validation-pipeline level 6` |

## Связанные материалы

- Паттерн: [06 · Chain of Responsibility](../../modules/06-behavioral-patterns-2/overview.ru.md)
- Рядом: [11 · DDD](../../modules/11-domain-driven-design/overview.ru.md), [12 · Антипаттерны](../../modules/12-anti-patterns/overview.ru.md)
- Другие рецепты: [Undo/redo](../undo-redo/overview.ru.md), [Архитектура плагинов](../plugin-architecture/overview.ru.md)
- В C#: [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)
