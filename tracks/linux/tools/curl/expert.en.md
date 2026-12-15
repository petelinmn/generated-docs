---
title: "curl: expert"
lang: en
track: linux
kind: library
doc: expert
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# curl: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/02-send-data.sh`](code/examples/02-send-data.sh), [`examples/04-redirects.sh`](code/examples/04-redirects.sh), [`examples/06-retry-timing-reuse.sh`](code/examples/06-retry-timing-reuse.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## Under the hood

For every URL curl resolves the name, opens a TCP connection (or QUIC), performs TLS and talks the chosen protocol. Within **one invocation** connections are reused:

```console
$ curl -s -o /dev/null -o /dev/null -w "%{num_connects}\n" $B/a $B/b
1
0
```

The second request opened no new connection. Separate `curl` runs in a loop pay for TCP and TLS every time. The HTTP version is negotiated during TLS via ALPN: over HTTPS curl normally uses HTTP/2, over plain `http://` HTTP/1.1. `--http3` is available only if curl was built with HTTP/3 support (see `curl -V`).

## Reference

### Request

| Option | Effect |
|---|---|
| `-X` | method name |
| `-H`; `-H "Name:"`; `-H "Name;"` | add; remove; send empty |
| `-A`, `-e` | User-Agent, Referer |
| `-d`, `--data-raw`, `--data-binary`, `--data-urlencode` | body; `--data-raw` does not read `@` as a file |
| `--json` | JSON body and headers |
| `-F "field=@file"` | multipart |
| `--form-string` | a field without interpreting `@` and `<` |
| `-T` | upload a file (PUT) |
| `-G` | data into the query string |
| `--variable`, `--expand-data` | variable substitution (8.3+) |

### Response and output

| Option | Effect |
|---|---|
| `-o`, `-O`, `-J`, `--output-dir` | where to save; `-J` takes the name from a header |
| `-D file` | headers to a file |
| `-w` | information format; `%{json}` — everything as JSON |
| `--compressed` | ask for compression and decompress |
| `-C -` | resume a download |

### Connection

| Option | Effect |
|---|---|
| `--resolve host:port:addr` | substitute the address without editing `/etc/hosts`; `Host` and SNI are kept |
| `--connect-to` | connect to another host and port |
| `--unix-socket` | HTTP over a unix socket (Docker API) |
| `-x` | proxy; `HTTPS_PROXY`, `NO_PROXY` are honoured |
| `--cacert`, `--cert`, `--key` | own CA and client certificate |
| `--tlsv1.3`, `--pinnedpubkey` | minimum TLS version, key pinning |
| `-Z`, `--parallel-max` | parallel transfers |
| `--limit-rate`, `--rate` | transfer speed; request frequency |
| `-K file` | options from a file; `~/.curlrc` is read automatically, `-q` disables it |

### Several URLs and patterns

```console
$ curl -s "$B/item/[1-3]" | jq -r .path
/item/1
/item/2
/item/3
$ curl -s "$B/{x,y}" | jq -r .path
/x
/y
$ curl -s -g "$B/a[1]" | jq -r .path
/a[1]
```

## Gotchas

### -d @file removes newlines

```console
$ printf 'line1\nline2\n' > data.txt
$ curl -s -d @data.txt $B/u
{"method": "POST", "path": "/u", "type": "application/x-www-form-urlencoded", "body": "line1line2"}
$ curl -s --data-binary @data.txt $B/u
{"method": "POST", "path": "/u", "type": "application/x-www-form-urlencoded", "body": "line1\nline2\n"}
$ curl -s -T data.txt $B/files/
{"method": "PUT", "path": "/files/data.txt", "body": "line1\nline2\n"}
```

When reading from a file `-d` strips newlines and carriage returns. For exact transfer use `--data-binary` (or `--json @file`).

### -X POST together with -L

After 303 curl should switch to GET, but `-X POST` keeps the method name while the body is no longer sent — see [Advanced](advanced.en.md).

### Retries and output to stdout

