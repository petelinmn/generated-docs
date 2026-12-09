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

## DNS

<!-- match: DNS -->

A distributed hierarchical name database: translates names into addresses and stores other data about domains. [More](modules/04-dns/basics.en.md)

## Recursive resolver

<!-- match: recursive resolver, recursive resolvers, resolver, resolvers -->

A server that walks the DNS hierarchy on behalf of a client and caches the answers. [More](modules/04-dns/basics.en.md)

## Authoritative server

<!-- match: authoritative server, authoritative servers -->

A server that stores a zone's records and is responsible for it. [More](modules/04-dns/basics.en.md)

## NXDOMAIN

<!-- match: NXDOMAIN -->

DNS response code 3: the name does not exist. Different from NODATA (the name exists, the record type does not). [More](modules/04-dns/expert.en.md)

## Glue record

<!-- match: glue record, glue records, glue -->

The address of a name server inside the zone it serves; stored at the parent to avoid a circular dependency. [More](modules/04-dns/expert.en.md)

## DNSSEC

<!-- match: DNSSEC -->

Signatures on DNS records: verifies authenticity and integrity of an answer without encrypting queries. [More](modules/04-dns/expert.en.md)

## HTTP

<!-- match: HTTP, HTTP/1.1 -->

An application-layer request–response protocol for the web and APIs; it keeps no state between requests by itself. [More](modules/05-http/basics.en.md)

## Idempotency

<!-- match: idempotent, idempotency -->

A property of an operation: repeating it leaves the same state as the first call (`PUT`, `DELETE`; not `POST`). [More](modules/05-http/basics.en.md)

## Cookie

<!-- match: cookie, cookies -->

A small value the server issues through `Set-Cookie` and the client returns in the `Cookie` header; carries state between requests. [More](modules/05-http/basics.en.md)

## Keep-alive

<!-- match: keep-alive -->

Reusing one TCP connection for many HTTP requests; on by default in HTTP/1.1. [More](modules/05-http/advanced.en.md)

## ETag

<!-- match: ETag -->

A "fingerprint" of a resource version; together with `If-None-Match` it lets the server answer `304` with no body. [More](modules/05-http/advanced.en.md)

## CORS

<!-- match: CORS, preflight -->

The mechanism by which a server lets a browser read a response for a page from another origin; complex requests are preceded by an `OPTIONS` request (preflight). [More](modules/05-http/advanced.en.md)

## TLS

<!-- match: TLS, HTTPS -->

A secure-channel protocol over TCP: encryption, integrity and server authentication by certificate. [More](modules/06-tls/basics.en.md)

## Certificate authority

<!-- match: certificate authority, certificate authorities, ~CA, certificate, certificates -->

An organization that signs certificates; clients trust a chain leading to a root in their store. [More](modules/06-tls/basics.en.md)

## SNI

<!-- match: SNI -->

A TLS extension: the client announces the host name in the clear so a server at one address picks the right certificate. [More](modules/06-tls/advanced.en.md)

## ALPN

<!-- match: ALPN -->

A TLS extension in which client and server agree on the application protocol (`h2`, `http/1.1`). [More](modules/06-tls/advanced.en.md)

## mTLS

<!-- match: mTLS -->

Mutual TLS: a certificate is required from the client as well as from the server. [More](modules/06-tls/advanced.en.md)

## Forward secrecy

<!-- match: forward secrecy -->

The property that stealing the server's long-term key does not reveal previously recorded sessions, because session keys are ephemeral. [More](modules/06-tls/expert.en.md)

## Multiplexing

<!-- match: multiplexing -->

Sending frames of different streams interleaved over one connection (HTTP/2, QUIC). [More](modules/07-http2-http3/basics.en.md)

## HPACK

<!-- match: HPACK, QPACK -->

HTTP/2 header compression (QPACK in HTTP/3) with a shared table: a repeated header takes one byte. [More](modules/07-http2-http3/basics.en.md)

## QUIC

<!-- match: QUIC -->

A UDP-based transport with built-in TLS 1.3, independent streams and connection migration; the basis of HTTP/3. [More](modules/07-http2-http3/advanced.en.md)

## Head-of-line blocking

<!-- match: head-of-line blocking, head-of-line -->

A delay of all data because of one lost or slow item ahead. In TCP it affects all HTTP/2 streams. [More](modules/07-http2-http3/advanced.en.md)

## Framing

<!-- match: framing, framed -->

A way to mark message boundaries in a byte stream: a length prefix, a delimiter or a fixed size. [More](modules/08-sockets/advanced.en.md)

## Half-close

<!-- match: half-close, half-closed, half close, `shutdown` -->

`shutdown(SHUT_WR)`: the peer receives the end of the stream, while the side that closed can still read. [More](modules/08-sockets/basics.en.md)

## epoll

<!-- match: epoll, kqueue, IOCP -->

A kernel mechanism for waiting on events across many descriptors: the set lives in the kernel, so the cost of waiting does not grow linearly with the number of connections. [More](modules/08-sockets/expert.en.md)

## WebSocket

<!-- match: WebSocket, WebSockets, `wss` -->

