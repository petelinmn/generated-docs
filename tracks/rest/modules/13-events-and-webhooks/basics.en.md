---
title: "13 · Events and webhooks: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 13-events-and-webhooks
part: 3
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 13 · Events and webhooks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [09 · Reliability](../09-reliability/basics.en.md), [10 · Security](../10-security/basics.en.md) · **Time:** ~1 h

## What this module is about

The delivery service asks the tea shop every five seconds: "is order 17 paid?". Thousands of requests for a single "yes". By the end the reader can send events, accept a webhook so that it cannot be forged, and read an SSE stream.

## Setup

Save the server to `shop.py` and run `python shop.py`. It plays two roles: accepts webhooks on `POST` and serves an event stream on `GET /events`.

```python
import hashlib
import hmac
import json
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

SECRET = b"whsec_demo"  # shared by sender and receiver
TOLERANCE = 300  # seconds
processed = set()
EVENTS = [(1, "order.paid", {"order": 17}), (2, "order.shipped", {"order": 17}),
          (3, "order.delivered", {"order": 17})]


def sign(timestamp, body):
    return hmac.new(SECRET, f"{timestamp}.".encode() + body, hashlib.sha256).hexdigest()


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, text=""):
        data = text.encode()
        self.send_response(status)
        if status != 204:
            self.send_header("Content-Type", "text/plain")
            self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def do_POST(self):
        """Webhook receiver."""
        body = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        timestamp = self.headers.get("Webhook-Timestamp", "")
        signature = self.headers.get("Webhook-Signature", "")
        if not timestamp.isdecimal() or not hmac.compare_digest(sign(timestamp, body).encode(), signature.encode()):
            return self.reply(401, "bad signature")
        if abs(time.time() - int(timestamp)) > TOLERANCE:
            return self.reply(401, "too old")
        event = json.loads(body)
        if event["id"] in processed:
            return self.reply(200, "duplicate")
        processed.add(event["id"])
        self.reply(204)

    def do_GET(self):
        """Server-Sent Events stream."""
        if self.path != "/events":
            return self.reply(404, "not found")
        last = self.headers.get("Last-Event-ID", "0")
        after = int(last) if last.isdecimal() else 0
        self.send_response(200)
        self.send_header("Content-Type", "text/event-stream")
        self.send_header("Cache-Control", "no-cache")
        self.send_header("Connection", "close")
        self.end_headers()
        self.wfile.write(b"retry: 3000\n\n")
        for number, kind, data in EVENTS:
            if number > after:
                self.wfile.write(f"id: {number}\nevent: {kind}\ndata: {json.dumps(data)}\n\n".encode())
                self.wfile.flush()
                time.sleep(0.2)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The sender is the file `send.py`:

```python
import hashlib
import hmac
import time
import urllib.error
import urllib.request

SECRET = b"whsec_demo"
URL = "http://127.0.0.1:8765/webhooks"


def deliver(body, signed_body=None, timestamp=None):
    timestamp = str(timestamp or int(time.time()))
    signature = hmac.new(SECRET, f"{timestamp}.".encode() + (signed_body or body), hashlib.sha256).hexdigest()
    request = urllib.request.Request(URL, data=body, headers={
        "Content-Type": "application/json", "Webhook-Timestamp": timestamp, "Webhook-Signature": signature})
    try:
        with urllib.request.urlopen(request, timeout=5) as response:
            return response.status, response.read().decode()
    except urllib.error.HTTPError as error:
        return error.code, error.read().decode()


event = b'{"id": "evt_1", "type": "order.paid", "order": 17}'
print("first     ", deliver(event))
print("repeat    ", deliver(event))
print("tampered  ", deliver(event.replace(b"17", b"99"), signed_body=event))
print("replayed  ", deliver(event, timestamp=int(time.time()) - 3600))
```

The `Server` and `Date` headers are omitted from the outputs. The secret is written in the code only for the sake of the example.

## The model: a doorbell instead of checking the mailbox

You can go down to the mailbox every hour, or ask the courier to ring the doorbell. A **webhook** is that ring: the client gives an address in advance, and on an event the server sends a `POST` to it. But anyone can ring a doorbell, so the courier shows an ID — the **signature**.

```mermaid
sequenceDiagram
  participant S as shop
  participant R as receiver
  S->>R: POST event + signature
  R->>R: check signature and time
  R-->>S: 204
  S->>R: same event again
  R-->>S: 200 duplicate
