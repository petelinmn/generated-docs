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
updated: 2026-12-08
---

# Quiz: Kafka CLI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which command shows a group's lag?

- A) `kafka-features.sh`
- B) `kafka-consumer-groups.sh --describe`
- C) `kafka-topics.sh --list`
- D) `kafka-log-dirs.sh`

<details><summary>Answer</summary>

**B.** The LAG column.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to create a topic with 6 partitions?

- A) `kafka-console-producer.sh --partitions 6`
- B) `kafka-acls.sh --create`
- C) `kafka-topics.sh --create --partitions 6`
- D) `kafka-configs.sh --add-config partitions=6`

<details><summary>Answer</summary>

**C.** That is kafka-topics' job.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does the console consumer do without `--from-beginning` and a group?

- A) Reads everything
- B) Reads the first 10
- C) Deletes what it reads
- D) Reads new records only

<details><summary>Answer</summary>

**D.** `auto.offset.reset=latest`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Within what is ordering guaranteed?

- A) A partition
- B) A topic
- C) The cluster
- D) A group

<details><summary>Answer</summary>

**A.** Partitions are read independently.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Before resetting offsets you should:

- A) Nothing
- B) Stop consumers and do a `--dry-run`
- C) Delete the topic
- D) Restart the broker

<details><summary>Answer</summary>

**B.** The group must be inactive.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `--shift-by -1` means:

- A) Delete a record
- B) Reset to the beginning
- C) Step back one record in each selected partition
- D) Skip a record

<details><summary>Answer</summary>

**C.** A shift from the current position.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Trying to reduce the partition count:

- A) Merges partitions
- B) Silently drops extras
- C) Redistributes keys
- D) Fails with an error

<details><summary>Answer</summary>

**D.** It is unsupported.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Is `kafka-delete-records.sh` irreversible?

- A) Yes
- B) No, there is a bin
- C) `--dry-run` undoes it
- D) An offset reset undoes it

<details><summary>Answer</summary>

**A.** Data below the bound is gone.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why `--throttle` when moving partitions?

- A) Record ordering
- B) To not starve client traffic
- C) To speed it up
- D) Encryption

<details><summary>Answer</summary>

**B.** Replication competes with load.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What replaces `--property` in the console tools?

- A) `--env`
- B) Nothing
- C) `--reader-property` and `--formatter-property`
- D) `--set`

<details><summary>Answer</summary>

**C.** The old flags are deprecated.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Where to keep the CLI password?

- A) In a command argument
- B) In git
- C) In a topic name
- D) In a protected `--command-config` file

<details><summary>Answer</summary>

**D.** Arguments show in process lists and history.
→ [Expert theory](expert.en.md)

</details>
