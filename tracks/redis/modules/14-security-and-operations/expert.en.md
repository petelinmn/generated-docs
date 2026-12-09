---
title: "Security and operations: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, tls, configuration, monitoring, hotkeys, upgrades, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Security and operations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

All examples were run on Redis 8.12.2 and redis-py 8.2.0.

## Reference

### `ACL SETUSER` rules

| Rule | Meaning |
|---|---|
| `on`, `off` | enable / disable the user |
| `>password`, `<password` | add / remove a password |
| `#hash`, `!hash` | add / remove a password by its SHA-256 hash (64 hex characters) |
| `nopass`, `resetpass` | no password needed / remove all passwords |
| `~pattern` | keys for reading and writing |
| `%R~pattern`, `%W~pattern` | keys for reading only / writing only |
| `allkeys`, `resetkeys` | all keys / reset key patterns |
| `&pattern`, `allchannels`, `resetchannels` | Pub/Sub channels |
| `+command`, `-command`, `+@category`, `-@category` | command permissions |
| `+command|subcommand` | allow a subcommand |
| `(rules)` | a selector |
| `clearselectors` | remove selectors |
| `reset` | reset the user to the initial state |
| `sanitize-payload`, `skip-sanitize-payload` | payload validation for `RESTORE` |

> ⚠️ Verify: the rules `#`, `!`, `+command|subcommand`, `clearselectors`, `reset`, `skip-sanitize-payload`, `allkeys`, `resetkeys` were checked against the documentation but not run (run were `on`, `>`, `<`, `nopass`, `resetpass`, `~`, `%R~`, `%W~`, `&`, `allchannels`, `resetchannels`, `+`, `-`, `+@`, `-@`, `(…)`, `#`).

### `ACL` commands

`ACL LIST`, `USERS`, `GETUSER`, `SETUSER`, `DELUSER`, `WHOAMI`, `CAT`, `GENPASS`, `LOG [n|RESET]`, `DRYRUN`, `LOAD`, `SAVE`.

### Security parameters (defaults on 8.12.2)

| Parameter | Default |
|---|---|
| `bind` | `* -::*` |
| `protected-mode` | `no` (in the `redis:8` image) |
| `requirepass` | empty |
| `aclfile` | empty |
| `acllog-max-len` | `128` |
| `enable-debug-command` | `no` |
| `enable-protected-configs` | `no` |
| `port` / `tls-port` | `6379` / `0` |
| `tls-auth-clients` | `yes` per the documentation; `no` when set explicitly in the example |
| `tls-auth-clients-user` | `off` |
| `tls-replication`, `tls-cluster` | `no` |
| `tls-session-caching` | `yes` |
| `tls-session-cache-size`, `tls-session-cache-timeout` | `20480`, `300` |
| `tls-prefer-server-ciphers` | `no` |
| `maxclients` | `10000` |

> ⚠️ Verify: the default value of `tls-auth-clients` (it was set explicitly in the example).

The full list of TLS parameters returned by the server: `tls-port`, `tls-cert-file`, `tls-key-file`, `tls-key-file-pass`, `tls-ca-cert-file`, `tls-ca-cert-dir`, `tls-client-cert-file`, `tls-client-key-file`, `tls-client-key-file-pass`, `tls-dh-params-file`, `tls-protocols`, `tls-ciphers`, `tls-ciphersuites`, `tls-groups`, `tls-prefer-server-ciphers`, `tls-session-caching`, `tls-session-cache-size`, `tls-session-cache-timeout`, `tls-auth-clients`, `tls-auth-clients-user`, `tls-expected-peer-name`, `tls-replication`, `tls-cluster`.

## Internals

### Password storage

`ACL GETUSER` and `ACL LIST` show only the SHA-256 of a password. The hash of the password `s3cret` is `1ec1c26b50d5d3c58d9583181af8076655fe00756bf7285940ba3670f99fcba0`, and it matches `hashlib.sha256(b"s3cret").hexdigest()`. It is an unsalted hash: it protects against accidentally showing a password, not against dictionary guessing: use long random passwords (`ACL GENPASS`).

### Rule order

Command rules are read from left to right, and a new user starts with `-@all`. So `ACL SETUSER app +@read +@write -@dangerous +set` gives `-@all +@read +@write -@dangerous +set`. After reordering the result is different. Key and channel rules accumulate; `resetkeys`, `resetchannels` and `reset` clear them.

### Selectors

A selector is an independent set "commands + keys + channels". An operation is allowed if the main set **or** at least one selector allows it. The main set of the user `sel` in the example is empty (`-@all`, no keys), and the permissions come from two selectors: `GET a:1` passes, `SET b:1` passes, `SET a:1` and `GET b:1` do not.

