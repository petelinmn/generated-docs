---
title: "Exercises: Kafka security"
lang: en
track: kafka
kind: module
doc: exercises
slug: 11-security
part: 3
tags: [kafka,security,tls,sasl,acl,authorization,quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Exercises: Kafka security

🌐 [Русский](exercises.ru.md) · **English**

> Work only on a disposable broker and teaching certificates. The rig is in the [basics](basics.en.md#how-the-code-was-verified). Afterwards: `docker rm -f kafkas`.

## 1. 🟢 Connection refusals

**Task:** connect to the secured port with the right password, a wrong password, without security settings and over `SSL` without SASL. Write down what the client sees.

**Expected output:** the right login works; the other three are `_TRANSPORT`, and only the wrong password names its cause in the error text.

<details><summary>Hint</summary>

Attach `error_cb` and call `poll` after the error.

</details>

<details><summary>Solution</summary>

See the `probe` function and the probes in the [basics](basics.en.md#connecting-and-how-it-fails).

</details>

## 2. 🟢 The first ACLs

**Task:** give `alice` the right to write to the topic `orders` with `kafka-acls.sh` and make sure that before it writing gave `TOPIC_AUTHORIZATION_FAILED`.

**Expected output:** first `TOPIC_AUTHORIZATION_FAILED`, after the rule writing works.

<details><summary>Hint</summary>

The `--producer` flag grants `Create`, `Write` and `Describe`.

</details>

<details><summary>Solution</summary>

See the code in the [basics](basics.en.md#acls-the-first-rules).

</details>

## 3. 🟡 Topic and group

**Task:** give `bob` read access to the topic, check consuming, then give the right on the group and check again. Explain the two different errors (if there were any).

**Expected output:** both times before the group right — `GROUP_AUTHORIZATION_FAILED`; afterwards the record is read.

<details><summary>Hint</summary>

The group is checked before the topic.

</details>

<details><summary>Solution</summary>

See the code in the [basics](basics.en.md#reading-topic-and-group).

</details>

## 4. 🟡 Deny and prefix

**Task:** add a `Read` deny on the topic for `bob` and check that it beats the allow. Then grant `alice` writing by the prefix `events-` and check two topics.

**Expected output:** the deny wins; the topic with the prefix is available, the other is not.

<details><summary>Hint</summary>

`--deny-principal`, `--resource-pattern-type prefixed`.

</details>

<details><summary>Solution</summary>

See the code in the [advanced theory](advanced.en.md#deny-rules-and-patterns).

</details>

## 5. 🔴 SCRAM and a quota

**Task:** create a SCRAM user with `kafka-configs.sh`, connect as it and write a message. Then limit `alice` to 1 MB/s and measure writing 10 MB with and without the quota.

**Expected output:** SCRAM login works, PLAIN for that user is refused; with the quota writing takes seconds, without it fractions of a second.

<details><summary>Hint</summary>

A quota is computed over a window: test with volumes well above the limit.

</details>

<details><summary>Solution</summary>

See the code in the [advanced theory](advanced.en.md#scram) and [quotas](advanced.en.md#quotas). Remove the quota: `--delete-config producer_byte_rate`.

</details>
