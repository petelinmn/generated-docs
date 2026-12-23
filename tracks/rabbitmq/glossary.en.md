---
title: "Glossary: RabbitMQ"
lang: en
track: rabbitmq
kind: track
doc: glossary
slug: rabbitmq
tags: [rabbitmq, glossary]
versions: "RabbitMQ 4.4; AMQP 0-9-1; Python pika"
status: draft
updated: 2026-12-23
---

# Glossary: RabbitMQ

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Broker

<!-- match: broker, brokers -->

A RabbitMQ server that accepts messages from publishers, routes them and delivers them to consumers. [More](modules/01-messaging-basics/basics.en.md)

## Producer

<!-- match: producer, producers, publisher, publishers -->

An application that publishes messages to an exchange. [More](modules/01-messaging-basics/basics.en.md)

## Consumer

<!-- match: consumer, consumers -->

An application that receives messages from a queue and acknowledges their processing. [More](modules/01-messaging-basics/basics.en.md)

## Exchange

<!-- match: exchange, exchanges -->

The entry point for messages: by its type and bindings it decides which queues get a copy. [More](modules/02-exchanges-and-routing/basics.en.md)

## Queue

<!-- match: queue, queues -->

A buffer that stores messages in arrival order until a consumer takes them. [More](modules/03-queues-and-delivery/basics.en.md)

## Binding

<!-- match: binding, bindings -->

A rule that links an exchange to a queue (or another exchange) by a key or pattern. [More](modules/02-exchanges-and-routing/basics.en.md)

## Routing key

<!-- match: routing key, routing keys -->

A string on a message that an exchange uses to pick matching bindings. [More](modules/02-exchanges-and-routing/basics.en.md)

## Virtual host

<!-- match: virtual host, virtual hosts, vhost, vhosts -->

A logically isolated namespace inside a broker with its own exchanges, queues and permissions. [More](modules/11-security/basics.en.md)

## Acknowledgement

<!-- match: ack, acknowledgement, acknowledgements -->

A consumer's signal that a message was processed and can be removed from the queue; `nack` returns it. [More](modules/03-queues-and-delivery/basics.en.md)

## Prefetch

<!-- match: prefetch, `basic.qos` -->

A limit on the unacknowledged messages the broker delivers to a consumer at once. [More](modules/03-queues-and-delivery/basics.en.md)

## Publisher confirms

<!-- match: publisher confirms, publisher confirm -->

A mechanism in which the broker tells the publisher it has taken responsibility for a message. [More](modules/05-reliability/basics.en.md)

## Durability

<!-- match: durable, durability -->

A flag on a queue or exchange meaning its definition survives a broker restart. [More](modules/05-reliability/basics.en.md)

## Persistent message

<!-- match: persistent message, persistent messages -->

A message written to disk; it survives a restart if it sits in a durable queue. [More](modules/05-reliability/basics.en.md)

## Dead letter exchange

<!-- match: dead letter exchange, dead-letter exchange, dlx, dead letter queue, dlq -->

An exchange that receives messages that were rejected, expired or did not fit into a queue. [More](modules/06-dead-lettering-and-retries/basics.en.md)

## TTL

<!-- match: =TTL -->

A message or queue lifetime; once it expires the message is dropped or dead-lettered. [More](modules/06-dead-lettering-and-retries/basics.en.md)

## Quorum queue

<!-- match: quorum queue, quorum queues -->

A replicated queue based on Raft consensus: a message is confirmed once a majority of nodes has written it. [More](modules/07-queue-types/basics.en.md)

## Stream

<!-- match: =Stream, =Streams, rabbitmq stream -->

An append-only message log that many consumers can read from any offset. [More](modules/07-queue-types/basics.en.md)

## Raft

<!-- match: raft -->

A consensus algorithm behind quorum queues and streams: it elects a leader and replicates a log. [More](modules/07-queue-types/basics.en.md)

## Cluster

<!-- match: cluster, clusters -->

Several RabbitMQ nodes joined into one logical broker. [More](modules/08-clustering/basics.en.md)

## Node

<!-- match: ~node, ~nodes -->

A single RabbitMQ instance (an Erlang VM) in a cluster. [More](modules/08-clustering/basics.en.md)

## Erlang

<!-- match: erlang, beam -->

The language and virtual machine RabbitMQ is written in; Erlang processes are lightweight and isolated. [More](modules/13-internals/basics.en.md)

## AMQP

<!-- match: =AMQP, amqp 0-9-1 -->

A messaging protocol; RabbitMQ uses AMQP 0-9-1 by default. [More](modules/01-messaging-basics/basics.en.md)

## Channel

<!-- match: ~channel, ~channels, `channel`, `channels` -->

A lightweight virtual connection inside one TCP connection; almost all operations go through a channel. [More](modules/01-messaging-basics/basics.en.md)

## Federation

<!-- match: federation -->

A plugin that moves messages between exchanges or queues of different brokers across unreliable networks. [More](modules/12-federation-and-shovel/basics.en.md)

## Shovel

<!-- match: shovel, shovels -->

A plugin that consumes messages from a source and republishes them to a destination, possibly on another broker. [More](modules/12-federation-and-shovel/basics.en.md)

## Policy

<!-- match: ~policy, ~policies -->

A rule that applies settings (TTL, limits, DLX) to existing queues and exchanges matching a name pattern. [More](modules/03-queues-and-delivery/basics.en.md)

## Management plugin

<!-- match: management plugin, management ui, management api -->

A plugin with a web UI and HTTP API for managing and monitoring the broker. [More](modules/09-monitoring/basics.en.md)

## Flow control

<!-- match: flow control, back pressure, backpressure -->

A mechanism that slows publishers down when the broker cannot keep up or is short on memory. [More](modules/10-performance/basics.en.md)

## Resource alarm

<!-- match: memory alarm, disk alarm, resource alarm, alarm -->

A state in which the broker blocks publishers because it is short on memory or disk space. [More](modules/10-performance/basics.en.md)

## Rejection / Reject

<!-- match: basic.reject, basic.nack -->

A command by which a consumer rejects a message; with `requeue` it goes back to the queue. [More](modules/03-queues-and-delivery/basics.en.md)

## Idempotency

<!-- match: idempotent, idempotency -->

A processing property: redelivering the same message does not change the result. [More](modules/04-messaging-patterns/basics.en.md)

## Delivery semantics

<!-- match: at-least-once, at-most-once, exactly-once -->

A delivery guarantee: at least once (duplicates possible), at most once (loss possible) or exactly once (achieved via idempotency). [More](modules/05-reliability/basics.en.md)

## TLS

<!-- match: =TLS -->

Encryption of client connections and of node-to-node traffic. [More](modules/11-security/basics.en.md)

## Topic exchange

<!-- match: topic exchange -->

An exchange that routes by a pattern of the routing key (`*` is one word, `#` is any number of words). [More](modules/02-exchanges-and-routing/basics.en.md)

## Direct exchange

<!-- match: direct exchange -->

An exchange that delivers a message to queues whose binding key equals the routing key exactly. [More](modules/02-exchanges-and-routing/basics.en.md)

## Fanout exchange

<!-- match: fanout exchange -->

An exchange that copies every message to all bound queues, ignoring the routing key. [More](modules/02-exchanges-and-routing/basics.en.md)

## Work queue

<!-- match: work queue, competing consumers -->

A pattern where several consumers take tasks from one queue, so the work is shared between them. [More](modules/04-messaging-patterns/basics.en.md)
