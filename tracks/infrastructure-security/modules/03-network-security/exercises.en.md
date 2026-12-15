---
title: "Exercises: network security"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 03-network-security
part: 1
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
status: draft
updated: 2026-12-15
---

# Exercises: network security

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Zones

Split `10.30.0.0/21` into four `/23` subnets and check there is no overlap.

<details><summary>Hint</summary>

`subnets(new_prefix=23)`.

</details>

<details><summary>Solution</summary>

`list(ipaddress.ip_network('10.30.0.0/21').subnets(new_prefix=23))` gives 4 subnets; `overlaps` between any pair is `False`.

</details>

## 2. Rules

Add the rule "mgmt → data 5432" to the model and explain why it is better not to.

<details><summary>Hint</summary>

Administrator access to data.

</details>

<details><summary>Solution</summary>

The rule can be added, but it is better to give access through a bastion with a log and temporary rights: a direct path from mgmt widens risk.

</details>

## 3. Routes

Which peer will the router choose for `10.8.0.77` in the example?

<details><summary>Hint</summary>

The longest prefix.

</details>

<details><summary>Solution</summary>

`office`: `10.8.0.77` is not in the `/32` but is in the `/24`.

</details>

## 4. Review

Draw up a list of questions for a quarterly firewall rule review.

<details><summary>Hint</summary>

Owner, expiry, log.

</details>

<details><summary>Solution</summary>

For each rule: an owner, a reason, an expiry; is there traffic per the log; no "any → any"; no open management ports.

</details>
