---
title: "Quiz: Docker networking"
lang: en
track: docker
kind: module
doc: quiz
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Quiz: Docker networking

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does DNS by container names work?

- A) Nowhere
- B) In a user-defined bridge network
- C) In the default `bridge` network
- D) In `none`

<details><summary>Answer</summary>

**B.** In our run the default network gave `bad address`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What remains in the `none` network?

- A) Everything as usual
- B) Only IPv6
- C) Only loopback
- D) Only an internal network

<details><summary>Answer</summary>

**C.** `ip addr` showed `lo`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Is `-p` needed for container A to reach container B in the same network?

- A) Yes
- B) Only for TCP
- C) Only for UDP
- D) No

<details><summary>Answer</summary>

**D.** `-p` is needed for host access.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `localhost` mean inside a container?

- A) The container itself
- B) The host
- C) A neighbor container
- D) The internet

<details><summary>Answer</summary>

**A.** A container has its own network stack.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How to create a network?

- A) A network is created automatically
- B) `docker network create name`
- C) `docker run --net-new`
- D) `docker create network`

<details><summary>Answer</summary>

**B.** Then `--network name`.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `--network-alias site` do?

- A) Publishes a port
- B) Creates a network
- C) Gives the container a second name in the network
- D) Renames the container

<details><summary>Answer</summary>

**C.** `http://site` was reached successfully.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How does `-p 127.0.0.1:8080:80` differ from `-p 8080:80`?

- A) No difference
- B) Uses UDP
- C) Uses port 127
- D) Reachable only from the host itself

<details><summary>Answer</summary>

**D.** Without an address the port listens on all interfaces.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The application listens on `127.0.0.1` in the container. What about the published port?

- A) Unreachable: `0.0.0.0` is needed
- B) Works
- C) Works only over UDP
- D) Works after restart

<details><summary>Answer</summary>

**A.** Traffic arrives on the container interface, not its loopback.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How to hide a database from the outside world?

- A) Disable DNS
- B) Do not publish ports, keep it in an internal network
- C) Publish on port 0
- D) Use `latest`

<details><summary>Answer</summary>

**B.** Only containers in the same network have access.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why avoid addressing containers by IP?

- A) IP is slower
- B) IP does not work in bridge
- C) The IP is assigned dynamically and changes
- D) IP is forbidden

<details><summary>Answer</summary>

**C.** Use names.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 How does bridge connect a container to the bridge?

- A) With a cable
- B) Through `/dev/net`
- C) Through volumes
- D) With a pair of virtual veth interfaces

<details><summary>Answer</summary>

**D.** One end is inside the container, the other in the bridge.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Which driver connects containers on different Swarm hosts?

- A) `overlay`
- B) `bridge`
- C) `none`
- D) `host`

<details><summary>Answer</summary>

**A.** `bridge` is single-host only.
→ [Expert theory](expert.en.md)

</details>
