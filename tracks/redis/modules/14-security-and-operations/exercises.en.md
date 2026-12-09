---
title: "Exercises: security and operations"
lang: en
track: redis
kind: module
doc: exercises
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, tls, aclfile]
status: draft
updated: 2026-12-09
---

# Exercises: security and operations

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run on `redis:8` from the [track overview](../../overview.en.md). Change permissions only in the learning container and do not disable `default` without a spare administrator. Try on your own first; hints and solutions are under spoilers.

Common setup (the administrator is the `default` user of the learning container):

```python
import redis
r = redis.Redis(decode_responses=True, protocol=2)
def ex(cl, *cmd):
    try:
        return cl.execute_command(*cmd)
    except redis.ResponseError as e:
        return f"ERR {e}"
```

## 1. A user with minimal permissions

Create the user `app` with the password `s3cret`, access to keys `app:*`, read and write commands without dangerous ones, and allow `SET` separately. Check `SET app:1`, `GET app:1`, `GET other`, `FLUSHALL`.

<details><summary>Hint</summary>

`ACL SETUSER app on >s3cret ~app:* +@read +@write -@dangerous +set`, a separate client with `username`/`password`. See [ACL users](basics.en.md#acl-users).

</details>

<details><summary>Solution</summary>

```python
print(ex(r, "ACL", "SETUSER", "app", "on", ">s3cret", "~app:*",
         "+@read", "+@write", "-@dangerous", "+set"))
app = redis.Redis(decode_responses=True, protocol=2, username="app", password="s3cret")
for cmd in (("SET", "app:1", "x"), ("GET", "app:1"), ("GET", "other"), ("FLUSHALL",)):
    print(cmd[0], "->", ex(app, *cmd))
```

```text
OK
SET -> True
GET -> x
GET -> ERR No permissions to access a key
FLUSHALL -> ERR User app has no permissions to run the 'flushall' command
```

Two different denials: by key (`other` does not match `app:*`) and by command (`FLUSHALL` is in `@dangerous`).

</details>

## 2. Checking without executing, and the denial log

For the user `app`, use `ACL DRYRUN` to check whether `GET other`, `GET app:1` and `FLUSHALL` are allowed. Then clear the log, cause a denial as `app` and read the reason from `ACL LOG`.

<details><summary>Hint</summary>

`ACL DRYRUN`, `ACL LOG RESET`, `ACL LOG 1`. See [checking permissions](basics.en.md#checking-permissions-without-executing).

</details>

<details><summary>Solution</summary>

```python
for cmd in (("GET", "other"), ("GET", "app:1"), ("FLUSHALL",)):
    print(cmd[0], "->", ex(r, "ACL", "DRYRUN", "app", *cmd))
ex(r, "ACL", "LOG", "RESET")
ex(app, "GET", "other")
e = ex(r, "ACL", "LOG", "1")[0]
e = dict(zip(e[::2], e[1::2]))   # RESP2: a flat list of pairs
print(e["reason"], e["object"], e["username"], e["count"])
```

```text
GET -> User app has no permissions to access the 'other' key
GET -> OK
FLUSHALL -> User app has no permissions to run the 'flushall' command
key other app 1
```

</details>

## 3. Reading and writing differently

Create the user `rw` (password `p`): keys `ro:*` read-only, `wo:*` write-only, `rw:*` both readable and writable; all commands except dangerous ones. Check `SET`/`GET` on each pattern.

<details><summary>Hint</summary>

`%R~ro:* %W~wo:* ~rw:*`. See [keys: read and write separately](advanced.en.md#keys-read-and-write-separately).

</details>

<details><summary>Solution</summary>

```python
ex(r, "ACL", "SETUSER", "rw", "on", ">p", "%R~ro:*", "%W~wo:*", "~rw:*",
   "+@all", "-@dangerous", "allchannels")
rw = redis.Redis(decode_responses=True, protocol=2, username="rw", password="p")
for cmd in (("SET", "ro:1", "x"), ("GET", "ro:1"), ("SET", "wo:1", "x"),
            ("GET", "wo:1"), ("SET", "rw:1", "x"), ("GET", "rw:1")):
    print(cmd, "->", ex(rw, *cmd))
```

```text
('SET', 'ro:1', 'x') -> ERR No permissions to access a key
('GET', 'ro:1') -> None
('SET', 'wo:1', 'x') -> True
('GET', 'wo:1') -> ERR No permissions to access a key
('SET', 'rw:1', 'x') -> True
('GET', 'rw:1') -> x
```

</details>

## 4. Selectors

Create the user `sel` (password `p`) that can only `GET` keys `a:*` and only `SET` keys `b:*`. Check the four combinations.

<details><summary>Hint</summary>

`(~a:* +get) (~b:* +set)`. See [selectors](advanced.en.md#selectors).

</details>

<details><summary>Solution</summary>

```python
ex(r, "ACL", "SETUSER", "sel", "on", ">p", "(~a:* +get)", "(~b:* +set)")
sel = redis.Redis(decode_responses=True, protocol=2, username="sel", password="p")
for cmd in (("GET", "a:1"), ("SET", "b:1", "x"), ("SET", "a:1", "x"), ("GET", "b:1")):
    print(cmd, "->", ex(sel, *cmd))
ex(r, "ACL", "DELUSER", "app", "rw", "sel")
```

```text
('GET', 'a:1') -> None
('SET', 'b:1', 'x') -> True
('SET', 'a:1', 'x') -> ERR No permissions to access a key
('GET', 'b:1') -> ERR No permissions to access a key
```

Only two pairs are allowed: `GET` for `a:*` and `SET` for `b:*`. The last line deletes the users created.

</details>

## 5. The ACL file

Start a separate container with an `aclfile` where `default` is disabled and there are an administrator `admin` and a user `app`. Create the user `tmp` with a command, reload the file (`ACL LOAD`) and make sure `tmp` is gone; then create it again and save (`ACL SAVE`).

<details><summary>Hint</summary>

The file `users.acl` and `redis.conf` (`aclfile /conf/users.acl`) are mounted into `/conf`; port 6392. Start the container like this: `docker run -d --name learn-redis-acl -p 6392:6379 -v <folder>:/conf redis:8 redis-server /conf/redis.conf`. Do not forget to remove the container. See [the ACL file](advanced.en.md#the-acl-file-aclfile).

</details>

<details><summary>Solution</summary>

`users.acl`:

```text
user default off
user admin on >adminpw ~* &* +@all
user app on >apppw ~app:* +@read +@write +ping
```

`redis.conf`:

```text
port 6379
aclfile /conf/users.acl
save ""
appendonly no
```

```python
adm = redis.Redis(port=6392, decode_responses=True, protocol=2, username="admin", password="adminpw")
print([u.split()[1] for u in adm.execute_command("ACL", "LIST")])
adm.execute_command("ACL", "SETUSER", "tmp", "on", ">t", "~t:*", "+get")
adm.execute_command("ACL", "LOAD")
print([u.split()[1] for u in adm.execute_command("ACL", "LIST")])
adm.execute_command("ACL", "SETUSER", "tmp", "on", ">t", "~t:*", "+get")
print(adm.execute_command("ACL", "SAVE"))
```

```text
['admin', 'app', 'default']
['admin', 'app', 'default']
OK
```

After `ACL LOAD` the user `tmp` is not in the list: the loaded file replaced the current users. After `ACL SAVE` the line `user tmp on … ~t:* resetchannels -@all +get` was added to the file.

</details>

## 6. TLS and mutual authentication

Generate your own CA, a server certificate (SAN `localhost`, `127.0.0.1`) and a client certificate, start Redis with only a TLS port, connect from Python with certificate verification, then enable `tls-auth-clients yes` and connect without a client certificate and with one.

<details><summary>Hint</summary>

`openssl req -x509 … -addext "basicConstraints=critical,CA:TRUE" -addext "keyUsage=critical,keyCertSign,cRLSign"`, the extensions of the server and client certificates in `-extfile` files. See [TLS](advanced.en.md#tls). Do not commit temporary keys.

</details>

<details><summary>Solution</summary>

```bash
openssl req -x509 -newkey rsa:2048 -nodes -keyout ca.key -out ca.crt -days 2 -subj "/CN=learn-ca" \
  -addext "basicConstraints=critical,CA:TRUE" -addext "keyUsage=critical,keyCertSign,cRLSign"
openssl req -newkey rsa:2048 -nodes -keyout srv.key -out srv.csr -subj "/CN=localhost"
printf "subjectAltName=DNS:localhost,IP:127.0.0.1\nbasicConstraints=CA:FALSE\nkeyUsage=digitalSignature,keyEncipherment\nextendedKeyUsage=serverAuth" > ext.cnf
openssl x509 -req -in srv.csr -CA ca.crt -CAkey ca.key -CAcreateserial -out srv.crt -days 2 -extfile ext.cnf
openssl req -newkey rsa:2048 -nodes -keyout cli.key -out cli.csr -subj "/CN=app"
printf "basicConstraints=CA:FALSE\nkeyUsage=digitalSignature\nextendedKeyUsage=clientAuth" > cext.cnf
openssl x509 -req -in cli.csr -CA ca.crt -CAkey ca.key -CAcreateserial -out cli.crt -days 2 -extfile cext.cnf
docker run -d --name learn-redis-tls -p 6391:6380 -v "$PWD:/certs:ro" redis:8 redis-server \
  --port 0 --tls-port 6380 --tls-cert-file /certs/srv.crt --tls-key-file /certs/srv.key \
  --tls-ca-cert-file /certs/ca.crt --tls-auth-clients yes --save "" --appendonly no
```

```python
import redis
kw = dict(host="localhost", port=6391, decode_responses=True, ssl=True, ssl_ca_certs="ca.crt")
try:
    redis.Redis(**kw).ping()
except redis.ConnectionError as e:
    print("no client cert:", "CERTIFICATE_REQUIRED" in str(e))
print(redis.Redis(**kw, ssl_certfile="cli.crt", ssl_keyfile="cli.key").ping())
```

```text
no client cert: True
True
```

Without a client certificate the server answers `TLSV13_ALERT_CERTIFICATE_REQUIRED`; with one the connection is established. Then remove the container and the temporary files: `docker rm -f learn-redis-tls`.

</details>
