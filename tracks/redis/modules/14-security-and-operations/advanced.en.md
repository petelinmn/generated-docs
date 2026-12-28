---
title: "Security and operations: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, aclfile, tls, mtls, configuration, monitoring, hotkeys]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Security and operations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0. The examples change permissions and configuration: only in learning containers.

## Command categories

It is convenient to grant command permissions by categories. `ACL CAT` shows their list, and `ACL CAT category` shows the commands of a category:

```text
> ACL CAT
 1) "keyspace"   2) "read"       3) "write"      4) "set"        5) "sortedset"
 6) "list"       7) "hash"       8) "string"     9) "array"     10) "bitmap"
11) "hyperloglog" 12) "geo"     13) "stream"    14) "pubsub"    15) "admin"
16) "fast"      17) "slow"      18) "blocking"  19) "dangerous" 20) "connection"
21) "transaction" 22) "scripting" 23) "bloom"   24) "cuckoo"    25) "cms"
26) "topk"      27) "tdigest"   28) "search"    29) "timeseries" 30) "json"
```

The Redis 8 categories also include modules: `json`, `search`, `timeseries`, `bloom`, `cuckoo`, `cms`, `topk`, `tdigest`. The `@dangerous` category contains, for example, `slowlog|get`, `bgrewriteaof`, `cluster|*` and the `ACL` commands. By excluding it (`-@dangerous`) you forbid them all at once.

## Keys: read and write separately

The pattern `~app:*` gives both read and write. To separate them there are `%R~` (read only) and `%W~` (write only):

```text
> ACL SETUSER rw on >p %R~ro:* %W~wo:* ~rw:* +@all -@dangerous allchannels
OK
```

A check as this user:

```text
> SET ro:1 x        (error) No permissions to access a key
> GET ro:1          (nil)
> SET wo:1 x        OK
> GET wo:1          (error) No permissions to access a key
> SET rw:1 x        OK
> GET rw:1          "x"
```

In `ro:*` you can read but not write; in `wo:*` you can write but not read. Without key rules (only `+get`) any access to a key is rejected: `GET x` for a user without a `~pattern` gave `No permissions to access a key`.

## Pub/Sub channels

Channel permissions are set by `&pattern`; `allchannels` allows all, `resetchannels` resets:

```text
> ACL SETUSER ps on >p ~* +@all resetchannels &news:*
> PUBLISH news:1 hi       (integer) 0
> PUBLISH other hi        (error) No permissions to access a channel
```

By default (in Redis 8) a new user has no access to channels. More on Pub/Sub in [module 08](../08-pubsub-and-streams/overview.en.md).

## Passwords

A user can have several passwords, which is convenient for rotation:

```text
> ACL SETUSER multi on >p1 >p2 ~* +@read
> ACL SETUSER multi <p1                  remove the password p1
> ACL SETUSER pw resetpass               remove all passwords
```

Instead of a plain password you can give its SHA-256 hash with the prefix `#`: `ACL SETUSER x on #<64 hex characters>`. Redis stores and shows only hashes anyway: for `s3cret` it is `1ec1c26b50d5d3c58d9583181af8076655fe00756bf7285940ba3670f99fcba0`, which matches `SHA-256("s3cret")`. This lets you keep hashes in configuration rather than passwords. If after `resetpass` no password is set and `nopass` is not given, logging in is impossible (the `passwords` list in `ACL GETUSER` is empty). `ACL GENPASS` gives a random password (64 hex characters by default).

## Selectors

A **selector** is a separate set of rules in parentheses: it allows operations that the main set does not. Each selector is an independent pair "commands + keys":

```text
> ACL SETUSER sel on >p (~a:* +get) (~b:* +set)
> ACL GETUSER sel
... commands: "-@all", keys: "",
    selectors: [ [commands "-@all +get", keys "~a:*"],
                 [commands "-@all +set", keys "~b:*"] ]
```

The user `sel` can `GET` only keys `a:*` and `SET` only keys `b:*`, and cannot `SET` a key `a:*`. Without selectors this cannot be expressed: a single rule set would apply `+get +set` to all patterns at once.

## The ACL file: `aclfile`

Users created by commands are not saved by Redis by default: after a restart they disappear. For persistence a file is set:

```text
# users.acl
user default off
user admin on >adminpw ~* &* +@all
user app on >apppw ~app:* +@read +@write +ping
```

The server is started with `aclfile /conf/users.acl`. Then:

