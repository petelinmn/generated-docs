---
title: "curl: basics"
lang: en
track: linux
kind: library
doc: basics
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# curl: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/01-basics.sh`](code/examples/01-basics.sh), [`examples/02-send-data.sh`](code/examples/02-send-data.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

The examples were run with curl 8.18.0. `$B` is a training server `http://127.0.0.1:8000` that returns the received request as JSON.

## Request and response

```console
$ curl -s $B/hello
{"method": "GET", "path": "/hello"}
$ curl -i -s $B/hello
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.14.4
Date: Mon, 14 Dec 2026 19:11:20 GMT
Content-Length: 36

{"method": "GET", "path": "/hello"}
```

| Option | What it does |
|---|---|
| `-i` | show response headers along with the body |
| `-I` | send HEAD — headers only |
| `-v` | detailed trace of the exchange |
| `-s`, `-S` | hide progress; but keep error messages |
| `-o file`, `-O` | save to a file; under the name from the URL |
| `-H "Name: value"` | add or replace a header |

## What really happens

```console
$ curl -v -s -o /dev/null $B/hello
*   Trying 127.0.0.1:8000...
* Established connection to 127.0.0.1 (127.0.0.1 port 8000) from 127.0.0.1 port 43988
* using HTTP/1.x
> GET /hello HTTP/1.1
> Host: 127.0.0.1:8000
> User-Agent: curl/8.18.0
> Accept: */*
>
* Request completely sent off
< HTTP/1.1 200 OK
< Server: BaseHTTP/0.6 Python/3.14.4
< Date: Mon, 14 Dec 2026 19:11:20 GMT
< Content-Length: 36
<
{ [36 bytes data]
* Connection #0 to host 127.0.0.1:8000 left intact
```

`>` is sent, `<` is received, `*` are curl's own notes.

## Sending data

```console
$ curl -s -d "name=ann&age=30" $B/u
{"method": "POST", "path": "/u", "type": "application/x-www-form-urlencoded", "body": "name=ann&age=30"}
$ curl -s --json "{\"name\":\"ann\"}" $B/u
{"method": "POST", "path": "/u", "type": "application/json", "body": "{\"name\":\"ann\"}"}
$ curl -s -G --data-urlencode "q=a b&c" $B/search
{"method": "GET", "path": "/search?q=a+b%26c"}
$ curl -s -X DELETE $B/u/1
{"method": "DELETE", "path": "/u/1"}
```

- `-d` sends the body as a form and makes the method POST.
- `--json` sets `Content-Type` and `Accept` to `application/json`.
- `-G` moves the data of `-d` into the query string.
- `--data-urlencode` encodes spaces and `&` for you.
- `-X` changes only the method name; GET and POST do not need it.

## Common mistakes

- ❌ A URL with `&` or `?` without quotes → the shell cuts the command. ✅ `curl "http://host/a?x=1&y=2"`.
- ❌ `-k` “to make it work” → certificate verification is off. ✅ point to your CA: `--cacert ca.pem`.
- ❌ A password on the command line is visible in history and the process list. ✅ `-n` with a `.netrc` file, or `-K file`.

## Related materials

- [Advanced](advanced.en.md)
- [10 · Networking](../../modules/10-networking/overview.en.md)
- [HTTP](../../../networks/modules/05-http/overview.en.md)

## Sources

- [curl man page](https://curl.se/docs/manpage.html)
- [Everything curl: HTTP](https://everything.curl.dev/http/index.html)