### The `ACL LOG` log

Repeated denials of one type are merged into a single entry with a growing `count` (during a series of failed logins the number of entries did not grow, and `count` reached 11). The client is given in the `client-info` field.

### TLS and Python

On connect the client verifies the chain to a trusted CA and that the host name matches the certificate's SAN. Python 3.15 additionally requires the CA certificate to have the `basicConstraints` and `keyUsage` extensions; a self-signed CA without them gives `CA cert does not include key usage extension`.

## Gotchas

### 1. `ACL SETUSER default off` locks the server out

After `default` is disabled, new connections are refused (`NOAUTH Authentication required`), even `redis-cli`, which you try to use to restore access. The already established connection kept working, but when it closed the container had to be restarted. Always create an administrator and check the login before disabling `default`.

### 2. `ACL LOAD` replaces, it does not add

The user `tmp`, created by a command and not saved, disappeared after `ACL LOAD`. For persistence call `ACL SAVE`.

### 3. `CONFIG REWRITE` appends modules

After `CONFIG SET maxmemory 100mb` and `CONFIG REWRITE` the file gained `dir "/data"`, `maxmemory 100mb`, `latency-tracking-info-percentiles 50 99 99.9` and `loadmodule …` lines for the built-in modules. The file became dependent on this image's paths: check it before moving it.

### 4. `@dangerous` includes `ACL`

A user with `-@dangerous` cannot run even `ACL WHOAMI` (`no permissions to run the 'acl|whoami' command`) or `CONFIG GET`, `KEYS`, `FLUSHALL`.

### 5. Key and command permissions are different errors

`GET other` → `No permissions to access a key`; `FLUSHALL` → `User app has no permissions to run the 'flushall' command`. For subcommands the full name is given (`config|get`).

### 6. `%R~` and `%W~`

For `%R~ro:*` the command `GET ro:1` passes and `SET ro:1` does not; for `%W~wo:*` the opposite. A command that needs both read and write requires both.

### 7. No `~pattern`, no access to keys

The user `nk` with `+get` but without key patterns could not run `GET x`.

### 8. Channels are closed by default

`PUBLISH other hi` for a user with `&news:*` returned `No permissions to access a channel`, while `PUBLISH news:1 hi` passed. A new user without `&…` has no access to any channel.

### 9. `AUTH` with a password when none is configured

```text
> AUTH wrong
(error) ERR AUTH <password> called without any password configured for the default user. Are you sure your configuration is correct?
```

### 10. `default` cannot be deleted

`ACL DELUSER default` → `The 'default' user cannot be removed`.

### 11. A non-TLS connection to a TLS port

`redis-cli` without `--tls` on the TLS port got `I/O error`: the server expects a TLS handshake.

### 12. Host name and SAN

A certificate with SAN `DNS:localhost,IP:127.0.0.1` was accepted for both `localhost` and `127.0.0.1`. A certificate without the needed address in its SAN is rejected by the client.

### 13. Dangerous ease: `ssl_cert_reqs="none"`

It disables certificate verification: the connection "works" but there is no protection against spoofing.

### 14. `HOTKEYS RESET` only after stopping

Per the command's help, `RESET` frees memory, and collection must be stopped (`STOP`); results are unavailable after `RESET`.

### 15. `HOTKEYS` counts writes too

In the example `SET hot2` (100 times) took almost as much CPU time (298 µs) as `GET hot1` (300 times, 304 µs): a write is costlier than a read.

## Upgrades and operational procedures

A typical order of upgrading a version with replication ([module 09](../09-replication-and-sentinel/overview.en.md)): upgrade the replicas first, then do a planned switchover (`FAILOVER`), then upgrade the former master. Before that, check configuration compatibility and the RDB/AOF format.

> ⚠️ Verify: the recommended order and the compatibility limits between versions (per the release notes of the needed version); the procedure was not run here.

Backups and recovery are in [module 06](../06-persistence/overview.en.md). To check the state before and after an upgrade, compare `INFO` (`redis_version`, `role`, `master_link_status`), the key count (`DBSIZE`) and `keyspace_hits`/`misses`.

## Trade-offs and alternatives

| Decision | Gain | Cost |
|---|---|---|
| ACL with minimal permissions | limits damage if a password leaks | setting up and maintaining users |
| `aclfile` | users survive a restart | an extra file with access information |
| TLS | encryption and server verification | CPU load, certificate management |
| mTLS | client verification | issuing and rotating client certificates |
| A separate network / firewall | rules out access from outside | does not protect from internal clients |
| `HOTKEYS` instead of `MONITOR` | a summary without a stream of all commands | has to be started by hand and interpreted |