```

## Delivering a webhook

```bash
python send.py
```

```text
first      (204, '')
repeat     (200, 'duplicate')
tampered   (401, 'bad signature')
replayed   (401, 'too old')
```

Four lines — four checks of the receiver:

1. A **genuine event** is accepted: `204`.
2. A **repeat** is recognised by `id` and not processed again. The answer is successful, otherwise the sender keeps sending.
3. A **changed body** does not match the signature. **HMAC** is a hash computed with a shared secret: without the secret a correct signature cannot be made.
4. An **old message** with a correct signature is rejected: the time is part of the signature, and an intercepted request cannot be sent an hour later.

The signature is computed over the body bytes as they arrived, not over re-serialised JSON. Comparison is done with `hmac.compare_digest`, whose running time does not reveal where the strings differ.

## An event stream

A webhook needs a receiver address. A browser has none — it connects itself and keeps the connection:

```bash
curl -i -N http://127.0.0.1:8765/events
```

```text
HTTP/1.1 200 OK
Content-Type: text/event-stream
Cache-Control: no-cache
Connection: close

retry: 3000

id: 1
event: order.paid
data: {"order": 17}

id: 2
event: order.shipped
data: {"order": 17}

id: 3
event: order.delivered
data: {"order": 17}
```

This is **SSE**: an ordinary HTTP response that does not end at once. An event is `field: value` lines ended by an empty line. `retry` sets the pause before reconnecting in milliseconds. The `-N` flag turns off `curl` buffering. The training server closes the stream after three events; a real one keeps it open.

After a break the browser's `EventSource` reconnects by itself and sends the number of the last event:

```bash
curl -i -N http://127.0.0.1:8765/events -H 'Last-Event-ID: 2'
```

```text
id: 3
event: order.delivered
data: {"order": 17}
```

The server sends only what was missed — for that it has to keep the events.

## When to use what

| Way | Direction | Fits | Does not fit |
|---|---|---|---|
| polling | the client asks | rare checks, simplicity | an instant reaction is needed |
| webhook | server → server | integrations between companies | a receiver behind NAT, a browser |
| SSE | server → client | notifications, progress of an operation | two-way exchange |
| [WebSocket](../../../networks/modules/09-realtime-and-rpc/overview.en.md) | both ways | chat, games | simple notifications |
| message broker | through an intermediary | inside your own system | external clients |

## Try it yourself

<details>
<summary>Restart the server and run send.py again. What does the first line print?</summary>

`first (204, '')`: the list of processed `id`s lived in memory, and the same event is accepted again.

</details>

<details>
<summary>Change SECRET only in send.py.</summary>

All deliveries get `401 bad signature`.

</details>

<details>
<summary>Request /events with Last-Event-ID: 3.</summary>

Only `retry` arrives: there are no missed events.

</details>

## Beginner mistakes

- ❌ A webhook without a signature check → ✅ anyone can declare an order paid.
- ❌ Long processing before answering → ✅ store, answer, process.
- ❌ "An event arrives once" → ✅ deduplication by `id`.
- ❌ Relying only on the webhook → ✅ be able to query the state.

## Summary

- A webhook removes polling.
- The receiver checks the signature, the time and repetition.
- SSE is an event stream over HTTP, resumed with `Last-Event-ID`.
- Duplicates and gaps are possible: design for them.

**Next:** all parts of an API are covered. How to check someone else's design as a whole is in module [14 · Design review and alternatives](../14-design-review/basics.en.md).

## Related materials

- [Real-time exchange and RPC](../../../networks/modules/09-realtime-and-rpc/basics.en.md)

## Sources

- [HTML Standard: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [RFC 2104: HMAC](https://www.rfc-editor.org/rfc/rfc2104.html)
- [Standard Webhooks](https://www.standardwebhooks.com/)
