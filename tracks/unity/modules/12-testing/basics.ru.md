---
title: "Тестирование: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Данные и архитектура](../07-data-and-architecture/overview.ru.md), [Тестирование](../../../testing/overview.ru.md) · **Время:** ~3 ч

Модуль о видах тестов и о коде, который удобно проверять. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Два режима

| | EditMode | PlayMode |
|---|---|---|
| где | в редакторе | в игровом цикле |
| для чего | правила, расчёты, инструменты | физика, корутины, взаимодействие |
| скорость | быстрые | медленнее |

```csharp
using NUnit.Framework;

public class CooldownTests
{
    [Test]
    public void SecondUseTooEarlyIsRefused()
    {
        var cooldown = new Cooldown(0.5f);
        Assert.IsTrue(cooldown.TryUse(1.0f));
        Assert.IsFalse(cooldown.TryUse(1.2f));
    }
}
```

Тестовый код живёт в отдельной сборке (`.asmdef`) со ссылкой на тестовый фреймворк.

## Что запомнить

- Логика — в EditMode
- Время и случай передают
- Изолируйте тесты
- Без `-quit`
- Тесты в CI

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Test Framework command line reference](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
- [Unity: Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@latest)
- [NUnit](https://docs.nunit.org/)
