---
title: "Quiz: rabbitmqctl"
lang: en
track: rabbitmq
kind: library
doc: quiz
slug: rabbitmqctl
part: 2
tags: [rabbitmq,rabbitmqctl,rabbitmq-diagnostics,rabbitmqadmin,policy,permissions]
versions: "RabbitMQ 4.4.1; rabbitmqadmin 2.35.0"
status: draft
updated: 2026-12-01
---

# Quiz: rabbitmqctl

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 In what order does `set_permissions` take expressions?

- A) configure, read, write
- B) configure, write, read
- C) read, write, configure
- D) write, read, configure

<details><summary>Answer</summary>

**B.** Swapping write and read is a common cause of `ACCESS_REFUSED`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which flag selects the virtual host?

- A) `-n`
- B) `-h`
- C) `-p`
- D) `-v`

<details><summary>Answer</summary>

**C.** `-n` selects the node, not the vhost.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What can a new user without permissions do?

- A) Everything
- B) Read only
- C) Only `/`
- D) Access no vhost

<details><summary>Answer</summary>

**D.** Permissions must be granted explicitly per vhost.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `rabbitmqctl` need to reach a node?

- A) A matching Erlang cookie
- B) The `guest` password
- C) The management plugin
- D) A TLS certificate in all cases

<details><summary>Answer</summary>

**A.** User passwords are for the HTTP API, not `rabbitmqctl`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Two policies match a queue. What applies?

- A) Neither
- B) One, with the higher priority
- C) Both, merged
- D) The first created

<details><summary>Answer</summary>

**B.** Policies are not merged.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What is missing from a definitions export?

- A) Bindings
- B) Policies
- C) Messages
- D) Users

<details><summary>Answer</summary>

**C.** It is a copy of topology, not data.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which output should a script parse?

- A) The `pretty_table` output
- B) The node log
- C) The UI web page
- D) `--formatter json`

<details><summary>Answer</summary>

**D.** The table contains decoration and control characters.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How does `rabbitmqadmin` 2.x work?

- A) Over the HTTP API
- B) Over AMQP
- C) It reads data files
- D) Via the cookie

<details><summary>Answer</summary>

**A.** It needs a user and password, not a cookie.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `list_queues -p typo` with a missing vhost…

- A) Creates the vhost
- B) An empty list and exit code 0
- C) An error and code 64
- D) Shows `/`

<details><summary>Answer</summary>

**B.** Check that the vhost exists separately (`list_vhosts`).
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `rabbitmqctl reset` do?

- A) Resets metrics
- B) Changes the password
- C) Returns the node to a virgin state, losing data
- D) Restarts without loss

<details><summary>Answer</summary>

**C.** A lossless restart is `stop_app` and `start_app`.
→ [Expert theory](expert.en.md)

</details>
