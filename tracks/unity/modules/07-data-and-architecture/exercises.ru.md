---
title: "Упражнения: данные и архитектура"
lang: ru
track: unity
kind: module
doc: exercises
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
status: draft
updated: 2026-12-16
---

# Упражнения: данные и архитектура

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Оружие

Опишите данные оружия ассетом.

<details><summary>Подсказка</summary>

`CreateAssetMenu`.

</details>

<details><summary>Решение</summary>

```csharp
[CreateAssetMenu(menuName = "Game/Weapon")]
public class Weapon : ScriptableObject
{
    public int damage = 10;
    public float cooldown = 0.5f;
}
```

</details>

## 2. Чистый класс

Вынесите правило перезарядки.

<details><summary>Подсказка</summary>

Без `MonoBehaviour`.

</details>

<details><summary>Решение</summary>

```csharp
public sealed class Cooldown(float duration)
{
    private float _readyAt;
    public bool TryUse(float now)
    {
        if (now < _readyAt) return false;
        _readyAt = now + duration;
        return true;
    }
}
```

</details>

## 3. Сброс

Сбросьте статическое событие при запуске.

<details><summary>Подсказка</summary>

Атрибут.

</details>

<details><summary>Решение</summary>

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void Reset() => Scored = null;
```

</details>
