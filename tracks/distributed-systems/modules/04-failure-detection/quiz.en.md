---
title: "Quiz: failure detection"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
status: draft
updated: 2026-12-15
---

# Quiz: failure detection

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a failure detector give?

- A) knowledge of a failure
- B) a suspicion of a failure
- C) a guarantee of no failures
- D) fixing failures

<details><summary>Answer</summary>

**B.** A conclusion from silence. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is detector completeness?

- A) no false alarms
- B) fast
- C) encryption
- D) a real failure is eventually noticed

<details><summary>Answer</summary>

**D.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does a short timeout give?

- A) fast detection and more false alarms
- B) fewer alarms
- C) perfect accuracy
- D) no heartbeats

<details><summary>Answer</summary>

**A.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does φ = 8 mean?

- A) 8 seconds
- B) 8 nodes
- C) an error probability ≈ 10⁻⁸ in the model
- D) 8 messages

<details><summary>Answer</summary>

**C.** `−log₁₀ P`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many false alarms did φ = 8 give in the noisy network (of 20,000)?

- A) 103
- B) 0
- C) 193
- D) 5

<details><summary>Answer</summary>

**D.** Against 103 for fixed 250. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does the number of gossip rounds grow with the number of nodes?

- A) logarithmically
- B) linearly
- C) quadratically
- D) does not grow

<details><summary>Answer</summary>

**A.** 6 → 28.6 rounds. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does SWIM do if a direct ping got no answer?

- A) removes the node
- B) waits forever
- C) asks k helpers to probe the target
- D) restarts the node

<details><summary>Answer</summary>

**C.** An indirect probe. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the false suspicion rate at 10% loss and k = 0?

- A) ≈ 1%
- B) ≈ 19%
- C) ≈ 50%
- D) 0%

<details><summary>Answer</summary>

**B.** ping + ack: (0.9)² = 0.81. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is wrong with a central monitor?

- A) too fast
- B) has no timeouts
- C) encrypts
- D) a single point of failure and a bottleneck

<details><summary>Answer</summary>

**D.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does the class ◇S mean?

- A) weak completeness
- B) strong accuracy
- C) strong completeness and eventual weak accuracy
- D) no failures

<details><summary>Answer</summary>

**C.** Sufficient for consensus. ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What protects against a "zombie" leader after a pause?

- A) a fencing token
- B) a larger timeout
- C) more nodes
- D) gossip

<details><summary>Answer</summary>

**A.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why did φ give false alarms in the calm network?

- A) the network was noisy
- B) the normal model underestimated rare large delays
- C) a failure
- D) there were no heartbeats

<details><summary>Answer</summary>

**B.** 193 of 20,000. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
