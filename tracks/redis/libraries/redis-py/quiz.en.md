---
title: "Quiz: redis-py"
lang: en
track: redis
kind: library
doc: quiz
slug: redis-py
part: 2
tags: [redis-py, redis, python, pipeline, transactions]
status: draft
updated: 2026-12-10
---

# Quiz: redis-py

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Label: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the code print?

```python
r = redis.Redis(host="127.0.0.1")
r.set("k", "v")
print(r.get("k") == "v")
```

- A) `True`
- B) `False`
- C) `DataError`
- D) `None`

<details><summary>Answer</summary>

**B.** Without `decode_responses=True` the client returns `bytes`: `b"v" == "v"` is false.
→ [Basic theory](basics.en.md#bytes-or-strings-decode_responses)

</details>

## 2. 🟢 What does `r.set("lock", "you", nx=True)` return if the key `lock` already exists?

- A) `False`
- B) `None`
- C) `0`
- D) a `ResponseError` exception

<details><summary>Answer</summary>

**B.** `SET ... NX` replies `nil` on failure, and `nil` in redis-py is `None`.
→ [Basic theory](basics.en.md#commands-and-result-types)

</details>

## 3. 🟢 `r.hset("user:1", mapping={"age": 30})`. What does `r.hget("user:1", "age")` return with `decode_responses=True`?

- A) `30`
- B) `'30'`
- C) `30.0`
- D) `b'30'`

<details><summary>Answer</summary>

**B.** Redis stores strings; the number became a string when sent and came back as a string. You need `int(...)`.
→ [Basic theory](basics.en.md#commands-and-result-types)

</details>

## 4. 🟢 Find the bug

```python
r.set("feature:dark-mode", True)
```

<details><summary>Answer</summary>

`DataError`: the client does not send `bool` (nor `None`, `list`, `dict`). Store `"1"`/`"0"` or serialize the value (`json.dumps`).
→ [Basic theory](basics.en.md#errors)

</details>

## 5. 🟢 How should a web application use the client?

- A) Create `redis.Redis(...)` in every request handler
- B) Create one client per process and use it everywhere
- C) Open and close a socket by hand for every command
- D) One client per thread, without a pool

<details><summary>Answer</summary>

**B.** The client has a connection pool inside, and it is thread-safe. A client per request means a new pool and a new TCP connection every time.
→ [Basic theory](basics.en.md#closing-the-client)

</details>

## 6. 🟡 What does the code print? (`c` is the string `"text"`)

```python
pipe = r.pipeline()
pipe.set("c", "text").incr("c").set("d", "after")
try:
    pipe.execute()
except redis.ResponseError:
    pass
print(r.get("d"))
```

- A) `None` — the transaction was rolled back
- B) `after`
- C) `text`
- D) the exception is not caught

<details><summary>Answer</summary>

**B.** Redis runs every command of a `MULTI`/`EXEC` even if one fails; there is no rollback. The client raises the first error only after execution.
→ [Advanced theory](advanced.en.md#pipelines)

</details>

## 7. 🟡 How does `r.pipeline(transaction=False)` differ from `r.pipeline()`?

- A) It doesn't
- B) No `MULTI`/`EXEC`: commands are sent in a batch, but other clients may slip in between them
- C) Commands are sent one at a time
- D) Replies are not returned

<details><summary>Answer</summary>

**B.** Both modes save round trips; by default the commands also run as a transaction.
→ [Advanced theory](advanced.en.md#pipelines)

</details>

## 8. 🟡 What does the object from `register_script` do if the server replies `NOSCRIPT`?

- A) Raises `NoScriptError`
- B) Loads the script and repeats the call
- C) Returns `None`
- D) Runs the script on the client

<details><summary>Answer</summary>

**B.** The call goes through `EVALSHA`; on `NOSCRIPT` (for example, after `SCRIPT FLUSH` or a restart) the script is loaded again.
→ [Advanced theory](advanced.en.md#lua-scripts)

</details>

## 9. 🟡 Why didn't the first `ps.get_message(timeout=1)` after `subscribe` return the published message?

<details><summary>Answer</summary>

The subscription confirmation (`type: 'subscribe'`) comes first. With `ignore_subscribe_messages=True` it is hidden, but the call still returns `None`. Messages are read in a loop or through `listen()`.
→ [Advanced theory](advanced.en.md#pubsub)

</details>

## 10. 🟡 Which errors does `Retry` retry by default? (several correct)

- A) `ConnectionError`
- B) `TimeoutError`
- C) `ResponseError`
- D) `DataError`

<details><summary>Answer</summary>

**A and B.** Only network failures are retried; server and data errors cannot be fixed by a retry.
→ [Advanced theory](advanced.en.md#timeouts-and-retries)

</details>

## 11. 🔴 A client is created as `redis.Redis(host=..., decode_responses=True)` with no other parameters. What is true? (several correct)

- A) RESP3 is used on the wire
- B) `zrange(..., withscores=True)` returns a list of tuples
- C) RESP2 is used on the wire
- D) With `protocol=3` the same call returns a list of lists

<details><summary>Answer</summary>

**A, B and D.** In redis-py 8 the default is RESP3 on the wire, but `legacy_responses=True` keeps the old shape of replies. An explicit `protocol=3` (or `legacy_responses=False`) switches to the new shape.
→ [Expert theory](expert.en.md#resp3-by-default-and-the-shape-of-replies)

</details>

## 12. 🔴 The function in `r.transaction(func, "balance")` sends an email. What can go wrong?

<details><summary>Answer</summary>

On a conflict (`WatchError`) the helper calls the function again, and the email goes out several times. The function should only read and queue commands; side effects come after a successful `transaction()`.
→ [Expert theory](expert.en.md#3-the-transaction-function-runs-more-than-once)

</details>
