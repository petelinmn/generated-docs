---
title: "RPC: production"
lang: en
track: rabbitmq
kind: recipe
doc: advanced
slug: rpc
part: 2
tags: [rabbitmq,rpc,correlation-id,direct-reply-to,timeout]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# RPC: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Direct reply-to

The client consumes the pseudo-queue `amq.rabbitmq.reply-to` in auto-ack mode **on the same connection and channel** it publishes the request from, and does so before publishing. Replies are not durable: if the client disconnects they are dropped and the request must be resent.

## Timeouts and late replies

The client gives the request an `expiration` equal to its timeout, so an expired request still sitting in the queue is not executed in vain. A late reply is stored under its own `correlation_id` and is not confused with a new one. A long-lived client must clean such entries or the dictionary grows.

## Retries

A timeout does not mean the operation did not happen: the server may have done it and answered too late. Make operations with side effects idempotent by a request key.
