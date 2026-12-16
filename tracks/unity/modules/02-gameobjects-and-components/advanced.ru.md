---
title: "GameObject и компоненты: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# GameObject и компоненты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Создание и удаление

```csharp
var bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
Destroy(bullet, 3f);          // destroyed later, not immediately
```

`Destroy` откладывает удаление: объект доступен до конца текущего кадра.

## Префабы

Изменение префаба распространяется на его экземпляры, а **переопределения** экземпляра остаются. **Вариант префаба** наследует базовый и меняет часть свойств.

## «Ложный null»

Удалённый объект Unity равен `null` по оператору `==`, но управляемый объект C# ещё существует. Модель:

```csharp
// A model of Unity's "fake null": the C# object is alive, the native object is destroyed.
var enemy = new EngineObject("enemy");
enemy.Destroy();

Console.WriteLine($"enemy == null        : {enemy == null}");
Console.WriteLine($"enemy is null        : {enemy is null}");
Console.WriteLine($"enemy?.Name          : {enemy?.Name ?? "(null)"}");

class EngineObject(string name)
{
    private bool _destroyed;
    public string Name = name;
    public void Destroy() => _destroyed = true;

    public static bool operator ==(EngineObject? a, EngineObject? b) =>
        ReferenceEquals(b, null) ? ReferenceEquals(a, null) || a._destroyed : ReferenceEquals(a, b);
    public static bool operator !=(EngineObject? a, EngineObject? b) => !(a == b);
    public override bool Equals(object? obj) => ReferenceEquals(this, obj);
    public override int GetHashCode() => base.GetHashCode();
}
```

```text
enemy == null        : True
enemy is null        : False
enemy?.Name          : enemy
```

Поэтому `?.` и `??` для объектов движка не работают как ожидается: проверяйте `if (enemy != null)`.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
- [Unity: Prefabs](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Transform](https://docs.unity.com/en-us/engine/current/manual)
