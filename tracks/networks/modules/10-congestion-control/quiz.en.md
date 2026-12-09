---
title: "Quiz: congestion control"
lang: en
track: networks
kind: module
doc: quiz
slug: 10-congestion-control
part: 4
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: congestion control

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

A helper function for question 5 (the Reno model from the [basics](basics.en.md)):

```python
def reno(capacity, rounds, initial=10):
    cwnd, ssthresh, history = initial, 10_000, []
    for _ in range(rounds):
        history.append(cwnd)
        if cwnd > capacity:
            ssthresh = max(cwnd // 2, 2)
            cwnd = ssthresh
        elif cwnd < ssthresh:
            cwnd = min(cwnd * 2, ssthresh)
        else:
            cwnd += 1
    return history
```

## 1. 🟢 What is the BDP of a 100 Mbit/s link with a 50 ms RTT?

- A) 5,000 bytes
- B) 625,000 bytes
- C) 5,000,000 bytes
- D) 50 MB

<details><summary>Answer</summary>

**B.** 100·10⁶ / 8 · 0.05 = 625,000 bytes: this much must be in flight for the link to be full.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What limits the number of bytes in flight?

- A) only `rwnd`
- B) only `cwnd`
- C) the minimum of `cwnd` and `rwnd`
- D) only the link bandwidth

<details><summary>Answer</summary>

**C.** `cwnd` is the sender's estimate, `rwnd` the receiver's announcement; the smaller of the two applies.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How does the window grow in slow start?

- A) by one segment per RTT
- B) it doubles every RTT
- C) it does not grow
- D) it grows randomly

<details><summary>Answer</summary>

**B.** Each acknowledgment increases the window by a segment, which gives doubling per round trip, until a loss or the threshold `ssthresh`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How does Reno react to a loss detected by three duplicate acknowledgments?

- A) resets the window to the minimum
- B) halves the window and continues linear growth
- C) doubles the window
- D) does nothing

<details><summary>Answer</summary>

**B.** Fast retransmit and halving; a reset to the minimum is the reaction to a timeout.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What will the code print?

```python
print(reno(capacity=20, rounds=7, initial=1))
```

<details><summary>Answer</summary>

```text
[1, 2, 4, 8, 16, 32, 16]
```

The window doubles to 32, at 32 it exceeds the capacity of 20, and after the loss it becomes 16.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What is bufferbloat?

- A) a receiver buffer that is too small
- B) excess buffers in the network that make delay grow without losses
- C) overflow of the routing table
- D) packet loss due to line errors

<details><summary>Answer</summary>

**B.** The buffer fills and each packet waits long; losses (the signal for loss-based algorithms) appear only when the buffer is full.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does CUBIC differ from Reno?

- A) after a loss it grows as a cubic function of time, cutting the window to 0.7
- B) it uses only delay
- C) it does not use a window
- D) it works only in UDP

<details><summary>Answer</summary>

**A.** Growth is tied to the time since the last loss, not to the number of RTTs; this speeds up recovery on fast long paths.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does ECN do?

- A) encrypts packets
- B) lets a router mark a packet when the queue grows, without dropping it
- C) increases the window
- D) turns off slow start

<details><summary>Answer</summary>

**B.** The sender learns about congestion from the mark and reduces its window with no data lost.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Which statements about the Mathis model are true?

- [ ] A) the rate grows as the loss fraction decreases
- [ ] B) the rate falls as RTT grows
- [ ] C) the rate depends on the link bandwidth
- [ ] D) the rate is proportional to 1/√p

<details><summary>Answer</summary>

**A, B, D.** The formula `1.22·MSS/(RTT·√p)` has no link bandwidth in it, so C is false.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Find the error in the reasoning

"We have a 1 Gbit/s link, so a single TCP flow will always get about 1 Gbit/s."

<details><summary>Answer</summary>

A flow's rate is limited by the window and RTT (`window / RTT`) and by losses (the Mathis model). A 64 KB window at an 80 ms RTT gives about 6.6 Mbit/s on any link; you need window scaling and buffers of at least the BDP.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Why does a 100 KB file over a fast link take several RTTs, and what can be done about it?

<details><summary>Answer</summary>

The transfer never leaves slow start: the window doubles once per RTT. You can cut the time by reducing the number of RTTs: a larger initial window (10 segments), keep-alive and connection reuse, HTTP/2 and HTTP/3, nearby servers (CDN).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Open question

Users' video calls break up when someone else on the network downloads a large file. The link is 20 Mbit/s, there are almost no losses, and ping under load is 900 ms. What is happening and what do you suggest?

<details><summary>Key points of the answer</summary>

- This is bufferbloat: the download fills a large buffer at the bottleneck, and delay grows with no losses.
- Enable a smart queue (FQ-CoDel or CAKE) on the router at the bottleneck and shape the rate slightly below the link speed.
- Enable ECN where supported.
- For the sender itself BBR can be considered, but the problem is solved precisely by the queue.
- Measure ping under load before and after.

</details>
