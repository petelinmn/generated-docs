---
title: "Quiz: Pub/Sub and streams"
lang: en
track: redis
kind: module
doc: quiz
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, consumer-groups]
status: draft
updated: 2026-12-09
---

# Quiz: Pub/Sub and streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The label shows the question's level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `PUBLISH nobody "x"` return if nobody is subscribed to the channel `nobody`?

- A) A `NOSUBSCRIBERS` error
- B) `(integer) 0`, the message is lost
- C) `(integer) 0`, the message is kept until the first subscriber
- D) `OK`

<details><summary>Answer</summary>

**B.** Pub/Sub stores nothing: without subscribers the message vanishes, and a reply of 0 is not an error. Option C describes queue behaviour, not Pub/Sub.
→ [Basic theory](basics.en.md#pubsub-broadcast-without-memory)

</details>

## 2. 🟢 A client ran `SUBSCRIBE news` and then `GET k` on the same connection (RESP2). What happens?

- A) The value of `k` is returned
- B) An error: in subscribed mode only subscription commands, `PING`, `QUIT`, `RESET` are allowed
- C) The subscription is cancelled
- D) The command is queued

<details><summary>Answer</summary>

**B.** The connection is busy receiving push messages. That is why publishing and subscribing use different connections.
→ [Basic theory](basics.en.md#pubsub-broadcast-without-memory)

</details>

## 3. 🟢 What does the stream entry ID `1796793634734-0` mean?

- A) A hash of the entry content
- B) Unix-time milliseconds and a sequence number within that millisecond
- C) The entry's number in the stream
- D) A random number

<details><summary>Answer</summary>

**B.** The ID strictly increases; an entry with a lower or equal ID is not added. It is not the entry's ordinal number (C): within the same millisecond only the second part grows.
→ [Basic theory](basics.en.md#streams-an-event-log)

</details>

## 4. 🟢 Two consumers of one group run `XREADGROUP ... >`. How are new entries distributed?

- A) Each gets all entries
- B) Each entry goes to exactly one of them
- C) The first gets everything, the second waits
- D) Entries repeat for both on the next read

<details><summary>Answer</summary>

**B.** The group stores the position of the last delivered entry, and `>` delivers only what has not been delivered. Option A is true for different groups.
→ [Basic theory](basics.en.md#consumer-groups)

</details>

## 5. 🟢 What stays in the group's PEL after `XREADGROUP` until the consumer calls `XACK`?

- A) Nothing
- B) The entries delivered to it: ID, consumer, delivery time, delivery count
- C) Only IDs, without a counter
- D) The whole stream

<details><summary>Answer</summary>

**B.** The PEL is how you find and reprocess the entries of a crashed consumer.
→ [Basic theory](basics.en.md#acknowledgement-and-stuck-messages)

</details>

## 6. 🟡 Consumer A crashed without acknowledging entries. How does another consumer take them an hour later?

- A) They return to the queue by themselves
- B) `XAUTOCLAIM` with an idle threshold
- C) `XREADGROUP ... >`
- D) `XGROUP SETID ... 0`

<details><summary>Answer</summary>

**B.** `>` delivers only new entries, and `SETID` would rewind the group and deliver everything again (including what is already processed). The entries do not return by themselves: they remain assigned to A.
→ [Advanced theory](advanced.en.md#recovery-after-a-failure)

</details>

## 7. 🟡 How does `XADD key MAXLEN ~ 1000 ...` differ from `MAXLEN = 1000`?

- A) No difference
- B) `~` trims approximately (by whole internal nodes) and is cheaper, `=` trims exactly
- C) `~` trims by time
- D) `~` does not trim, only warns

<details><summary>Answer</summary>

**B.** With `~` the stream may end up slightly longer than the threshold. Trimming by time is `MINID`.
→ [Advanced theory](advanced.en.md#limiting-stream-length)

</details>

## 8. 🟡 A subscriber received both a `message` and a `pmessage` for one `PUBLISH news.sport`. Why?

- A) A Redis bug
- B) It is subscribed to both the channel `news.sport` and the pattern `news.*`
- C) It subscribed twice to one channel
- D) That is how every pattern works

<details><summary>Answer</summary>

**B.** Each matching subscription produces a delivery, so `PUBLISH` also returns 2. A subscription to the pattern alone gives a single `pmessage`.
→ [Expert theory](expert.en.md#reference)

</details>

## 9. 🟡 How do you receive key expiration events?

- A) Subscribe to `__keyevent@0__:expired` with no configuration
- B) Enable `notify-keyspace-events` (for example `Ex`) and subscribe to `__keyevent@0__:expired`
- C) Use `XREAD`
- D) Call `PUBSUB EXPIRED`

<details><summary>Answer</summary>

**B.** Notifications are off by default. They remain Pub/Sub: no delivery guarantees.
→ [Advanced theory](advanced.en.md#keyspace-notifications)

</details>

## 10. 🟡 Which statements about ordinary and sharded broadcast are true? (several)

- A) `SPUBLISH` reaches `SUBSCRIBE` subscribers
- B) `SPUBLISH` reaches only `SSUBSCRIBE` subscribers
- C) In Cluster a sharded channel is tied to a slot
- D) Sharded messages arrive with the type `smessage`

<details><summary>Answer</summary>

**B, C, D.** The channel spaces are separate: A is false.
→ [Advanced theory](advanced.en.md#sharded-pubsub)

</details>

## 11. 🔴 An entry is in a group's PEL. What happens after `XDEL` and then `XREADGROUP ... 0`?

- A) The entry also disappears from the PEL
- B) The entry returns with an empty body (`(nil)`) and must be acknowledged
- C) Redis returns an error
- D) The entry returns with its original content

<details><summary>Answer</summary>

**B.** `XDEL` does not touch the PEL. To remove references too, use `XACKDEL`/`XDELEX` with `DELREF`.
→ [Expert theory](expert.en.md#3-xdel-leaves-the-entry-in-the-pel)

</details>

## 12. 🔴 Two groups read a stream. Group 1 acknowledged entries via `XACKDEL ... ACKED`. What does the command reply?

- A) `1` — the entry is deleted
- B) `2` — acknowledged but not deleted: another group still needs the entry
- C) `-1`
- D) An error

<details><summary>Answer</summary>

**B.** `ACKED` mode deletes an entry only once all groups have acknowledged it. Code `-1` means there is no such entry.
→ [Expert theory](expert.en.md#reference)

</details>
