---
title: "Input: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Input: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Devices and layouts

The system describes devices with **layouts** of controls; an action is matched by a path like `<Gamepad>/buttonSouth`.

## Local multiplayer

`PlayerInput` and `PlayerInputManager` tie devices to players.

## The old input

`Input.GetKey` of the old Input Manager is avoided in new projects where possible.

## Testing

Input is convenient to test by separating an interface: game logic receives an intent ("go", "jump") instead of reading devices.

## Reference

| Method | Meaning |
|---|---|
| `ReadValue<T>()` | the current value |
| `IsPressed()` | held down |
| `WasPressedThisFrame()` | pressed this frame |
| `WasReleasedThisFrame()` | released this frame |
| `Enable()`, `Disable()` | switch a map or an action |

## Gotchas

### Gotcha 1. A one-off press in `FixedUpdate`

Misses and double firings.

### Gotcha 2. A subscription without unsubscribing

The handler is called on a destroyed object.

### Gotcha 3. A disabled map

The action is silent: check `Enable`.

## Code review checklist

- [ ] Actions are read, not keys
- [ ] Presses are read in `Update`
- [ ] Subscriptions are removed
- [ ] There are gamepad bindings
- [ ] Rebinding is saved
- [ ] Maps switch when a menu opens

## Interview questions

**1. What is an action?**

<details><summary>Answer</summary>

An intent separated from a device.

</details>

**2. What is an action map?**

<details><summary>Answer</summary>

A group enabled together.

</details>

**3. Trick: why does a jump sometimes not fire?**

<details><summary>Answer</summary>

The press is read in `FixedUpdate`.

</details>

**4. How to support a gamepad?**

<details><summary>Answer</summary>

Add bindings to actions.

</details>

**5. `IsPressed` against `WasPressedThisFrame`?**

<details><summary>Answer</summary>

Holding against the moment.

</details>

**6. What is a composite binding?**

<details><summary>Answer</summary>

A value from several keys.

</details>

**7. Action phases?**

<details><summary>Answer</summary>

`started`, `performed`, `canceled`.

</details>

**8. What is an interaction?**

<details><summary>Answer</summary>

A rule such as holding.

</details>

**9. How to test input?**

<details><summary>Answer</summary>

Separate intent from device.

</details>

**10. How to rebind keys?**

<details><summary>Answer</summary>

Binding overrides saved to disk.

</details>

## Cheat sheet

```text
actions, not keys
read in Update; buffer for FixedUpdate
WasPressedThisFrame vs IsPressed
subscribe OnEnable, unsubscribe OnDisable
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
