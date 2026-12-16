---
title: "Physics: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Physics: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The simulation step

Physics is computed on a fixed step: forces are applied in `FixedUpdate`, and the display between steps is smoothed by **interpolation** (off by default; switched on for the main character and what the camera follows).

## Detection modes

`Discrete` (the default) checks the position on a step. Continuous modes account for the path and cost more; `ContinuousSpeculative` is cheaper and works for kinematic bodies.

## Moving

Setting `transform.position` teleports and ignores obstacles. For bodies use forces, `linearVelocity` or `MovePosition` for kinematic ones.

## Determinism

Do not rely on an identical simulation result on different platforms: it matters for network games.

## Reference

| API | Purpose |
|---|---|
| `AddForce(v, ForceMode.Force)` | a force taking mass into account |
| `ForceMode.Impulse` | an instant impulse |
| `linearVelocity`, `angularVelocity` | velocities |
| `MovePosition`, `MoveRotation` | for kinematic bodies |
| `Physics.OverlapSphere` | who is inside a sphere |
| `Physics2D` | a separate 2D engine |

## Gotchas

### Gotcha 1. Moving the `transform` of a dynamic body

Physics and the position argue, bodies pass through walls.

### Gotcha 2. Expecting `OnTriggerEnter` between two static ones

There are no messages: a `Rigidbody` is needed.

### Gotcha 3. A 3D `OnTriggerEnter` with 2D physics

For 2D the methods have the `2D` suffix.

## Code review checklist

- [ ] Forces are in `FixedUpdate`
- [ ] Movable things have a `Rigidbody`
- [ ] Fast objects use a continuous mode or a raycast
- [ ] Layers are configured
- [ ] No `transform.position` for dynamics
- [ ] Complex mesh colliders are replaced with primitives

## Interview questions

**1. A collider against a Rigidbody?**

<details><summary>Answer</summary>

Shape against mobility.

</details>

**2. A trigger against a collision?**

<details><summary>Answer</summary>

An event against a physical response.

</details>

**3. Trick: two static colliders overlapped, is there a message?**

<details><summary>Answer</summary>

No.

</details>

**4. What is a kinematic body?**

<details><summary>Answer</summary>

Controlled by script, not moved by forces.

</details>

**5. What is tunneling?**

<details><summary>Answer</summary>

Skipping an obstacle between steps.

</details>

**6. How to avoid it?**

<details><summary>Answer</summary>

Continuous detection or rays.

</details>

**7. Why interpolation?**

<details><summary>Answer</summary>

A smooth picture between physics steps.

</details>

**8. Where to apply forces?**

<details><summary>Answer</summary>

In `FixedUpdate`.

</details>

**9. Why layers?**

<details><summary>Answer</summary>

To cut pairs off and filter queries.

</details>

**10. `Impulse` against `Force`?**

<details><summary>Answer</summary>

A one-off change against a force over time.

</details>

## Cheat sheet

```text
static = collider only; dynamic = +Rigidbody; kinematic = script-driven
collision messages need a dynamic body
fast objects: Continuous* or raycast
forces in FixedUpdate; linearVelocity
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Interaction between collider types](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collider-interactions/collider-types-interaction)
- [Unity: Rigidbody.collisionDetectionMode](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/collisiondetectionmode)
- [Unity: Rigidbody.interpolation](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/interpolation)
