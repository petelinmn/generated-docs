---
title: "Quiz: Networking"
lang: en
track: linux
kind: module
doc: quiz
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-03
---

# Quiz: Networking

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which command shows interface addresses briefly?

- A) `dig`
- B) `ip -br addr`
- C) `ip route`
- D) `ss -ltn`

<details><summary>Answer</summary>

**B.** `ip route` is routes, `ss` is sockets.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where does a packet with no specific route go?

- A) To `lo`
- B) To DNS
- C) To the default route (`default via`)
- D) It is dropped

<details><summary>Answer</summary>

**C.** See it with `ip route get`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is asked first with the line `hosts: files dns`?

- A) The DNS server
- B) `/etc/resolv.conf`
- C) The gateway
- D) `/etc/hosts`

<details><summary>Answer</summary>

**D.** Then DNS from `/etc/resolv.conf`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `curl` code 7 mean?

- A) Failed to connect
- B) A timeout
- C) HTTP 404
- D) A TLS error

<details><summary>Answer</summary>

**A.** A timeout is 28.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How to find which process listens on port 18080?

- A) `dig`
- B) `ss -ltnp`
- C) `ip addr`
- D) `ping`

<details><summary>Answer</summary>

**B.** `-p` shows the process.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A service listens on `127.0.0.1:8080`. Is it reachable from outside?

- A) Only over IPv6
- B) Only via DNS
- C) No, only locally
- D) Yes

<details><summary>Answer</summary>

**C.** For all addresses — `0.0.0.0`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What did `curl` return with a `drop` rule on the port?

- A) A refusal (7)
- B) 200
- C) A DNS error (6)
- D) A timeout (28)

<details><summary>Answer</summary>

**D.** `drop` silently discards packets.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `nft flush ruleset` remove?

- A) All nftables rules
- B) Routes
- C) Addresses
- D) The DNS cache

<details><summary>Answer</summary>

**A.** Persistent rules stay in `/etc/nftables.conf`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Does `ip addr add` survive a reboot?

- A) Only for `lo`
- B) No
- C) Yes
- D) Only on Ubuntu

<details><summary>Answer</summary>

**B.** Persistently — netplan, NetworkManager, systemd-networkd.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why does `dig localhost @127.0.0.1` fail while `getent hosts localhost` works?

- A) No `NET_ADMIN`
- B) `getent` is DNS
- C) `dig` does not read `/etc/hosts` and asks a non-existent DNS
- D) `localhost` is forbidden

<details><summary>Answer</summary>

**C.** `getent` goes through the system resolver.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How do `drop` and `reject` differ for a client?

- A) No difference
- B) `reject` is slower
- C) `drop` logs
- D) `drop` → a timeout, `reject` → an immediate refusal

<details><summary>Answer</summary>

**D.** A refusal reports the error faster.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What must be added before `policy drop` in `input` on a remote server?

- A) An SSH allow and `ct state established,related accept`
- B) A DNS rule
- C) Nothing
- D) A default route

<details><summary>Answer</summary>

**A.** Otherwise the current session drops.
→ [Expert theory](expert.en.md)

</details>