A two-way channel over one TCP connection: it starts with an HTTP `Upgrade` request, then the exchange goes in frames. [More](modules/09-realtime-and-rpc/basics.en.md)

## SSE

<!-- match: SSE, Server-Sent Events, EventSource, `text/event-stream` -->

A one-way text event stream from server to client over plain HTTP with automatic reconnection and `Last-Event-ID`. [More](modules/09-realtime-and-rpc/basics.en.md)

## RPC

<!-- match: RPC, gRPC -->

Calling a function on another machine as if it were local; gRPC is RPC over HTTP/2 with Protocol Buffers messages, deadlines and status codes. [More](modules/09-realtime-and-rpc/advanced.en.md)

## Varint

<!-- match: varint, Protocol Buffers, protobuf -->

A variable-length integer: 7 bits of data per byte, the high bit marks continuation. The basis of Protocol Buffers encoding. [More](modules/09-realtime-and-rpc/advanced.en.md)

## Long polling

<!-- match: long polling, long-polling -->

A request the server holds open until data appears; after the reply the client immediately sends the next one. [More](modules/09-realtime-and-rpc/basics.en.md)

## Congestion window

<!-- match: congestion window, cwnd -->

The sender's estimate of how many bytes may be in flight without acknowledgment; not transmitted over the network. [More](modules/10-congestion-control/basics.en.md)

## BDP

<!-- match: BDP, bandwidth-delay product -->

Bandwidth times RTT: how many bytes must be in flight to fill a link. [More](modules/10-congestion-control/basics.en.md)

## Slow start

<!-- match: slow start -->

The initial phase: the window doubles every RTT until a loss or the threshold `ssthresh`. [More](modules/10-congestion-control/basics.en.md)

## AIMD

<!-- match: AIMD -->

Additive increase, multiplicative decrease: +1 segment per RTT, halved on a loss; gives a fair split of a link. [More](modules/10-congestion-control/basics.en.md)

## Bufferbloat

<!-- match: bufferbloat -->

Delay growth caused by network buffers that are too large: no losses, but packets wait long in the queue. [More](modules/10-congestion-control/advanced.en.md)

## BBR

<!-- match: BBR, CUBIC -->

Congestion control algorithms: CUBIC grows with a cubic function after a loss, BBR estimates bandwidth and RTT and does not wait for losses. [More](modules/10-congestion-control/advanced.en.md)

## Load balancer

<!-- match: load balancer, load balancing, balancer, balancers -->

A server or service that accepts connections and distributes them across a group of servers while checking their health. It can be L4 (per connection) or L7 (per HTTP request). [More](modules/11-load-balancing-and-cdn/basics.en.md)

## Reverse proxy

<!-- match: reverse proxy, reverse proxies -->

A proxy in front of application servers: the client talks to it and the backends are hidden. It terminates TLS, caches, compresses and balances. [More](modules/11-load-balancing-and-cdn/advanced.en.md)

## Consistent hashing

<!-- match: consistent hashing, consistent hash -->

Placing servers and keys on a ring: when the pool changes only about `1/N` of the keys move, unlike `hash mod N`. [More](modules/11-load-balancing-and-cdn/advanced.en.md)

## CDN

<!-- match: CDN, hit ratio, edge -->

A network of edge nodes caching responses close to users. The main metric is the cache hit ratio. [More](modules/11-load-balancing-and-cdn/advanced.en.md)

## Anycast

<!-- match: anycast -->

One IP address is announced from many places, and routing sends the client to the nearest one by path. [More](modules/11-load-balancing-and-cdn/advanced.en.md)

## X-Forwarded-For

<!-- match: X-Forwarded-For, Forwarded -->

A header with the chain of client and proxy addresses. The client can forge the left entries, so only those added by your own proxies can be trusted. [More](modules/11-load-balancing-and-cdn/expert.en.md)

## Traceroute

<!-- match: traceroute, tracert, mtr -->

A utility that sends packets with a growing TTL and finds the routers on the path from ICMP "time exceeded" messages. [More](modules/12-troubleshooting-and-security/basics.en.md)

## Firewall

<!-- match: firewall, firewalls, stateful -->

A packet filter driven by rules: the first matching rule fires, and denying by default is preferable. A stateful firewall lets in replies to outgoing requests. [More](modules/12-troubleshooting-and-security/basics.en.md)

## VPN

<!-- match: VPN -->

A protected tunnel across an untrusted network: packets are encrypted and encapsulated in other packets, which lowers the effective MTU. [More](modules/12-troubleshooting-and-security/advanced.en.md)

## SYN cookies

<!-- match: SYN cookies, SYN flood -->

A defence against SYN flood: the server's initial number is computed from addresses, ports and a secret, and no half-open connection state is stored. [More](modules/12-troubleshooting-and-security/advanced.en.md)

## Token bucket

<!-- match: token bucket, rate limiting -->

A rate-limiting algorithm: tokens accumulate at a constant rate up to a limit and a request takes a token. It allows bursts and limits the average rate. [More](modules/12-troubleshooting-and-security/advanced.en.md)
