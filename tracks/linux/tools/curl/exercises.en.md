---
title: "Exercises: curl"
lang: en
track: linux
kind: library
doc: exercises
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Exercises: curl

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

> The solutions as runnable scripts: [`code/solutions/`](code/solutions/). Each prints `OK` for every check that holds.

## 1. 🟢 Send JSON

**Task:** send `{"name":"ann"}` to `$B/u` with the right `Content-Type`.

**Expected result:** the answer contains `"type": "application/json"`.

<details><summary>Hint</summary>

One option replaces two headers.

</details>

<details><summary>Solution</summary>

```console
$ curl -s --json "{\"name\":\"ann\"}" $B/u
{"method": "POST", "path": "/u", "type": "application/json", "body": "{\"name\":\"ann\"}"}
```

</details>

## 2. 🟡 A script that notices errors

**Task:** request a missing path so that you get both the error body and a non-zero exit code.

**Expected result:** `exit 22` and the JSON with the error.

<details><summary>Hint</summary>

`-sS` and the long option about failing.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 A session with a cookie

**Task:** log in via `$B/login` and send the next request with the received cookie.

**Expected result:** the server sees `sid=abc123`.

<details><summary>Hint</summary>

`-c` and `-b`.

</details>

<details><summary>Solution</summary>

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

</details>

## 4. 🔴 Measure the stages

**Task:** print the name resolution, connection, first byte and total times for `$B/slow`.

**Expected result:** almost all the time is waiting for the first byte.

<details><summary>Hint</summary>

`-o /dev/null` and `-w`.

</details>

<details><summary>Solution</summary>

```console
$ curl -s -o /dev/null -w "dns=%{time_namelookup} connect=%{time_connect} ttfb=%{time_starttransfer} total=%{time_total}\n" $B/slow
dns=0.000013 connect=0.000093 ttfb=3.000696 total=3.000740
```

</details>