```console
$ curl -s -w "%{http_code} retries=%{num_retries}\n" --retry 1 --retry-delay 1 $B/flaky
busy
busy
503 retries=1
```

The body of every failed attempt ended up in the output: stdout cannot be “rewound”. With `-o file` the file is truncated before a retry. Add `-f` so that error bodies are not printed.

### Square and curly brackets

curl itself expands `[1-3]` and `{a,b}` in a URL. If the brackets are part of the address (for example `a[0]=1` in parameters), you need `-g` (`--globoff`).

### -d changes Content-Type

`-d` always declares a form. If the server expects JSON, use `--json` or set `-H "Content-Type: application/json"`.

### Progress in a pipe

Without `-s` the progress meter is written to stderr when stdout is redirected. `-sS` removes it but keeps errors.

## Trade-offs and alternatives

| Tool | Strength | Price |
|---|---|---|
| curl | available everywhere, every protocol detail | wordy options |
| wget | recursive download, resume | poorly suited for APIs |
| HTTPie, xh | short syntax and colours | must be installed |
| A client in code (libcurl, HttpClient, requests) | logic and a connection pool | a program instead of one line |

## Interview questions

**1. Why does a script with curl “succeed” although the server answers 500?**

<details><summary>Answer</summary>

The exit code reflects the transfer, not the HTTP status. You need `-f` or `--fail-with-body`, or a check of `%{http_code}`.

</details>

**2. How do you find the stage where a request is slow?**

<details><summary>Answer</summary>

`-w` with `time_namelookup`, `time_connect`, `time_appconnect`, `time_starttransfer`, `time_total`; differences between neighbours give the stage durations.

</details>

**3. How does -d differ from --data-binary?**

<details><summary>Answer</summary>

When reading a file `-d` removes newlines, `--data-binary` sends the bytes as they are.

</details>

**4. How do you test a new server before switching DNS?**

<details><summary>Answer</summary>

`--resolve example.com:443:203.0.113.10` or `--connect-to`: the name, SNI and certificate verification stay real.

</details>

**5. Why is -k dangerous?**

<details><summary>Answer</summary>

It turns certificate verification off, that is, the protection against a fake server. Encryption remains, but you do not know with whom.

</details>

**6. Which requests can be repeated safely?**

<details><summary>Answer</summary>

Idempotent ones. Repeating a POST after a timeout can create a duplicate because the server may have executed it already.

</details>

**7. Why are 100 curl calls slower than one with 100 URLs?**

<details><summary>Answer</summary>

Every run opens TCP and TLS again; within one run the connection is reused.

</details>

**8. Trick: what does `curl -I -X POST url` send?**

<details><summary>Answer</summary>

A request with the POST method, but curl behaves as for HEAD and does not read the body. For the headers of a POST response prefer `-D - -o /dev/null`.

</details>

**9. How do you pass a secret without showing it in `ps`?**

<details><summary>Answer</summary>

Through a file: `-K`, `-n` with `.netrc`, `-H @file`, or `--variable` reading from an environment variable.

</details>

**10. What does -s do and why is -S added to it?**

<details><summary>Answer</summary>

`-s` hides both progress and errors; `-S` brings error messages back.

</details>

## Cheat sheet

```bash
curl -sS --fail-with-body "$URL"                          # scripts
curl -sv -o /dev/null "$URL"                              # what is really sent
curl -s -o /dev/null -w '%{http_code} %{time_total}\n' "$URL"
curl --resolve host:443:10.0.0.5 https://host/            # bypass DNS
curl --unix-socket /var/run/docker.sock http://localhost/version
```

## Related materials

- [Quiz](quiz.en.md)
- [nginx: expert](../nginx/expert.en.md)
- [HTTP/2 and HTTP/3](../../../networks/modules/07-http2-http3/overview.en.md)

## Sources

- [curl man page](https://curl.se/docs/manpage.html)
- [Everything curl: connection reuse](https://everything.curl.dev/transfers/conn/reuse.html)
- [TLS certificate verification](https://curl.se/docs/sslcerts.html)
