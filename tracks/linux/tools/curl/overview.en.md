---
title: "curl"
lang: en
track: linux
kind: library
doc: overview
slug: curl
part: 1
levels: [1, 2, 3, 4, 5]
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# curl

🌐 [Русский](overview.ru.md) · **English**

> Tool: curl is a command-line HTTP client for checking APIs, scripting and debugging.

## In a nutshell

**curl** transfers data by URL: most often over HTTP and HTTPS, but also FTP, SCP, SMTP and other protocols. It is present in almost every system and container, which makes it the first tool for finding out what a server really answers. Behind it is the libcurl library used by many languages and programs.

## Key ideas

- The response body goes to stdout, service messages to stderr.
- **Exit code 0 does not mean HTTP success:** for that you need `-f` or `--fail-with-body`.
- `-v` shows what was sent and received.
- `-d` and `--json` turn a request into a POST.
- Redirects are not followed without `-L`.
- Set timeouts in scripts: by default curl can wait for a very long time.

## Minimal example

```console
$ curl -sS --fail-with-body $B/missing; echo "exit $?"
curl: (22) The requested URL returned error: 404
{"error":"not found"}
exit 22
```

`$B` is the address of the training server.

## When to use and when not

| Task | Tool |
|---|---|
| Check an API, headers, TLS | curl |
| Download a file or mirror a site recursively | wget |
| Parse JSON from a response | curl and [jq](../jq/overview.en.md) |
| Shared request collections for a team | Bruno, Postman |
| Load testing | k6, wrk |

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | GET and POST, headers, JSON, saving to a file, `-v` |
| [2. Advanced](advanced.en.md) | error codes, redirects, cookies, retries, timeouts, timings |
| [3. Expert](expert.en.md) | reference, connections and TLS, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | a teaching echo server and scenarios: GET and `-v`, sending data, error codes, redirects, cookies and auth, retries, timings and globbing; [exercise solutions](code/solutions/) |
| 6. Tests | not generated yet — `/learn linux curl level 6` |

## Related materials

- The protocol: [HTTP](../../../networks/modules/05-http/overview.en.md), [TLS](../../../networks/modules/06-tls/overview.en.md)
- Networking in Linux: [10 · Networking](../../modules/10-networking/overview.en.md)
- Parsing the response: [jq](../jq/overview.en.md)
- Testing a web server: [nginx](../nginx/overview.en.md)
