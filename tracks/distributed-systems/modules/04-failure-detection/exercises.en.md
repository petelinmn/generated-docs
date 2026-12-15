---
title: "Exercises: failure detection"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
status: draft
updated: 2026-12-15
---

# Exercises: failure detection

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. A real failure

Add a real failure at time t to the model and measure the detection delay for a fixed threshold and φ.

<details><summary>Hint</summary>

After the failure heartbeats stop.

</details>

<details><summary>Solution</summary>

The delay = the threshold at the last heartbeat; φ gives a smaller one in a calm network and a larger one in a noisy one.

</details>

## 2. Gossip pull

Implement pull gossip (an uninformed node asks a random one) and compare the number of rounds with push.

<details><summary>Hint</summary>

In pull every uninformed node makes a request.

</details>

<details><summary>Solution</summary>

Pull finishes the last nodes faster (the share of uninformed nodes falls quadratically), push starts faster; push-pull is better than both.

</details>

## 3. Choosing k

At 10% loss choose the minimum k for which the false suspicion rate is < 0.1%. Check with theory.

<details><summary>Hint</summary>

Theory: `0.19 · 0.344ᵏ`.

</details>

<details><summary>Solution</summary>

`0.19·0.344⁵ ≈ 0.0009`; k = 5 gives 0.09% (verified), k = 4 about 0.27%.

</details>

## 4. Two-step removal

Add a "suspect" state with a timeout and refutation (an incarnation). How did the share of false removals change?

<details><summary>Hint</summary>

A suspect may answer before removal.

</details>

<details><summary>Solution</summary>

False removals fall: the node manages to refute the suspicion; the price is a delay in removing a real failure by the suspicion timeout.

</details>
