---
title: "Упражнения: безопасность и эксплуатация"
lang: ru
track: redis
kind: module
doc: exercises
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, tls, aclfile]
status: draft
updated: 2026-12-09
---

# Упражнения: безопасность и эксплуатация

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на `redis:8` из [обзора трека](../../overview.ru.md). Права меняйте только в учебном контейнере и не отключайте `default` без запасного администратора. Сначала попробуйте сами; подсказки и решения — под спойлерами.

Общая заготовка (администратор — пользователь `default` учебного контейнера):

```python
import redis
r = redis.Redis(decode_responses=True, protocol=2)
def ex(cl, *cmd):
    try:
        return cl.execute_command(*cmd)
    except redis.ResponseError as e:
        return f"ERR {e}"
```

## 1. Пользователь с минимальными правами

Создайте пользователя `app` с паролем `s3cret`, доступом к ключам `app:*`, командами чтения и записи без опасных, и отдельно разрешите `SET`. Проверьте `SET app:1`, `GET app:1`, `GET other`, `FLUSHALL`.

<details><summary>Подсказка</summary>

`ACL SETUSER app on >s3cret ~app:* +@read +@write -@dangerous +set`, отдельный клиент с `username`/`password`. См. [пользователей ACL](basics.ru.md#пользователи-acl).

</details>

<details><summary>Решение</summary>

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

Два разных отказа: по ключу (`other` не подходит под `app:*`) и по команде (`FLUSHALL` входит в `@dangerous`).

</details>

## 2. Проверка без выполнения и журнал отказов

Для пользователя `app` проверьте через `ACL DRYRUN`, можно ли `GET other`, `GET app:1` и `FLUSHALL`. Затем очистите журнал, вызовите отказ от имени `app` и прочитайте причину из `ACL LOG`.

<details><summary>Подсказка</summary>

`ACL DRYRUN`, `ACL LOG RESET`, `ACL LOG 1`. См. [проверку прав](basics.ru.md#проверка-прав-без-выполнения).

</details>

<details><summary>Решение</summary>

```python
for cmd in (("GET", "other"), ("GET", "app:1"), ("FLUSHALL",)):
    print(cmd[0], "->", ex(r, "ACL", "DRYRUN", "app", *cmd))
ex(r, "ACL", "LOG", "RESET")
ex(app, "GET", "other")
e = ex(r, "ACL", "LOG", "1")[0]
e = dict(zip(e[::2], e[1::2]))   # RESP2: плоский список пар
print(e["reason"], e["object"], e["username"], e["count"])
```

```text
GET -> User app has no permissions to access the 'other' key
GET -> OK
FLUSHALL -> User app has no permissions to run the 'flushall' command
key other app 1
```

</details>

## 3. Чтение и запись по-разному

Создайте пользователя `rw` (пароль `p`): ключи `ro:*` только читать, `wo:*` только писать, `rw:*` и читать, и писать; все команды, кроме опасных. Проверьте `SET`/`GET` на каждом шаблоне.

<details><summary>Подсказка</summary>

`%R~ro:* %W~wo:* ~rw:*`. См. [ключи: чтение и запись отдельно](advanced.ru.md#ключи-чтение-и-запись-отдельно).

</details>

<details><summary>Решение</summary>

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

## 4. Селекторы

Создайте пользователя `sel` (пароль `p`), который может только `GET` ключей `a:*` и только `SET` ключей `b:*`. Проверьте четыре комбинации.

<details><summary>Подсказка</summary>

`(~a:* +get) (~b:* +set)`. См. [селекторы](advanced.ru.md#селекторы).

</details>

<details><summary>Решение</summary>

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

Разрешены только две пары: `GET` для `a:*` и `SET` для `b:*`. Последняя строка удаляет созданных пользователей.

</details>

## 5. Файл ACL

Запустите отдельный контейнер с `aclfile`, где `default` отключён, есть администратор `admin` и пользователь `app`. Создайте командой пользователя `tmp`, перечитайте файл (`ACL LOAD`) и убедитесь, что `tmp` пропал; затем создайте снова и сохраните (`ACL SAVE`).

<details><summary>Подсказка</summary>

Файл `users.acl` и `redis.conf` (`aclfile /conf/users.acl`) монтируются в `/conf`; порт 6392. Запустите контейнер так: `docker run -d --name learn-redis-acl -p 6392:6379 -v <папка>:/conf redis:8 redis-server /conf/redis.conf`. Не забудьте удалить контейнер. См. [файл ACL](advanced.ru.md#файл-acl-aclfile).

</details>

<details><summary>Решение</summary>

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

После `ACL LOAD` пользователя `tmp` в списке нет: загруженный файл заменил текущих пользователей. После `ACL SAVE` в файл добавилась строка `user tmp on … ~t:* resetchannels -@all +get`.

</details>

## 6. TLS и взаимная аутентификация

Сгенерируйте свой ЦС, сертификат сервера (SAN `localhost`, `127.0.0.1`) и клиента, запустите Redis только с TLS-портом, подключитесь из Python с проверкой сертификата, а затем включите `tls-auth-clients yes` и подключитесь без клиентского сертификата и с ним.

<details><summary>Подсказка</summary>

`openssl req -x509 … -addext "basicConstraints=critical,CA:TRUE" -addext "keyUsage=critical,keyCertSign,cRLSign"`, расширения серверного и клиентского сертификатов в файлах `-extfile`. См. [TLS](advanced.ru.md#tls). Временные ключи не коммитьте.

</details>

<details><summary>Решение</summary>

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

Без клиентского сертификата сервер отвечает `TLSV13_ALERT_CERTIFICATE_REQUIRED`; с ним соединение устанавливается. Затем удалите контейнер и временные файлы: `docker rm -f learn-redis-tls`.

</details>
