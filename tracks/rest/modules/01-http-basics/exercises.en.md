---
title: "Exercises: 01 · HTTP for APIs"
lang: en
track: rest
kind: module
doc: exercises
slug: 01-http-basics
part: 1
tags: [rest, http, http-methods, status-codes, headers, curl]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 01 · HTTP for APIs

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve it yourself before opening the hints. All exercises run on the server from [basics](basics.en.md).

## 1. 🟢 Read the exchange

**Task:** request the non-existent product `99` and write down the method, path, code and body type from the output.

<details><summary>Hint</summary>

The `-v` flag.

</details>

<details><summary>Solution</summary>

```bash
curl -v http://127.0.0.1:8765/products/99
```

Method `GET`, path `/products/99`, code `404`, type `application/json`.

</details>

## 2. 🟡 Support HEAD

**Task:** add `HEAD` to the server: the same headers as for `GET`, but no body.

**Expected result:**

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 41
```

<details><summary>Hint</summary>

`self.command` holds the method. The body must not be written to `wfile`.

</details>

<details><summary>Solution</summary>

```python
    # in send_json, replace the last line with:
        if self.command != "HEAD":
            self.wfile.write(data)

    # add to Handler:
    do_HEAD = do_GET
```

`Content-Length` remains the length of the body `GET` would return.

</details>

## 3. 🟡 405 instead of 501

**Task:** for `PATCH` to an existing product return `405` with the `Allow` header, and for a non-existent one `404`.

<details><summary>Hint</summary>

A `do_PATCH` is needed. The request body still has to be read.

</details>

<details><summary>Solution</summary>

```python
    def do_PATCH(self):
        self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.product_id() not in products:
            return self.send_json(404, {"error": "not found"})
        self.send_json(405, {"error": "method not allowed"}, [("Allow", "GET, DELETE")])
```

An unread body would stay in the connection and break the parsing of the next request. If `HEAD` from exercise 2 has been added, it is listed in `Allow` too.

</details>
