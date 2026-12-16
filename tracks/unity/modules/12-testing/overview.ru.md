---
title: "Тестирование"
lang: ru
track: unity
kind: module
doc: overview
slug: 12-testing
part: 2
levels: [1, 2, 3, 4]
tags: [unity, testing, test-framework, editmode, playmode, nunit]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Тестирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Unity Test Framework** на основе NUnit запускает **EditMode**-тесты (логика без игрового цикла) и **PlayMode**-тесты (в запущенной игре).

## Ключевые идеи

- Логика — в EditMode
- Время и случай передают
- Изолируйте тесты
- Без `-quit`
- Тесты в CI

## Минимальный пример

```csharp
// A model of testable game code: rules take time and randomness as inputs.
var weapon = new Weapon(cooldown: 0.5, roll: () => 0.05);   // the "random" value is fixed
Check("first shot fires", weapon.TryFire(now: 1.0) == Shot.Critical);
Check("too early is refused", weapon.TryFire(now: 1.2) == Shot.None);
Check("after the cooldown fires", weapon.TryFire(now: 1.5) != Shot.None);

var normal = new Weapon(cooldown: 0.5, roll: () => 0.90);
Check("high roll is a normal hit", normal.TryFire(now: 0) == Shot.Normal);

static void Check(string name, bool ok) => Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name}");

enum Shot { None, Normal, Critical }

class Weapon(double cooldown, Func<double> roll)
{
    private double _readyAt;
    public Shot TryFire(double now)
    {
        if (now < _readyAt) return Shot.None;
        _readyAt = now + cooldown;
        return roll() < 0.1 ? Shot.Critical : Shot.Normal;
    }
}
```

```text
PASS  first shot fires
PASS  too early is refused
PASS  after the cooldown fires
PASS  high roll is a normal hit
```

## Когда это нужно

- **Нужно:** правила игры, инструменты, регрессии.
- **Не заменяет:** игровое тестирование ощущений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | режимы и первый тест |
| [2. Продвинутая](advanced.ru.md) | тестируемый код, PlayMode, CI |
| [3. Экспертная](expert.ru.md) | фильтры, нестабильность |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Сборка и CI](../17-build-and-ci/overview.ru.md)
- [Тестирование](../../../testing/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
