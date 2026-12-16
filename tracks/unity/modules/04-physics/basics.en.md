---
title: "Physics: basics"
lang: en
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

# Physics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md) · **Time:** ~3 h

The module is about bodies, colliders, messages and fast objects. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Body and shape

| What | Role |
|---|---|
| a collider without a `Rigidbody` | static: floor, walls |
| `Rigidbody` | a dynamic body: forces and gravity |
| a kinematic `Rigidbody` | moved by script, physics does not push it |
| `Is Trigger` | events only, no pushing |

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

Velocity is set with the `linearVelocity` property.

## What to remember

- Shape and mobility are different components
- A trigger does not push
- Messages need a dynamic body
- A fast thing may fly through
- Forces on the physics step

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Interaction between collider types](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collider-interactions/collider-types-interaction)
- [Unity: Rigidbody.collisionDetectionMode](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/collisiondetectionmode)
- [Unity: Rigidbody.interpolation](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/interpolation)
