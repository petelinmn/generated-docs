---
title: "Quiz: Kafka CLI"
lang: en
track: kafka
kind: library
doc: quiz
slug: kafka-cli
part: 1
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-07
---

# Quiz: Kafka CLI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to create a topic with 6 partitions?

- A) `kafka-acls.sh --create`
- B) `kafka-topics.sh --create --partitions 6`
- C) `kafka-configs.sh --add-config partitions=6`
- D) `kafka-console-producer.sh --partitions 6`

<details><summary>Answer</summary>

**B.** That is kafka-topics' job.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does the console consumer do without `--from-beginning` and a group?

- A) Reads the first 10
- B) Deletes what it reads
- C) Reads new records only
- D) Reads everything

<details><summary>Answer</summary>

**C.** `auto.offset.reset=latest`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Within what is ordering guaranteed?

- A) A topic
- B) The cluster
- C) A group
- D) A partition

<details><summary>Answer</summary>

**D.** Partitions are read independently.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Before resetting offsets you should:

- A) Stop consumers and do a `--dry-run`
- B) Delete the topic
- C) Restart the broker
- D) Nothing

<details><summary>Answer</summary>

**A.** The group must be inactive.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `--shift-by -1` means:

- A) Reset to the beginning
- B) Step back one record in each selected partition
- C) Skip a record
- D) Delete a record

<details><summary>Answer</summary>

**B.** A shift from the current position.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Trying to reduce the partition count:

- A) Silently drops extras
- B) Redistributes keys
- C) Fails with an error
- D) Merges partitions

<details><summary>Answer</summary>

**C.** It is unsupported.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Is `kafka-delete-records.sh` irreversible?

- A) No, there is a bin
- B) `--dry-run` undoes it
- C) An offset reset undoes it
- D) Yes

<details><summary>Answer</summary>

**D.** Data below the bound is gone.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Why `--throttle` when moving partitions?

- A) To not starve client traffic
- B) To speed it up
- C) Encryption
- D) Record ordering

<details><summary>Answer</summary>

**A.** Replication competes with load.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What replaces `--property` in the console tools?

- A) Nothing
- B) `--reader-property` and `--formatter-property`
- C) `--set`
- D) `--env`

<details><summary>Answer</summary>

**B.** The old flags are deprecated.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Where to keep the CLI password?

- A) In git
- B) In a topic name
- C) In a protected `--command-config` file
- D) In a command argument

<details><summary>Answer</summary>

**C.** Arguments show in process lists and history.
→ [Expert theory](expert.en.md)

</details>
