---
title: "Quiz: internals"
lang: en
track: rabbitmq
kind: module
doc: quiz
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Quiz: internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the broker run on?

- A) Node.js
- B) Erlang and its virtual machine
- C) The JVM
- D) Native C++ code

<details><summary>Answer</summary>

**B.** The broker is an Erlang/OTP application; the other platforms are not used.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does Khepri store?

- A) Client logs
- B) A week of metrics
- C) Definitions of objects and users
- D) Message bodies

<details><summary>Answer</summary>

**C.** It is metadata. Messages live in queue storage.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is needed to change metadata in a cluster?

- A) All nodes
- B) Any single node
- C) Only the node with the management plugin
- D) A majority of nodes

<details><summary>Answer</summary>

**D.** Raft needs a majority: not all, and one is not enough.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What makes the default node name?

- A) `rabbit@<host>`
- B) A random UUID
- C) IP and port
- D) The vhost name

<details><summary>Answer</summary>

**A.** The `rabbit` prefix and the host name.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A container is recreated on the same volume with another `--hostname`. What do you see?

- A) The old data is deleted
- B) An empty broker, the old data lies next to it
- C) All queues are there
- D) The node does not start

<details><summary>Answer</summary>

**B.** A directory is created for the new name; restoring the name brings the queue back.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What survived a restart in a durable classic queue?

- A) Only `delivery_mode=1`
- B) Nothing
- C) Only `delivery_mode=2` messages
- D) All messages

<details><summary>Answer</summary>

**C.** The transient message vanished despite the durable queue.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where does a 100 KB classic queue message go?

- A) The quorum log
- B) Khepri
- C) Memory only
- D) The vhost's shared store

<details><summary>Answer</summary>

**D.** It is above the 4096-byte threshold.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The default memory alarm threshold in the checked version?

- A) 0.6
- B) 0.9
- C) 0.1
- D) 1.0

<details><summary>Answer</summary>

**A.** `vm_memory_high_watermark` returned `{ok,0.6}`. Older versions used 0.4, hence the confusion.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is `rabbitmqctl eval` dangerous?

- A) It disables TLS
- B) It runs arbitrary code inside the broker
- C) It always restarts the node
- D) It deletes metrics

<details><summary>Answer</summary>

**B.** A wrong expression can change or crash the node; the command by itself does none of the others.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does 4.4.1 do on declaring a transient non-exclusive queue?

- A) Silently makes it durable
- B) Closes only the channel with code 406
- C) Closes the connection with code 541
- D) Creates the queue

<details><summary>Answer</summary>

**C.** The `transient_nonexcl_queues` feature is denied by default; the connection closes, not just the channel.
→ [Expert theory](expert.en.md)

</details>
