---
title: "SSH: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-28
---

# SSH: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [пользователей](../08-users-and-groups/basics.ru.md) и [сеть](../10-networking/basics.ru.md). Вывод получен на двух контейнерах Ubuntu 26.04 с OpenSSH 10.2p1: сервер `server` (пользователь `ann`) и клиент `client` (пользователь `me`) в общей сети:

```dockerfile
FROM ubuntu:26.04
ENV DEBIAN_FRONTEND=noninteractive
RUN apt-get update && apt-get install -y --no-install-recommends openssh-server openssh-client rsync netcat-openbsd curl procps && rm -rf /var/lib/apt/lists/* && mkdir -p /run/sshd
CMD ["/usr/sbin/sshd","-D","-e"]
```

```bash
docker build -t learn/ssh:1 .
docker network create learn-ssh
docker run -d --name learn-sshd --hostname server --network learn-ssh learn/ssh:1
docker run -d --name learn-sshc --hostname client --network learn-ssh learn/ssh:1 sleep infinity
docker exec learn-sshd bash -c 'useradd -m -s /bin/bash ann; echo ann:pass123 | chpasswd'
docker exec learn-sshc bash -c 'apt-get update && apt-get install -y sshpass; useradd -m -s /bin/bash me'
docker exec -it -u me learn-sshc bash
```

Уборка: `docker rm -f learn-sshd learn-sshc; docker network rm learn-ssh`.

> ⚠️ Пароль `pass123` и `sshpass` — только для одноразового стенда. На реальных серверах вход по паролю отключают.

## О чём этот модуль

Серверы стоят в других комнатах и городах, и управлять ими приходится по сети. SSH (Secure Shell) даёт защищённый удалённый терминал, копирование файлов и туннели. Модуль опирается на [пользователей](../08-users-and-groups/basics.ru.md) и [сеть](../10-networking/basics.ru.md): вход выполняется под учётной записью на сервере, а подключение идёт на порт 22.

К концу модуля читатель умеет:

- подключаться к серверу и понимать проверку ключа хоста;
- создать пару ключей и войти без пароля;
- выполнять команды на сервере и оформлять хосты в `~/.ssh/config`;
- пробросить порт через SSH-туннель к службе, закрытой от сети.

## Первое подключение и ключ хоста

```console
$ ssh -o BatchMode=yes ann@server true; echo exit=$?
Host key verification failed.
exit=255
$ ssh-keyscan -t ed25519 server 2>/dev/null | cut -c1-40
# server:22 SSH-2.0-OpenSSH_10.2p1 Ubunt
server ssh-ed25519 AAAAC3NzaC1lZDI1NTE5A
```

Клиент не знает ключ хоста `server`. Интерактивно `ssh` спросит, доверять ли отпечатку; в режиме `BatchMode` спрашивать некого, и подключение отклонено (код 255 — ошибка самого `ssh`). Отпечаток стоит сверить с тем, что сообщил администратор.

## Ключи пользователя

```console
$ ssh-keygen -t ed25519 -N "" -C "me@client" -f ~/.ssh/id_ed25519 -q
$ ls -l ~/.ssh | tail -n +2 | awk '{print $1, $NF}'
-rw------- id_ed25519
-rw-r--r-- id_ed25519.pub
$ sshpass -p pass123 ssh-copy-id -o StrictHostKeyChecking=accept-new ann@server 2>&1 | grep '^Number'
Number of key(s) added: 1
$ ssh ann@server "hostname; id -un; stat -c %a ~/.ssh ~/.ssh/authorized_keys"
server
ann
700
600
```

- `ed25519` — современный тип ключа, короткий и быстрый. `-N ""` — без парольной фразы (только для стенда), на практике ставьте фразу и используйте агент.
- `ssh-copy-id` дописывает публичный ключ в `~/.ssh/authorized_keys` на сервере и выставляет права. `sshpass` нужен здесь только чтобы ввести пароль неинтерактивно.
- `accept-new` принимает ключ нового хоста, но откажет, если известный ключ изменился.

## Команды на сервере

```console
$ ssh ann@server "exit 5"; echo exit=$?
exit=5
```

`ssh хост команда` выполняет команду и возвращает её код выхода, поэтому `ssh` удобно использовать в скриптах.

## ~/.ssh/config

```text
Host web
    HostName server
    User ann
    IdentityFile ~/.ssh/id_ed25519
    ServerAliveInterval 30
```

```console
$ ssh web hostname
server
$ ssh -G web | grep -E "^(hostname|user|port|serveraliveinterval) "
user ann
hostname server
port 22
serveraliveinterval 30
```

`ssh -G` показывает итоговые настройки для хоста — удобно для отладки конфигурации. Права на `~/.ssh/config` — `600`.

## Аналогия: замок и ключ с двумя половинками

Пара ключей SSH похожа на замок и ключ. Публичный ключ — замок: его можно раздать кому угодно и повесить на каждый сервер. Приватный ключ — единственный ключ от всех этих замков, и он никогда не покидает ваш компьютер. Сервер проверяет, что у входящего есть ключ к замку, не требуя пароля. Ключ хоста работает в обратную сторону: это печать сервера, по которой клиент убеждается, что пришёл к тому самому серверу, а не к подставному.

