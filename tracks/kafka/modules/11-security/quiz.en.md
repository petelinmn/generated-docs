---
title: "Quiz: Kafka security"
lang: en
track: kafka
kind: module
doc: quiz
slug: 11-security
part: 3
tags: [kafka,security,tls,sasl,acl,authorization,quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Quiz: Kafka security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the listener protocol `SASL_SSL` mean?

- A) Nothing: it is a listener name
- B) TLS encryption and a SASL login
- C) Encryption only
- D) A password login without encryption

<details><summary>Answer</summary>

**B.** `SSL` encrypts, `SASL_PLAINTEXT` is a login without encryption, `SASL_SSL` is both.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The authorizer is on and there are no ACLs. What can an ordinary user do?

- A) Only read
- B) Only write
- C) Nothing: everything is forbidden except for super users
- D) Everything until denies exist

<details><summary>Answer</summary>

**C.** With `allow.everyone.if.no.acl.found=false` resources without rules are closed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which error does a producer without the `Write` right get?

- A) `GROUP_AUTHORIZATION_FAILED`
- B) `UNKNOWN_TOPIC_OR_PARTITION`
- C) `_MSG_TIMED_OUT`
- D) `TOPIC_AUTHORIZATION_FAILED`

<details><summary>Answer</summary>

**D.** The error arrives in the record's delivery report.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which rights does a group consumer need?

- A) `Read` on the topic and `Read` on the group
- B) `Read` on the topic only
- C) `Write` on the group only
- D) `Create` on the cluster

<details><summary>Answer</summary>

**A.** Without the group right: `GROUP_AUTHORIZATION_FAILED`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What wins with both an allow and a deny of `Read` for one user?

- A) A configuration error
- B) The deny
- C) The allow
- D) The later rule

<details><summary>Answer</summary>

**B.** A deny is checked before allows.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `--resource-pattern-type prefixed` with the topic `events-` give?

- A) Rights on all topics of the cluster
- B) A deny for the other topics
- C) Rights on every topic whose name starts with `events-`
- D) Rights on the topic `events-` only

<details><summary>Answer</summary>

**C.** `events-clicks` matched, `payments` did not.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What did logging in as `carol` with PLAIN show, if she exists only in SCRAM?

- A) A successful login
- B) A login with limited rights
- C) An automatic switch to SCRAM
- D) A refusal: invalid username or password

<details><summary>Answer</summary>

**D.** PLAIN users are defined in the broker's JAAS configuration, SCRAM users in the metadata.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What did `enable.ssl.certificate.verification=False` show with an address outside the certificate?

- A) The connection succeeded but without protection against server impersonation
- B) The connection was refused
- C) The certificate was renewed
- D) Encryption got enabled

<details><summary>Answer</summary>

**A.** That is why verification must not be disabled in production.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How did the `producer_byte_rate` quota show itself in the experiment?

- A) The broker restarted
- B) The broker delayed replies: 10 MB at a 1 MB/s limit took 6–9 seconds
- C) Records were rejected with an error
- D) Records were lost

<details><summary>Answer</summary>

**B.** The client waits, there are no errors.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 A client got `_TRANSPORT` on connecting. What to do?

- A) Restart the broker
- B) Change the client version
- C) Read the error text (`error_cb`) and the broker log: the code does not tell causes apart
- D) Increase the timeout

<details><summary>Answer</summary>

**C.** A wrong password, a certificate problem and a closed connection give one code.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why did a broker with an authorizer fail to start with `CLUSTER_AUTHORIZATION_FAILED` from the controller?

- A) It ran out of memory
- B) The cluster id is wrong
- C) The client certificate was not found
- D) The `User:ANONYMOUS` principal of an unprotected listener has no rights

<details><summary>Answer</summary>

**D.** In a lab it is made a super user, in production the listener is protected.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why does TLS cost the broker more CPU than the cipher alone?

- A) Zero-copy does not work: data from the cache cannot go to the socket without processing
- B) TLS disables the page cache
- C) TLS raises the partition count
- D) TLS disables replication

<details><summary>Answer</summary>

**A.** The documentation: `sendfile` is not used when TLS is enabled.
→ [Expert theory](expert.en.md)

</details>
