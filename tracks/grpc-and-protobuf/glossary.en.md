---
title: "Glossary: gRPC and Protocol Buffers"
lang: en
track: grpc-and-protobuf
kind: track
doc: glossary
slug: grpc-and-protobuf
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Glossary: gRPC and Protocol Buffers

🌐 [Русский](glossary.ru.md) · **English**

## RPC

<!-- match: =RPC -->

Remote procedure call: calling a function on another machine that looks like an ordinary call. [Read more](modules/01-rpc-and-grpc-intro/basics.en.md)

## Stub

<!-- match: stub, stubs -->

A generated client object whose methods send calls to the server. [Read more](modules/01-rpc-and-grpc-intro/advanced.en.md)

## Field number

<!-- match: field number, field numbers -->

The number identifying a protobuf field in binary data; it does not change once published. [Read more](modules/02-protobuf-basics/advanced.en.md)

## Streaming call

<!-- match: streaming call, streaming calls -->

Sending several messages within one call: from the server, from the client or both ways. [Read more](modules/04-streaming/basics.en.md)

## Deadline

<!-- match: deadline, deadlines -->

The latest time of a call: after it the result is not needed and the call ends with DeadlineExceeded. [Read more](modules/05-errors-and-deadlines/basics.en.md)

## Trailers

<!-- match: trailers -->

Metadata that arrives at the end of a response together with the call status. [Read more](modules/07-metadata-and-interceptors/basics.en.md)

## Interceptor

<!-- match: interceptor, interceptors -->

A wrapper around a call on the client or server for logs, authorization and metrics. [Read more](modules/07-metadata-and-interceptors/basics.en.md)

## Hedging

<!-- match: hedging -->

Sending a spare copy of a request without waiting for the first one to fail. [Read more](modules/09-retries-and-resilience/advanced.en.md)

## Varint

<!-- match: varint -->

A variable-length integer: 7 bits per byte, the high bit means more follows. [Read more](modules/11-wire-format/basics.en.md)

## FieldMask

<!-- match: FieldMask -->

A list of field paths to change in a partial update. [Read more](modules/14-api-design/advanced.en.md)
