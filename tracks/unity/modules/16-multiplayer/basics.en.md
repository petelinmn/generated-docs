---
title: "Multiplayer: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 16-multiplayer
part: 3
tags: [unity, multiplayer, netcode, server-authority, prediction]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Multiplayer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md), [Computer networks](../../../networks/overview.en.md) · **Time:** ~4 h

The module is about server authority, synchronization and latency. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Roles

| Topology | Who is in charge |
|---|---|
| a dedicated server | a separate process |
| host | one of the players is server and client |
| distributed authority | the owners of objects |

## Netcode for GameObjects

```csharp
using Unity.Netcode;

public class PlayerHealth : NetworkBehaviour
{
    public NetworkVariable<int> Health = new(100);

    [Rpc(SendTo.Server)]
    public void RequestDamageRpc(int amount)
    {
        Health.Value = Mathf.Max(Health.Value - Mathf.Clamp(amount, 0, 50), 0);
    }
}
```

A `NetworkVariable` synchronizes state, an **RPC** passes events. The server checks values from a client.

In Unity 6.7 the package versions change: Netcode for GameObjects 3.0 requires 6.7 and depends on Netcode for Entities 7.0.

## What to remember

- The server is authoritative
- State and events differ
- Predict and reconcile
- The client is not trusted
- Test with a bad network

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Netcode for GameObjects](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@latest)
- [Netcode for Entities](https://docs.unity3d.com/Packages/com.unity.netcode@latest)
- [Unity 6.7 upgrade guide](https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67)