```text
> ACL LIST
1) "user admin on sanitize-payload #5fcf82bc... ~* &* +@all"
2) "user app on sanitize-payload #71d3d4e3... ~app:* resetchannels -@all +@read +@write +ping"
3) "user default off sanitize-payload resetchannels -@all"
> ACL SETUSER tmp on >t ~t:* +get
OK
> ACL LOAD
OK                      reread the file: the user tmp is gone
> ACL SETUSER tmp on >t ~t:* +get
> ACL SAVE
OK                      write the current users to the file
```

`ACL LOAD` replaces the current users with the file's contents, so unsaved changes disappear (after `ACL LOAD` the user `tmp` was gone). `ACL SAVE` writes the users to the file (after it a `user tmp ...` line with the password hash appeared in `users.acl`). This lets you manage access while running, without restarting the server.

In this file `default` is disabled. A client without credentials is refused on connect (in redis-py at the handshake: `HELLO must be called with the client already authenticated…`).

## TLS

**TLS** encrypts traffic and confirms the server's identity (and optionally the client's). The server is started with a separate TLS port; the ordinary port can be turned off (`--port 0`):

```text
redis-server --port 0 --tls-port 6380 \
  --tls-cert-file /certs/srv.crt --tls-key-file /certs/srv.key \
  --tls-ca-cert-file /certs/ca.crt --tls-auth-clients no --requirepass tlspass
```

`CONFIG GET port` returned `0` and `tls-port` returned `6380`. Connecting from redis-py:

```python
import redis
t = redis.Redis(host="localhost", port=6391, password="tlspass",
                ssl=True, ssl_ca_certs="tls/ca.crt")
print(t.ping())
```

```text
True
```

Variants and results:

| Connection | Result |
|---|---|
| `ssl=True, ssl_ca_certs="ca.crt"` | `True` |
| `ssl=True` without `ssl_ca_certs` (a CA not in the system store) | `CERTIFICATE_VERIFY_FAILED … self-signed certificate in certificate chain` |
| `ssl=True, ssl_cert_reqs="none"` | `True`, but certificate verification is disabled: not acceptable in production |
| `host="127.0.0.1"` with a certificate whose SAN has `IP:127.0.0.1` | `True` |
| wrong password | `invalid username-password pair or user is disabled` |
| a plain connection without TLS to the TLS port | `redis-cli` returned `I/O error` |

The certificate must contain the address you connect to in the SAN field (`subjectAltName`). Modern Python (3.15 in the test) verifies the chain strictly: the CA certificate must have the `basicConstraints` (`CA:TRUE`) and `keyUsage` (`keyCertSign`) extensions, otherwise the error is `CA cert does not include key usage extension`.

**Mutual authentication** (mTLS): a server with `--tls-auth-clients yes` requires a client certificate:

```python
m = redis.Redis(host="localhost", port=6391, ssl=True, ssl_ca_certs="tls/ca.crt",
                ssl_certfile="tls/cli.crt", ssl_keyfile="tls/cli.key")
print(m.ping())           # True
```

A client without a certificate got `TLSV13_ALERT_CERTIFICATE_REQUIRED`. The `tls-auth-clients-user` parameter lets you map a certificate to an ACL user (`off` by default).

> ⚠️ Verify: the allowed values of `tls-auth-clients-user` and the order of mapping a certificate to an ACL user (per the documentation); only the default value `off` is confirmed here.

The other TLS parameters (`tls-protocols`, `tls-ciphers`, `tls-replication`, `tls-cluster`) are empty or `no` by default; replication and cluster use TLS only if `tls-replication yes` and `tls-cluster yes` are enabled.

## Managing configuration

- `CONFIG GET pattern` reads parameters, `CONFIG SET` changes them on the fly. Some parameters are immutable: `CONFIG SET io-threads 4` answers `can't set immutable config`. A wrong value returns the list of allowed ones.
- `CONFIG REWRITE` writes the current parameters back to the configuration file. Redis appended a `# Generated by CONFIG REWRITE` block with the changed `maxmemory 100mb` and the directory `dir "/data"`; `loadmodule …` lines for the built-in modules also got into the file (they are needed for the modules to load on the next start).
- `enable-debug-command` and `enable-protected-configs` are `no` by default: `DEBUG` and protected parameters are disabled. Enable them only on a test server.
- Do not put secrets (`requirepass`, the TLS key password `tls-key-file-pass`) on the command line: they are visible in the process list. Pass a configuration file with restricted permissions or a platform secret.

