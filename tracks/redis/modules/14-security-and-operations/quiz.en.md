---
title: "Quiz: security and operations"
lang: en
track: redis
kind: module
doc: quiz
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, tls, monitoring, hotkeys]
status: draft
updated: 2026-12-09
---

# Quiz: security and operations

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the `default` user allowed to do on a fresh `redis:8` server?

- A) Read only
- B) Everything: no password needed, all keys, channels and commands are available
- C) Nothing until a password is set
- D) Only `INFO` and `PING`

<details><summary>Answer</summary>

**B.** `ACL LIST` shows `user default on nopass … ~* &* +@all`. That is why the server must not be exposed without extra protection.
→ [Basic theory](basics.en.md#what-is-open-by-default)

</details>

## 2. 🟢 What does `~app:*` mean in a user's rules?

- A) Channels `app:*` are allowed
- B) Keys matching the pattern `app:*` are allowed
- C) Keys `app:*` are forbidden
- D) Commands starting with `app` are allowed

<details><summary>Answer</summary>

**B.** `~` is a key pattern, `&` is a channel pattern, `+`/`-` are commands and their categories.
→ [Basic theory](basics.en.md#acl-users)

</details>

## 3. 🟢 The user `app` ran `GET other` and got `No permissions to access a key`. What does it mean?

- A) The `GET` command is forbidden
- B) The key `other` does not match the user's key patterns
- C) The password is wrong
- D) The server is overloaded

<details><summary>Answer</summary>

**B.** If the command were forbidden, the text would be `User app has no permissions to run the 'get' command`.
→ [Basic theory](basics.en.md#what-happens-when-permissions-are-missing)

</details>

## 4. 🟢 How do you check whether a command is allowed for a user without running it?

- A) `ACL LOG`
- B) `ACL DRYRUN user command arguments`
- C) `ACL WHOAMI`
- D) `ACL CAT`

<details><summary>Answer</summary>

**B.** The command answers `OK` or the reason for denial and changes nothing.
→ [Basic theory](basics.en.md#checking-permissions-without-executing)

</details>

## 5. 🟡 What does the rule `%R~ro:*` do?

- A) Allows reading and writing keys `ro:*`
- B) Allows only reading keys `ro:*`
- C) Forbids reading keys `ro:*`
- D) Allows channels `ro:*`

<details><summary>Answer</summary>

**B.** `SET ro:1` is rejected, `GET ro:1` passes. `%W~` is write-only.
→ [Advanced theory](advanced.en.md#keys-read-and-write-separately)

</details>

## 6. 🟡 You created a user with `ACL SETUSER` but did not save. What happens after `ACL LOAD`?

- A) The user stays, the file is added to the current ones
- B) The user disappears: the current users are replaced by the file's contents
- C) The server restarts
- D) The file is overwritten

<details><summary>Answer</summary>

**B.** `ACL LOAD` replaces the users with the contents of `aclfile`. To keep them you need `ACL SAVE`.
→ [Advanced theory](advanced.en.md#the-acl-file-aclfile)

</details>

## 7. 🟡 A Python client cannot connect to a TLS server: `self-signed certificate in certificate chain`. What should you fix?

- A) Disable TLS on the server
- B) Pass `ssl_ca_certs` with the certificate of the CA that signed the server certificate
- C) Increase `maxclients`
- D) Set `protected-mode yes`

<details><summary>Answer</summary>

**B.** The client verifies the chain to a trusted CA; your own CA must be given explicitly. Disabling verification (`ssl_cert_reqs="none"`) in production is not acceptable.
→ [Advanced theory](advanced.en.md#tls)

</details>

## 8. 🟡 How does a selector differ from a user's ordinary rules?

- A) It is a user name pattern
- B) It is an independent set "commands + keys" that grants additional permissions
- C) It is a way to encrypt a password
- D) It is a read-only mode

<details><summary>Answer</summary>

**B.** In the example `(~a:* +get) (~b:* +set)` the user reads only `a:*` and writes only `b:*`.
→ [Advanced theory](advanced.en.md#selectors)

</details>

## 9. 🟡 Which Redis 8.6+ command shows the keys that consume the most CPU and network?

- A) `MONITOR`
- B) `HOTKEYS`
- C) `SLOWLOG`
- D) `DEBUG HOTKEYS`

<details><summary>Answer</summary>

**B.** `HOTKEYS START METRICS 2 CPU NET`, then `HOTKEYS GET`; `MONITOR` prints a stream of all commands and slows the server down.
→ [Advanced theory](advanced.en.md#hotkeys-the-hottest-keys)

</details>

## 10. 🔴 You ran `ACL SETUSER default off` without checking for another administrator. What happens?

- A) Nothing: existing connections are closed
- B) New connections without credentials are refused; you lose control if there is no other administrator
- C) The server stops
- D) All keys are deleted

<details><summary>Answer</summary>

**B.** New connections (even `redis-cli`) got `NOAUTH Authentication required`. An established connection keeps working until it closes.
→ [Expert theory](expert.en.md#1-acl-setuser-default-off-locks-the-server-out)

</details>

## 11. 🔴 A user with `-@dangerous` could not run `ACL WHOAMI`. Why?

- A) It is a Redis bug
- B) The `@dangerous` category includes the `ACL` commands
- C) `ACL WHOAMI` requires TLS
- D) `+@all` is needed

<details><summary>Answer</summary>

**B.** The message: `User app has no permissions to run the 'acl|whoami' command`.
→ [Expert theory](expert.en.md#4-dangerous-includes-acl)

</details>

## 12. 🔴 After a series of failed logins `ACL LOG` has one entry with `count` 11 instead of eleven entries. Why?

- A) The log is limited to one entry
- B) Repeated denials of one type are merged into a single entry
- C) The other entries were deleted
- D) `count` is the entry number

<details><summary>Answer</summary>

**B.** Identical denials are merged and the `count` counter grows.
→ [Expert theory](expert.en.md#the-acl-log-log)

</details>
