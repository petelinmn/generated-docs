---
title: "Data and architecture: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Data and architecture: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The life of an asset

A `ScriptableObject` gets `OnEnable` when loaded. The asset lives independently of scenes; changes from code are not preserved between runs in a build.

## Event assets

The "event channel" pattern: a `ScriptableObject` with an event referenced by a publisher and a subscriber from different prefabs. Convenient, but the links are less visible in code.

## Assemblies as boundaries

The game core in a separate assembly without references to the UI will not let them be coupled by accident.

## Reference

| What | API |
|---|---|
| a menu to create an asset | `[CreateAssetMenu]` |
| create in code | `ScriptableObject.CreateInstance<T>()` |
| a copy for the game session | `Instantiate(data)` |
| survive a scene change | `DontDestroyOnLoad` |
| an entry point | `[RuntimeInitializeOnLoadMethod]` |

## Gotchas

### Gotcha 1. Health is written into the asset

All enemies change and the value stays after Play.

### Gotcha 2. A subscription to a static event

It lives longer than a scene, and without a domain reload longer than a run.

### Gotcha 3. A singleton for everything

Initialization order and tests turn into a riddle.

## Code review checklist

- [ ] State is not written into shared assets
- [ ] Each subscription has an unsubscription
- [ ] Dependencies are visible
- [ ] Game rules are tested without a scene
- [ ] Statics are reset
- [ ] No search by name

## Code review example 1: A manager of everything

**Before:**

```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager I;
    void Awake() => I = this;

    void Update()
    {
        var player = GameObject.Find("Player").GetComponent<Player>();
        GameObject.Find("HealthText").GetComponent<TMP_Text>().text = player.health.ToString();
    }
}
```

**Comments:**

1. `Find` and `GetComponent` every frame.
2. The text is rewritten without changes.
3. The static reference is not reset and hides dependencies.
4. A link by object names breaks on renaming.

**After:**

```csharp
public class HealthView : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private TMP_Text label;

    void OnEnable() => health.Changed += Show;
    void OnDisable() => health.Changed -= Show;

    void Show(int points) => label.text = points.ToString();
}
```

Show the initial value separately in `Start`.

## Interview questions

**1. Why a `ScriptableObject`?**

<details><summary>Answer</summary>

Shared data apart from a scene.

</details>

**2. Trick: is an asset change preserved after Play in the editor?**

<details><summary>Answer</summary>

Yes.

</details>

**3. And between runs of a build?**

<details><summary>Answer</summary>

No.

</details>

**4. Why is an event better than a direct call?**

<details><summary>Answer</summary>

The publisher does not know the subscribers.

</details>

**5. What is a subscription leak?**

<details><summary>Answer</summary>

The publisher holds a reference to the subscriber.

</details>

**6. Downsides of a singleton?**

<details><summary>Answer</summary>

Hidden dependencies and order.

</details>

**7. How to test logic?**

<details><summary>Answer</summary>

Move it into plain classes.

</details>

**8. What does `DontDestroyOnLoad` do?**

<details><summary>Answer</summary>

The object survives a scene change.

</details>

**9. Where to subscribe?**

<details><summary>Answer</summary>

`OnEnable`.

</details>

**10. How to pass a dependency to a created object?**

<details><summary>Answer</summary>

By an initialization method.

</details>

## Cheat sheet

```text
data -> ScriptableObject; state -> instance
subscribe/unsubscribe in OnEnable/OnDisable
explicit dependencies over Find and singletons
rules in plain C# classes
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: ScriptableObject](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
