---
title: "Glossary: Computer networks"
lang: en
track: networks
kind: track
doc: glossary
slug: networks
tags: [networking, glossary]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Glossary: Computer networks

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly tinted in the text, and a click opens the explanation. The tinting can be switched off with the “Hints” toggle in the site header.

## Encapsulation

<!-- match: encapsulation, encapsulated -->

Adding a header to the data at each layer on the way out; the receiver strips the headers in reverse order. [More](modules/01-layers-and-model/basics.en.md)

## Socket

<!-- match: socket, sockets -->

The interface through which a program sends and receives data over the network; the kernel adds the lower headers. [More](modules/01-layers-and-model/basics.en.md)

## Latency

<!-- match: latency -->

The time a packet takes to travel across the network; not to be confused with bandwidth. [More](modules/01-layers-and-model/basics.en.md)

## Bandwidth

<!-- match: bandwidth -->

How many bits per second can pass through a link. [More](modules/01-layers-and-model/basics.en.md)

## RTT

<!-- match: RTT, round-trip time -->

Round-trip time: how long passes from sending a request to receiving the reply. [More](modules/01-layers-and-model/basics.en.md)

## MTU

<!-- match: MTU -->

The largest packet a link carries whole; 1500 bytes for Ethernet. [More](modules/01-layers-and-model/basics.en.md)

## MSS

<!-- match: MSS -->

The largest amount of data in one TCP segment: the MTU minus IP and TCP headers (1460 bytes for IPv4). [More](modules/01-layers-and-model/basics.en.md)

## BDP

<!-- match: BDP, bandwidth-delay product -->

Bandwidth times RTT: how much data is in flight at once. [More](modules/01-layers-and-model/basics.en.md)

## OSI

<!-- match: OSI -->

The seven-layer reference model of a network; in practice TCP/IP is what works and OSI serves as a vocabulary. [More](modules/01-layers-and-model/basics.en.md)

## CIDR

<!-- match: CIDR -->

Network notation with a prefix, for example `192.168.10.0/24`: the number after the slash is how many leading address bits identify the network. [More](modules/02-ip-and-routing/basics.en.md)

## Default gateway

<!-- match: default gateway, default gateways -->

The router to which a host sends everything that does not belong to its subnet. [More](modules/02-ip-and-routing/basics.en.md)

## NAT

<!-- match: NAT, PAT -->

Rewriting the address and port of packets at the network border: many private addresses share one public one. [More](modules/02-ip-and-routing/basics.en.md)

## ARP

<!-- match: ARP -->

The protocol that finds a neighbour's MAC address from its IP address on the same network. [More](modules/02-ip-and-routing/basics.en.md)

## ICMP

<!-- match: ICMP -->

The IP error-reporting and diagnostics protocol; `ping` and `traceroute` run on it. [More](modules/02-ip-and-routing/basics.en.md)

## TTL

<!-- match: TTL -->

A counter in the IP header: each router decreases it by 1, and at zero the packet is dropped. [More](modules/02-ip-and-routing/basics.en.md)

## BGP

<!-- match: BGP -->

The protocol for exchanging routes between autonomous systems — the basis of internet routing. [More](modules/02-ip-and-routing/basics.en.md)

## Port

<!-- match: ~port, ~ports -->

A 16-bit number by which the transport layer tells programs on one machine apart. [More](modules/03-tcp-and-udp/basics.en.md)

## TCP

<!-- match: TCP -->

A connection-oriented transport protocol: a reliable, ordered byte stream. [More](modules/03-tcp-and-udp/basics.en.md)

## UDP

<!-- match: UDP -->

A connectionless transport protocol: separate datagrams with no delivery or order guarantees. [More](modules/03-tcp-and-udp/basics.en.md)

## Three-way handshake

<!-- match: three-way handshake, three-way handshakes -->

Setting up a TCP connection with three segments: SYN, SYN-ACK, ACK. [More](modules/03-tcp-and-udp/basics.en.md)

## TIME_WAIT

<!-- match: TIME_WAIT -->

The state of the side that closed a connection: waiting twice the segment lifetime so old packets do not enter a new connection. [More](modules/03-tcp-and-udp/basics.en.md)

## Nagle's algorithm

<!-- match: Nagle's algorithm, Nagle -->

Accumulates small writes into one TCP segment until the previous one is acknowledged; disabled by `TCP_NODELAY`. [More](modules/03-tcp-and-udp/basics.en.md)
