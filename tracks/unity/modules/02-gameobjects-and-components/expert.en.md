---
title: "GameObjects and components: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# GameObjects and components: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Two sides of an object

The data of engine objects lives in native memory (C++), and C# has a wrapper. Hence the overloaded `==` and the cost of calls across the boundary.

## Finding objects

`Object.FindObjectsByType<T>(...)` walks the loaded objects: expensive in `Update`. Keep references: an inspector field, registration in a manager, an event.

## Identifiers

In Unity 6 the APIs on `int` object identifiers are declared obsolete in favor of `EntityId`: `GetEntityId()` instead of `GetInstanceID()`.

## activeSelf and activeInHierarchy

A disabled parent makes all descendants inactive, though their `activeSelf` stays `true`.

## Reference

| Action | API |
|---|---|
| get a component | `GetComponent<T>()`, `TryGetComponent` |
| in children | `GetComponentInChildren<T>()` |
| add | `gameObject.AddComponent<T>()` |
| switch on and off | `SetActive(bool)`, `enabled` |
| parent | `transform.SetParent(parent, worldPositionStays)` |
| by tag | `CompareTag("Player")` |

## Gotchas

### Gotcha 1. `GetComponent` every frame

Extra work: cache it in `Awake`.

### Gotcha 2. `?.` on a Unity object

It bypasses the overloaded `==` and touches a destroyed object.

### Gotcha 3. A non-uniform parent scale

Rotated children are distorted.

## Code review checklist

- [ ] Components are cached
- [ ] No `Find` in `Update`
- [ ] The `null` check is by `==`
- [ ] Dependencies are set by `RequireComponent` or fields
- [ ] Prefabs instead of copies
- [ ] Parent scales are uniform

## Interview questions

**1. What is a GameObject?**

<details><summary>Answer</summary>

A container of components.

</details>

**2. Why composition and not inheritance?**

<details><summary>Answer</summary>

Behavior is combined without deep hierarchies.

</details>

**3. What does `Transform` hold?**

<details><summary>Answer</summary>

Position, rotation, scale and the link to the parent.

</details>

**4. Trick: `destroyed == null`?**

<details><summary>Answer</summary>

`true`, though the C# object exists.

</details>

**5. And `destroyed?.name`?**

<details><summary>Answer</summary>

The access still happens.

</details>

**6. When is an object destroyed after `Destroy`?**

<details><summary>Answer</summary>

Later, not at the call.

</details>

**7. What is a prefab variant?**

<details><summary>Answer</summary>

A prefab based on another with differences.

</details>

**8. `activeSelf` against `activeInHierarchy`?**

<details><summary>Answer</summary>

Its own flag against taking parents into account.

</details>

**9. Why is searching in `Update` bad?**

<details><summary>Answer</summary>

Walking objects every frame.

</details>

**10. `SetActive(false)` against `enabled = false`?**

<details><summary>Answer</summary>

The whole object against one component.

</details>

## Cheat sheet

```text
GameObject = container; components = behavior
world = parents applied to local
cache GetComponent; no Find in Update
destroyed == null is true; avoid ?. and ?? on engine objects
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
- [Unity: Prefabs](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Transform](https://docs.unity.com/en-us/engine/current/manual)
