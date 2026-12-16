---
title: "Scripting and the life cycle: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Scripting and the life cycle: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The order between objects

The order of calling the same method on different objects is not guaranteed. So an object sets itself up in `Awake` and addresses others in `Start`; if needed, Script Execution Order is set.

## Static fields and Fast Enter Play Mode

Without a domain reload, static fields and subscriptions to static events survive between Play runs. Reset them explicitly or with the `[AutoStaticsCleanup]` attribute; `[NoAutoStaticsCleanup]` marks the ones kept on purpose.

```csharp
public static event Action Scored;

[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void ResetStatics() => Scored = null;
```

## What can be serialized

Primitives, strings, enums, `Vector3` and the like, references to Unity objects, `[Serializable]` classes, arrays and `List<T>`. Properties are not serialized (except an auto-property's field with `[field: SerializeField]`).

## Reference

| API | Meaning |
|---|---|
| `Time.deltaTime` | the frame duration |
| `Time.fixedDeltaTime` | the physics step |
| `Time.timeScale` | time scale, 0 is a pause |
| `Time.unscaledDeltaTime` | ignoring the scale |
| `Time.maximumDeltaTime` | the upper bound of a frame |

## Gotchas

### Gotcha 1. A constructor instead of `Awake`

The engine manages the objects: constructors are not used for initialization.

### Gotcha 2. A default value changed in code

The old serialized one stays in the scene.

### Gotcha 3. Empty `Update` methods

Thousands of empty calls still cost time.

## Code review checklist

- [ ] Movement is multiplied by `deltaTime`
- [ ] Physics is in `FixedUpdate`
- [ ] Input is read in `Update`
- [ ] Subscribe in `OnEnable`, unsubscribe in `OnDisable`
- [ ] Static fields are reset
- [ ] No empty `Update`

## Interview questions

**1. `Awake` against `Start`?**

<details><summary>Answer</summary>

At creation against before the first frame of the component.

</details>

**2. `Update` against `FixedUpdate`?**

<details><summary>Answer</summary>

Once per frame against a fixed step.

</details>

**3. Trick: can `FixedUpdate` skip a frame?**

<details><summary>Answer</summary>

Yes, and run several times.

</details>

**4. Why `deltaTime`?**

<details><summary>Answer</summary>

Independence from the frame rate.

</details>

**5. What is serialized?**

<details><summary>Answer</summary>

Public and `[SerializeField]` fields of supported types.

</details>

**6. Where to subscribe to events?**

<details><summary>Answer</summary>

`OnEnable` and `OnDisable`.

</details>

**7. Is the order of `Start` between objects guaranteed?**

<details><summary>Answer</summary>

No.

</details>

**8. What breaks with Fast Enter Play Mode?**

<details><summary>Answer</summary>

Relying on statics being reset.

</details>

**9. What does `timeScale = 0` do?**

<details><summary>Answer</summary>

Stops game time and `FixedUpdate`.

</details>

**10. Why `LateUpdate`?**

<details><summary>Answer</summary>

Actions after all movement.

</details>

## Cheat sheet

```text
Awake -> OnEnable -> Start -> (FixedUpdate* -> Update -> LateUpdate)* -> OnDisable -> OnDestroy
speed * Time.deltaTime
physics in FixedUpdate, input in Update
reset statics yourself
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
- [Unity: Fixed updates](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-time-and-frame-rate/fixed-updates)
- [Unity: Time.maximumDeltaTime](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time/maximumdeltatime)