```mermaid
sequenceDiagram
    participant C as Клиент
    participant S as Сервер
    C->>S: подключение, порт 22
    S-->>C: ключ хоста
    C->>C: сверка с known_hosts
    C->>S: публичный ключ пользователя
    S-->>C: запрос подписи (challenge)
    C->>S: подпись приватным ключом
    S-->>C: вход разрешён
```

## Сценарий: достучаться до службы, закрытой от сети

На сервере работает служба только на `127.0.0.1:8080` (как в [модуле 10](../10-networking/basics.ru.md)), поэтому по сети она недоступна. Открывать её порт для всех не нужно: достаточно SSH-туннеля. Сценарий выполняется на стенде из подготовки модуля (контейнеры `server` и `client` в одной сети; в образ добавлены `curl` и `sshpass`, а пароль `pass123` пользователя `ann` служит только для первоначальной установки ключа). Запускает его пользователь `me` на клиенте; флаг `-n` у `ssh` запрещает чтение stdin, чтобы команда не поглотила остаток скрипта:

```bash
echo "=== first connection: the host key is unknown"
ssh -n -o BatchMode=yes ann@server true; echo "exit=$?"
echo "=== key pair and installing the public key"
ssh-keygen -t ed25519 -N "" -C "me@client" -f ~/.ssh/id_ed25519 -q
sshpass -p pass123 ssh-copy-id -o StrictHostKeyChecking=accept-new ann@server 2>&1 | grep '^Number'
echo "=== login without a password"
ssh -n -o BatchMode=yes ann@server 'hostname; id -un'
echo "=== a service on the server listens only on its loopback"
ssh -n ann@server 'nohup bash -c "while true; do printf \"HTTP/1.1 200 OK\r\nContent-Length: 3\r\nConnection: close\r\n\r\nhi\n\" | nc -l -s 127.0.0.1 -p 8080 -q1 >/dev/null; done" >/dev/null 2>&1 &'
sleep 1
echo -n "direct:  "; curl -s --max-time 2 http://server:8080/ || echo "failed (exit=$?)"
echo "=== a tunnel: local port 18080 -> 127.0.0.1:8080 on the server"
ssh -n -f -N -L 18080:127.0.0.1:8080 ann@server
echo -n "through the tunnel: "; curl -s --max-time 2 http://127.0.0.1:18080/
ss -ltn | awk 'NR==1 || /:18080/'
pkill -f "ssh -n -f -N -L"; sleep 0.5
echo -n "after closing the tunnel: "; curl -s --max-time 2 http://127.0.0.1:18080/ || echo "failed (exit=$?)"
```

```text
=== first connection: the host key is unknown
Host key verification failed.
exit=255
=== key pair and installing the public key
Number of key(s) added: 1
=== login without a password
server
ann
=== a service on the server listens only on its loopback
direct:  failed (exit=7)
=== a tunnel: local port 18080 -> 127.0.0.1:8080 on the server
through the tunnel: hi
State  Recv-Q Send-Q Local Address:Port  Peer Address:Port
LISTEN 0      128        127.0.0.1:18080      0.0.0.0:*   
LISTEN 0      128            [::1]:18080         [::]:*   
after closing the tunnel: failed (exit=7)
```

### Разбор

- Первое подключение с `BatchMode=yes` завершилось кодом 255: клиент не знает ключ хоста `server`, и без интерактивного вопроса `ssh` отказывается продолжать. Это защита от подмены сервера. При `StrictHostKeyChecking=accept-new` ключ нового хоста записывается в `~/.ssh/known_hosts`, а изменившийся ключ известного хоста всё равно вызовет отказ.
- `ssh-keygen -t ed25519 -N ""` создаёт пару: файл `id_ed25519` (приватный, права `600`) и `id_ed25519.pub`. `ssh-copy-id` дописывает публичный ключ в `~/.ssh/authorized_keys` пользователя `ann` на сервере (`Number of key(s) added: 1`) и однократно использует пароль. После этого вход выполняется без пароля (`hostname` и `id -un` выведены в `BatchMode`, то есть без запросов).
- Прямой запрос `curl http://server:8080/` отклонён (код 7): служба привязана к `127.0.0.1` сервера, и пакет, пришедший по сети, не доходит до неё.
- `ssh -N -L 18080:127.0.0.1:8080 ann@server` открывает на клиенте порт `18080` и пересылает соединения внутри защищённого канала на `127.0.0.1:8080` сервера. С точки зрения службы запрос приходит с самого сервера, поэтому `curl` на `127.0.0.1:18080` получает `hi`. Опция `-f` отправляет `ssh` в фон после аутентификации, а `-N` означает «команды не выполнять, только туннель».
- Порт `18080` слушает только на петлевых адресах клиента (`127.0.0.1` и `::1`): туннель не открывает его всей сети. После `pkill` запрос снова завершается ошибкой: туннель существует, пока работает процесс `ssh`.
- Без флага `-n` команда `ssh` читала бы stdin и поглотила остаток скрипта, поэтому сценарий останавливался бы после входа без ошибок. Для `ssh` в скриптах и циклах `-n` ставят по умолчанию, если команде не нужен ввод.