## Monitoring

`INFO` is split into sections: `Server`, `Clients`, `Memory`, `Persistence`, `Threads`, `Stats`, `Replication`, `CPU`, `Hotkeys`, `Modules`, `Errorstats`, `Cluster`, `Keyspace`, `Keysizes`. Useful counters:

| Section | Fields |
|---|---|
| `Stats` | `keyspace_hits`, `keyspace_misses` (cache hit ratio), `rejected_connections`, `expired_keys`, `evicted_keys`, `total_connections_received` |
| `Persistence` | `loading`, `rdb_last_save_time`, `rdb_last_bgsave_status`, `aof_enabled` |
| `Replication` | `role`, `connected_slaves`, `master_failover_state` |
| `Clients` | `connected_clients`, `blocked_clients`, `maxclients` (10000) |
| `Threads` | load per I/O thread: `io_thread_0:clients=2,reads=128,writes=116` |
| `Keysizes` | distribution of value sizes: `db0_distrib_strings_sizes:1=1` |
| `Errorstats` | number of errors by type |

`redis-cli --stat` prints a summary once a second, `redis-cli --latency` measures the reply latency (in the test: minimum 0.074, maximum 0.725, average 0.159 ms).

`CLIENT LIST` shows clients: address, name (`CLIENT SETNAME worker-1` sets it), user (`user=admin`), age, last command, memory, I/O thread number. The library sends its name (`lib-name=redis-py lib-ver=8.2.0`). `CLIENT KILL` drops connections.

### `HOTKEYS`: the "hottest" keys

Redis 8.6 added the `HOTKEYS` command for finding the keys that load the CPU and network most. Collection is started first, then the result is read:

```text
> HOTKEYS START METRICS 2 CPU NET COUNT 5
OK
... load: 300 GET hot1, 100 SET hot2 1, one GET cold ...
> HOTKEYS GET
tracking-active              1
sample-ratio                 1
selected-slots               0 16383
total-cpu-time-user-ms       89
total-net-bytes              11928
by-cpu-time-us               hot1 304, hot2 298, cold 2
by-net-bytes                 hot1 8400, hot2 3500, cold 28
> HOTKEYS STOP
> HOTKEYS RESET
```

The metrics are by CPU time (`CPU`, microseconds) and by traffic (`NET`, bytes). Parameters: `COUNT k` (the size of the top, 10 by default), `DURATION` in seconds (0 means until stopped), `SAMPLE ratio` (track keys with probability 1/ratio) and `SLOTS` in a cluster. `STOP` stops collection and the result stays available, `RESET` frees the memory. Unlike `MONITOR`, this is a summary, not a stream of all commands.

## Best practices

- First network isolation, then ACL, then TLS; each layer complements the others.
- Each application gets its own user with minimal categories, key and channel prefixes; the administrator gets a separate one.
- Keep users in an `aclfile`; watch `ACL LOG`.
- Rotate passwords periodically (several passwords per user help do it without downtime).
- Verify the certificate chain and the host name; do not disable verification in production.
- Enable `DEBUG` and protected parameters only in a test environment.
- Watch `keyspace_hits`/`misses`, `evicted_keys`, `rejected_connections`, `used_memory`, latencies.

## Common mistakes

- ❌ Assuming users created with `ACL SETUSER` survive a restart → ✅ `aclfile` and `ACL SAVE`.
- ❌ Expecting `ACL LOAD` to merge the file with the current state → ✅ it replaces it.
- ❌ Disabling certificate verification to make it "work" → ✅ fix the CA and the SAN.
- ❌ Writing passwords into startup arguments → ✅ a configuration file or a platform secret.
- ❌ Giving `@all` to every application → ✅ minimum permissions.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [08 · Pub/Sub and Streams](../08-pubsub-and-streams/overview.en.md); [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- [Kubernetes](../../../kubernetes/overview.en.md): secrets and network policies.

## Sources

- [ACL](https://redis.io/docs/latest/operate/oss_and_stack/management/security/acl/), [TLS](https://redis.io/docs/latest/operate/oss_and_stack/management/security/encryption/)
- [Configuration](https://redis.io/docs/latest/operate/oss_and_stack/management/config/), [`INFO`](https://redis.io/docs/latest/commands/info/), [`CLIENT LIST`](https://redis.io/docs/latest/commands/client-list/)
- [`HOTKEYS`](https://redis.io/docs/latest/commands/hotkeys/)
