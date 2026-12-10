---
title: "Quiz: redis-cli"
lang: en
track: redis
kind: library
doc: quiz
slug: redis-cli
part: 2
tags: [redis-cli, redis, scan, bigkeys, acl]
status: draft
updated: 2026-12-10
---

# Quiz: redis-cli

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Label: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the script print?

```bash
n=$(redis-cli INCR visits)
echo "[$n]"
```

The key `visits` did not exist before.

- A) `[(integer) 1]`
- B) `[1]`
- C) `["1"]`
- D) `[OK]`

<details><summary>Answer</summary>

**B.** Inside `$(...)` stdout is a pipe, not a terminal, so the output is raw: just the value. The client prints `(integer) 1` only in a terminal or with `--no-raw`.
→ [Basic theory](basics.en.md#formatted-and-raw-output)

</details>

## 2. 🟢 A script with `set -e` runs `redis-cli INCR langs`, where `langs` is a list. What happens?

- A) The script stops: the exit code is non-zero
- B) The script continues: the error is printed, but the exit code is 0
- C) `redis-cli` turns the list into a number
- D) The client hangs waiting

<details><summary>Answer</summary>

**B.** Without `-e` a server error (`WRONGTYPE`) is printed, but the exit code is 0. With `redis-cli -e` the code is 1, and `set -e` stops the script.
→ [Basic theory](basics.en.md#errors-and-the-exit-code)

</details>

## 3. 🟢 How do you read a key from database 1 with a single command? (several correct)

- A) `redis-cli -n 1 GET k`
- B) `redis-cli -u redis://127.0.0.1:6379/1 GET k`
- C) `redis-cli -p 1 GET k`
- D) `redis-cli SELECT 1 GET k`

<details><summary>Answer</summary>

**A and B.** `-n` sets the database number; in a URI it comes after the slash. `-p` is the port, and `SELECT 1 GET k` is a single `SELECT` command with extra arguments, which is an error.
→ [Basic theory](basics.en.md#connecting-host-port-database)

</details>

## 4. 🟢 How do you store the contents of `app.json` in Redis?

- A) `redis-cli SET config app.json`
- B) `redis-cli -x SET config < app.json`
- C) `redis-cli --pipe SET config < app.json`
- D) `redis-cli SET config --file app.json`

<details><summary>Answer</summary>

**B.** `-x` appends stdin as the last argument. In option A the value becomes the string `app.json`. `--pipe` expects a stream of commands in the RESP protocol, not a value.
→ [Basic theory](basics.en.md#arguments-with-spaces-and-values-from-stdin)

</details>

## 5. 🟢 In raw mode `GET` printed an empty line. What does that mean?

- A) The key does not exist
- B) The value is an empty string
- C) Either A or B: raw mode cannot tell them apart
- D) A connection error

<details><summary>Answer</summary>

**C.** Raw output prints both `nil` and an empty string as an empty line. `--no-raw` (`(nil)` versus `""`) or `EXISTS` tells them apart.
→ [Basic theory](basics.en.md#formatted-and-raw-output)

</details>

## 6. 🟡 Why do you use `redis-cli --scan --pattern 'user:*'` instead of `KEYS user:*` on a production server?

- A) `--scan` returns keys in sorted order
- B) `KEYS` blocks the server while it walks all keys, `--scan` goes in short steps
- C) `KEYS` does not support patterns
- D) `--scan` guarantees every key appears exactly once

<details><summary>Answer</summary>

**B.** `KEYS` is one long call; `--scan` is many `SCAN` calls, between which the server serves others. The order is undefined (A), `KEYS` does support patterns (C), and `SCAN` allows duplicates (D).
→ [Advanced theory](advanced.en.md#finding-keys-without-blocking---scan)

</details>

## 7. 🟡 `--bigkeys` named `user:2` with 2 fields the biggest hash, while `--memkeys` named `user:1`. Why do the results differ?

- A) One of the modes is wrong
- B) `--bigkeys` measures the element count, `--memkeys` the memory used
- C) The data changed between runs
- D) `--memkeys` only counts strings

<details><summary>Answer</summary>

**B.** Both hashes have 2 fields, and `--bigkeys` showed the first one found; by memory `user:1` (59 bytes) is bigger than `user:2` (56 bytes). To find heavy keys you need memory — `--memkeys` or `--keystats`.
→ [Advanced theory](advanced.en.md#the-biggest-keys)

</details>

## 8. 🟡 Find the bug

```bash
redis-cli --eval incr.lua hits:today,5,60
```

<details><summary>Answer</summary>

Keys and arguments are separated by a comma **as a separate argument**: `hits:today , 5 60`. Here the whole string `hits:today,5,60` became one key name, and `ARGV` is empty.
→ [Advanced theory](advanced.en.md#lua-scripts-from-a-file---eval)

</details>

## 9. 🟡 What is true about `MONITOR`? (several correct)

- A) It shows every command the server receives, with the client address
- B) It does not affect performance
- C) Its output shows values, personal data included
- D) It is kept on permanently for auditing

<details><summary>Answer</summary>

**A and C.** `MONITOR` noticeably lowers throughput (not B) and is meant for short debugging sessions, not permanent auditing (not D).
→ [Advanced theory](advanced.en.md#every-server-command-monitor)

</details>

## 10. 🟡 Why `--pipe` if you can run `redis-cli SET` in a loop?

<details><summary>Answer</summary>

A loop pays for every command with a process start, a connection and a full network round trip. `--pipe` sends the whole stream of RESP commands over one connection without waiting for replies and checks the reply and error counts at the end — orders of magnitude faster.
→ [Advanced theory](advanced.en.md#mass-insertion---pipe)

</details>

## 11. 🔴 What does the script print? The `default` user has no password, `reporter` has the password `s3cret`.

```bash
REDISCLI_AUTH=bad redis-cli -e --user reporter ACL WHOAMI; echo "rc=$?"
```

- A) A `WRONGPASS` error and `rc=1`
- B) A `WRONGPASS` error, then `default` and `rc=0`
- C) `reporter` and `rc=0`
- D) Only `rc=1`

<details><summary>Answer</summary>

**B.** An `AUTH` error does not stop the client: the command runs on the same connection as `default`, and even `-e` does not make the code non-zero — authentication failed, not the command.
→ [Expert theory](expert.en.md#1-a-wrong-password-does-not-stop-the-command)

</details>

## 12. 🔴 `redis-cli --scan --pattern 'tmp:*' | xargs redis-cli DEL` deleted the key `key`, which does not match the pattern. How?

<details><summary>Answer</summary>

There was a key `tmp:my key` with a space. `xargs` split it into `tmp:my` and `key` and passed both words to `DEL`. For arbitrary names, delete with a script on the server or with a client library.
→ [Expert theory](expert.en.md#2-xargs-deletes-the-wrong-keys)

</details>