## Конфигурация и безопасность входа

Файл `~/.ssh/config` превращает длинную команду в короткую. Запись `Host prod` с полями `HostName`, `User`, `Port` и `IdentityFile` позволяет вместо `ssh -i ~/.ssh/id_ed25519 -p 2222 ann@203.0.113.10` написать `ssh prod`; те же алиасы понимают `scp` и `rsync`. Команда `ssh -G prod` показывает итоговые настройки, которые клиент применит к хосту. Файл `known_hosts` хранит отпечатки серверов, а `authorized_keys` на сервере перечисляет ключи, которым разрешён вход. Права важны: каталог `~/.ssh` имеет режим `700`, приватный ключ — `600`, иначе клиент или сервер откажутся им пользоваться. На сервере в `sshd_config` обычно выключают вход по паролю (`PasswordAuthentication no`) и вход под root (`PermitRootLogin no`), после проверки, что вход по ключу работает.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| войти на сервер | `ssh user@host` с ключом | шифрование, без пароля |
| выполнить одну команду удалённо | `ssh host команда` | код выхода передаётся |
| скопировать файлы | `scp`, `rsync -e ssh` | тот же канал и ключи |
| сократить длинные команды | `~/.ssh/config` | алиасы, пользователи, ключи |
| достучаться до закрытой службы | туннель `-L` | не открывать порт для сети |
| выставить локальную службу наружу | обратный туннель `-R` | исходящее соединение через NAT |
| доступ к внутренней сети через один сервер | jump host (`-J`) | один вход для всей сети ([продвинутая теория](advanced.ru.md)) |
| вход под root по паролю | запретить | брутфорс паролей |

Сравнение: вместо SSH-туннеля для доступа к закрытой службе можно открыть порт в firewall (простое, но расширяет поверхность атаки), построить VPN (удобно для многих служб и пользователей, но дольше настраивать) или использовать обратный прокси. В Kubernetes аналог туннеля — `kubectl port-forward` ([Kubernetes: kubectl](../../../kubernetes/modules/03-local-cluster-and-kubectl/basics.ru.md)). В Windows доступ к удалённому терминалу раньше шёл по RDP или PuTTY; сегодня клиент OpenSSH есть и в самой Windows.

## Попробуйте сами

1. Почему первое подключение завершилось кодом 255 и как принять ключ хоста автоматически?
2. Почему прямой `curl` к `server:8080` не сработал, а через туннель сработал?
3. Что означают числа в `-L 18080:127.0.0.1:8080`?

<details>
<summary>Ответы</summary>

1. `Host key verification failed.` (код 255): клиент не знает ключ хоста `server`, а `BatchMode=yes` запрещает вопросы. Интерактивно `ssh` спросил бы подтверждение отпечатка, а `StrictHostKeyChecking=accept-new` принимает ключ нового хоста автоматически.
2. Служба слушает только `127.0.0.1` на сервере, поэтому запрос по сети отклоняется (код 7). Туннель `-L` подключается к ней уже изнутри сервера, где `127.0.0.1:8080` доступен ([модуль 10](../10-networking/basics.ru.md)).
3. В `-L 18080:127.0.0.1:8080` первый порт — локальный (`18080` на клиенте), а после него адрес и порт назначения, как их видит сервер. Закрытие процесса `ssh` закрывает туннель: после `pkill` запрос снова завершается ошибкой.

</details>

## Типичные ошибки новичков

- ❌ Отвечать `yes` на отпечаток не глядя → ✅ сверять отпечаток с источником.
- ❌ Копировать приватный ключ на сервер → ✅ на сервер — только `.pub`.
- ❌ Права `644` на приватный ключ → ✅ `600` (см. [продвинутую теорию](advanced.ru.md#права-и-отладка)).
- ❌ Длинные команды `ssh -i … -p … user@host` → ✅ `~/.ssh/config`.

## Итоги

- SSH даёт защищённый вход, выполнение команд, копирование файлов и туннели через порт 22.
- Клиент проверяет ключ хоста по `~/.ssh/known_hosts`; изменившийся ключ известного хоста означает подмену или переустановку сервера.
- Вход по ключу безопаснее пароля: приватный ключ (права `600`) остаётся на клиенте, публичный записывается в `~/.ssh/authorized_keys`.
- `~/.ssh/config` собирает адреса, пользователей и ключи под короткими именами.
- Туннель `-L` даёт доступ к службе, закрытой от сети, не открывая её порт; в скриптах `ssh` запускают с `-n`.

**Дальше:** доступ по сети готов, и остаётся хранилище, на котором лежат данные. [Модуль 13](../13-storage-and-disks/basics.ru.md) объясняет диски, разделы и монтирование.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [08 · Пользователи и группы](../08-users-and-groups/basics.ru.md)

## Источники

- [ssh(1) — OpenBSD manual](https://man.openbsd.org/ssh)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen)
- [ssh_config(5)](https://man.openbsd.org/ssh_config)
- [ssh-copy-id(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/ssh-copy-id.1.html)
