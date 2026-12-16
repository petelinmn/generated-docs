---
title: "Exercises: load balancing and proxies"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 10-load-balancing-and-proxies
part: 2
tags: [grpc, load-balancing, proxy, envoy, grpc-web, json-transcoding]
status: draft
updated: 2026-12-16
---

# Exercises: load balancing and proxies

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A fourth server

Add `d` and predict the output.

<details><summary>Hint</summary>

The address list.

</details>

<details><summary>Solution</summary>

With `round_robin` all four in a cycle (which one starts is not known in advance); `pick_first` does not change.

</details>

## 2. A failure

What happens with `pick_first` if `a` is stopped?

<details><summary>Hint</summary>

Moving to the next.

</details>

<details><summary>Solution</summary>

The channel connects to the next address of the list; calls at the moment of failure may get `Unavailable`.

</details>

## 3. Kubernetes

Write the channel address for a headless service `greeter` on port 5000.

<details><summary>Hint</summary>

The `dns` scheme.

</details>

<details><summary>Solution</summary>

`dns:///greeter:5000` with `RoundRobinConfig`.

</details>
