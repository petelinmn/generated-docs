---
title: "Multiplayer: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 16-multiplayer
part: 3
tags: [unity, multiplayer, netcode, server-authority, prediction]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Multiplayer: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Ticks and snapshots

The simulation goes in ticks; the server sends state snapshots or changes (deltas). A traffic budget makes important things be sent more often.

## Latency compensation

For hits the server "rewinds" target positions to the moment of the client's shot.

## Transport

Usually UDP with its own reliability for some messages: for positions freshness matters more than delivering the old (see [networks](../../../networks/overview.en.md)).

## Checking

Always test with artificial latency and loss.

## Reference

| Means | For what |
|---|---|
| `NetworkVariable<T>` | state |
| RPC | events and requests |
| `NetworkObject` | a networked object |
| `NetworkTransform` | position with interpolation |
| a network simulator | latency and loss |

## Gotchas

### Gotcha 1. A client sends its own position or damage

Cheaters write anything.

### Gotcha 2. State through RPC

A late player will not receive it.

### Gotcha 3. Testing only on localhost

Latency and loss show up at the players.

## Code review checklist

- [ ] The server checks everything from a client
- [ ] State is variables, events are RPC
- [ ] There are prediction and interpolation
- [ ] Checked with latency and loss
- [ ] Traffic is measured
- [ ] Disconnection is handled

## Interview questions

**1. What is server authority?**

<details><summary>Answer</summary>

The server makes decisions.

</details>

**2. Host against dedicated?**

<details><summary>Answer</summary>

A player-server against a separate process.

</details>

**3. `NetworkVariable` against RPC?**

<details><summary>Answer</summary>

State against event.

</details>

**4. Trick: will a late joiner get old RPCs?**

<details><summary>Answer</summary>

As a rule, no.

</details>

**5. What is prediction?**

<details><summary>Answer</summary>

The client applies input at once.

</details>

**6. What is reconciliation?**

<details><summary>Answer</summary>

Rolling back to the server state and replaying input.

</details>

**7. Why interpolation?**

<details><summary>Answer</summary>

Smoothness of other objects.

</details>

**8. What is latency compensation?**

<details><summary>Answer</summary>

Checking a hit in the past.

</details>

**9. Why UDP?**

<details><summary>Answer</summary>

Freshness matters more than retransmission.

</details>

**10. How to fight cheats?**

<details><summary>Answer</summary>

Do not trust the client.

</details>

## Cheat sheet

```text
server authority; validate everything
state: NetworkVariable; events: RPC
predict -> reconcile -> replay; interpolate others
test with latency and loss
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Netcode for GameObjects](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@latest)
- [Netcode for Entities](https://docs.unity3d.com/Packages/com.unity.netcode@latest)
- [Unity 6.7 upgrade guide](https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67)