## Interview questions

<details>
<summary>1. What access does a fresh Redis give and how do you close it?</summary>

The `default` user without a password with rights to all keys, channels and commands. You close the network (`bind`, a firewall), create ACL users with minimal permissions, disable or protect `default`, and add TLS.
</details>

<details>
<summary>2. How is the line `~app:* &chan:* +@read -@dangerous` built in ACL?</summary>

A key pattern (read and write), a channel pattern, an allowed command category and a forbidden one. Commands are read left to right: first `-@all`, then the listed rules.
</details>

<details>
<summary>3. How do you check a user's permissions without running a command?</summary>

`ACL DRYRUN user command arguments`: `OK` or the reason for denial.
</details>

<details>
<summary>4. How do a key denial and a command denial differ?</summary>

`No permissions to access a key` means the key does not match the user's patterns; `User … has no permissions to run the '…' command` means the command is not allowed. For subcommands the message has the full name (`config|get`).
</details>

<details>
<summary>5. How are ACL passwords stored?</summary>

As unsalted SHA-256; `ACL GETUSER` shows the hash. A password can also be set directly by its hash with the prefix `#`.
</details>

<details>
<summary>6. What are selectors for?</summary>

To grant several independent pairs "commands + keys": for example, `GET` only of keys `a:*` and `SET` only of keys `b:*`. A single rule set cannot express this.
</details>

<details>
<summary>7. What is the difference between `ACL SAVE` and `ACL LOAD`?</summary>

`ACL SAVE` writes the current users to the `aclfile`, `ACL LOAD` replaces the current users with the file's contents (unsaved changes are lost).
</details>

<details>
<summary>8. Why can't you simply disable the `default` user?</summary>

New connections without credentials will be refused, and without another user with administrator rights you lose control. Create and check an administrator first.
</details>

<details>
<summary>9. What does a Python client need to connect to a TLS server?</summary>

`ssl=True` and `ssl_ca_certs` with the CA certificate; the server certificate must contain the needed name or address in its SAN, and the CA must have the right extensions. For mTLS add `ssl_certfile` and `ssl_keyfile`.
</details>

<details>
<summary>10. What does `tls-auth-clients yes` do?</summary>

The server requires the client to present a certificate signed by a trusted CA. A client without a certificate gets `TLSV13_ALERT_CERTIFICATE_REQUIRED`.
</details>

<details>
<summary>11. How do you find the keys that load the server most?</summary>

`HOTKEYS START METRICS 2 CPU NET`, let the load run, `HOTKEYS GET` (a breakdown by CPU time and network bytes), then `STOP` and `RESET`. For analyzing commands there are also `SLOWLOG` and `INFO commandstats`.
</details>

<details>
<summary>12. Why should a password not be passed in startup arguments?</summary>

Arguments are visible in the process list and in the shell history. Use a configuration file with restricted permissions or a platform secret.
</details>

<details>
<summary>13. What does `ACL LOG` show?</summary>

Denials: the reason (`command`, `key`, `channel`, `auth`), the object, the user, the repeat count and client information. Failed logins get here too.
</details>

## Cheat sheet

```text
ACL SETUSER name on >pw ~prefix:* &chan:* +@read +@write -@dangerous
ACL GETUSER name · ACL LIST · ACL DRYRUN name CMD args · ACL LOG [n|RESET]
ACL SAVE · ACL LOAD · ACL GENPASS · ACL DELUSER name
redis-server --tls-port 6380 --port 0 --tls-cert-file … --tls-key-file … --tls-ca-cert-file …
CONFIG GET/SET/REWRITE · INFO [section] · CLIENT LIST/SETNAME/KILL
HOTKEYS START METRICS 2 CPU NET COUNT 5 · HOTKEYS GET · HOTKEYS STOP · HOTKEYS RESET
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [06 · Persistence](../06-persistence/overview.en.md); [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [15 · Internals](../15-internals/overview.en.md).

## Sources

- [ACL](https://redis.io/docs/latest/operate/oss_and_stack/management/security/acl/), [Security](https://redis.io/docs/latest/operate/oss_and_stack/management/security/), [TLS](https://redis.io/docs/latest/operate/oss_and_stack/management/security/encryption/)
- [`ACL SETUSER`](https://redis.io/docs/latest/commands/acl-setuser/), [`HOTKEYS`](https://redis.io/docs/latest/commands/hotkeys/), [`CONFIG REWRITE`](https://redis.io/docs/latest/commands/config-rewrite/)
