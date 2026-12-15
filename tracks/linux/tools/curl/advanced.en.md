---
title: "curl: advanced"
lang: en
track: linux
kind: library
doc: advanced
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# curl: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/03-errors-and-exit-codes.sh`](code/examples/03-errors-and-exit-codes.sh), [`examples/04-redirects.sh`](code/examples/04-redirects.sh), [`examples/05-cookies-and-auth.sh`](code/examples/05-cookies-and-auth.sh), [`examples/06-retry-timing-reuse.sh`](code/examples/06-retry-timing-reuse.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## HTTP errors and the exit code

```console
$ curl -s $B/missing; echo "exit $?"
{"error":"not found"}
exit 0
$ curl -sS -f $B/missing; echo "exit $?"
curl: (22) The requested URL returned error: 404
exit 22
$ curl -sS --fail-with-body $B/missing; echo "exit $?"
curl: (22) The requested URL returned error: 404
{"error":"not found"}
exit 22
```

Without `-f` a 404 is a successful transfer of data. `-f` returns code 22 and hides the body, `--fail-with-body` returns the same code and keeps the body.

## Network errors

```console
$ curl -sS http://127.0.0.1:1/; echo "exit $?"
curl: (7) Failed to connect to 127.0.0.1 port 1 after 0 ms: Could not connect to server
exit 7
$ curl -sS http://no-such-host.invalid/; echo "exit $?"
curl: (6) Could not resolve host: no-such-host.invalid
exit 6
$ curl -sS -m 1 $B/slow; echo "exit $?"
curl: (28) Operation timed out after 1001 milliseconds with 0 bytes received
exit 28
```

| Code | Reason |
|---|---|
| 6 | the name did not resolve |
| 7 | could not connect |
| 22 | HTTP 400 and above (with `-f`) |
| 28 | timeout expired |
| 35, 60 | TLS error; the certificate is not trusted |

`--connect-timeout` limits only the connection setup, `-m` (`--max-time`) the whole operation.

## Redirects

```console
$ curl -s -o /dev/null -w "%{http_code} -> %{redirect_url}\n" $B/old
302 -> http://127.0.0.1:8000/new
$ curl -s -L -d x=1 $B/old          # 302: the POST became a GET
{"method": "GET", "path": "/new"}
$ curl -s -L -d x=1 $B/moved307     # 307: method and body are kept
{"method": "POST", "path": "/new", "type": "application/x-www-form-urlencoded", "body": "x=1"}
$ curl -s -L -d x=1 $B/moved303
{"method": "GET", "path": "/new"}
$ curl -s -L -X POST -d x=1 $B/moved303
{"method": "POST", "path": "/new"}
```

After 301, 302 and 303 curl with `-L` turns a POST into a GET, after 307 and 308 it keeps method and body. `-X POST` forces `POST` to be written on the next request too, without a body — so it is harmful with `-L`.

## Cookies and authentication

```console
$ curl -s -c jar.txt $B/login
in
$ grep sid jar.txt
#HttpOnly_127.0.0.1	FALSE	/	FALSE	0	sid	abc123
$ curl -s -b jar.txt $B/me
{"method": "GET", "path": "/me", "cookie": "sid=abc123"}
$ curl -s -u ann:s3cret $B/me
{"method": "GET", "path": "/me", "auth": "Basic YW5uOnMzY3JldA=="}
```

`-c` writes cookies to a file, `-b` sends them. `-u` builds a Basic header — that is base64, not encryption, so HTTPS is required. A token goes like this: `-H "Authorization: Bearer $TOKEN"`. When redirected to another host curl does not carry credentials over.

## Retries

```console
$ # /flaky answers 503, 503, 200 in turn
$ curl -sS -f --retry 3 --retry-delay 1 $B/flaky; echo "exit $?"
curl: (22) The requested URL returned error: 503
ok
exit 0
```

`--retry` repeats on transient errors: timeouts and codes 408, 429, 500, 502, 503, 504 (and 522, 524). The pause between attempts grows unless `--retry-delay` is set; `Retry-After` is honoured.

## Timings

```console
$ curl -s -o /dev/null -w "dns=%{time_namelookup} connect=%{time_connect} ttfb=%{time_starttransfer} total=%{time_total}\n" $B/slow
dns=0.000013 connect=0.000093 ttfb=3.000696 total=3.000740
```

`-w` prints variables after the transfer: `time_namelookup`, `time_connect`, `time_appconnect` (TLS), `time_starttransfer` (first byte), `time_total`. The values are cumulative from the start of the request.

## A reliable call in a script

```bash
curl -sS --fail-with-body \
     --connect-timeout 3 --max-time 10 \
     --retry 3 \
     -H "Authorization: Bearer ${TOKEN:?}" \
     -o response.json \
     "https://api.example.com/items"
```

## Related materials

- [Expert](expert.en.md)
- [09 · Bash scripts](../../modules/09-bash-scripting/overview.en.md)
- [TLS](../../../networks/modules/06-tls/overview.en.md)

## Sources

- [Exit codes](https://curl.se/libcurl/c/libcurl-errors.html)
- [--retry](https://curl.se/docs/manpage.html#--retry)
- [--write-out](https://curl.se/docs/manpage.html#-w)
- [Redirects](https://everything.curl.dev/http/redirects.html)
