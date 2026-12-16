---
title: "Физика: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Физика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md) · **Время:** ~3 ч

Модуль о телах, коллайдерах, сообщениях и быстрых объектах. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Тело и форма

| Что | Роль |
|---|---|
| коллайдер без `Rigidbody` | статичный: пол, стены |
| `Rigidbody` | динамичное тело: силы и гравитация |
| кинематический `Rigidbody` | двигает скрипт, физика его не толкает |
| `Is Trigger` | только события, без отталкивания |

```csharp
public class Ball : MonoBehaviour
{
    private Rigidbody _body;
    void Awake() => _body = GetComponent<Rigidbody>();

    void FixedUpdate() => _body.AddForce(Vector3.forward * 5f);

    void OnCollisionEnter(Collision collision) => Debug.Log(collision.gameObject.name);
    void OnTriggerEnter(Collider other) => Debug.Log($"entered {other.name}");
}
```

Скорость задаётся свойством `linearVelocity`.

## Что запомнить

- Форма и подвижность — разные компоненты
- Триггер не толкает
- Сообщениям нужно динамичное тело
- Быстрое может пролететь сквозь
- Силы на шаге физики

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Interaction between collider types](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collider-interactions/collider-types-interaction)
- [Unity: Rigidbody.collisionDetectionMode](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/collisiondetectionmode)
- [Unity: Rigidbody.interpolation](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/interpolation)
