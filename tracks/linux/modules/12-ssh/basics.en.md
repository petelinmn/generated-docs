---
title: "SSH: basics"
lang: en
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

# SSH: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [users](../08-users-and-groups/basics.en.md) and [networking](../10-networking/basics.en.md). The output was obtained on two Ubuntu 26.04 containers with OpenSSH 10.2p1: a server `server` (user `ann`) and a client `client` (user `me`) on a shared network:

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

Cleanup: `docker rm -f learn-sshd learn-sshc; docker network rm learn-ssh`.

> ⚠️ The password `pass123` and `sshpass` are only for a disposable lab. On real servers password login is disabled.

## What this module is about

Servers stand in other rooms and cities and have to be managed over a network. SSH (Secure Shell) gives a protected remote terminal, file copying and tunnels. The module builds on [users](../08-users-and-groups/basics.en.md) and [networking](../10-networking/basics.en.md): the login is made under an account on the server, and the connection goes to port 22.

By the end of the module the reader can:

- connect to a server and understand the host key check;
- create a key pair and log in without a password;
- run commands on a server and describe hosts in `~/.ssh/config`;
- forward a port through an SSH tunnel to a service closed from the network.

## The first connection and the host key

```console
$ ssh -o BatchMode=yes ann@server true; echo exit=$?
Host key verification failed.
exit=255
$ ssh-keyscan -t ed25519 server 2>/dev/null | cut -c1-40
# server:22 SSH-2.0-OpenSSH_10.2p1 Ubunt
server ssh-ed25519 AAAAC3NzaC1lZDI1NTE5A
```

The client does not know the host key of `server`. Interactively `ssh` would ask whether to trust the fingerprint; in `BatchMode` there is nobody to ask, so the connection is refused (code 255 is an error of `ssh` itself). Compare the fingerprint with what the administrator told you.

## User keys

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

- `ed25519` is a modern key type, short and fast. `-N ""` means no passphrase (only for the lab); in practice set a passphrase and use the agent.
- `ssh-copy-id` appends the public key to `~/.ssh/authorized_keys` on the server and sets permissions. `sshpass` is needed here only to type the password non-interactively.
- `accept-new` accepts a new host's key but refuses if a known key has changed.

## Commands on the server

```console
$ ssh ann@server "exit 5"; echo exit=$?
exit=5
```

`ssh host command` runs the command and returns its exit code, so `ssh` is handy in scripts.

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

`ssh -G` shows the resulting settings for a host — handy for debugging configuration. The mode of `~/.ssh/config` is `600`.

## An analogy: a lock and a two-part key

An SSH key pair resembles a lock and a key. The public key is the lock: it can be handed to anyone and hung on every server. The private key is the only key to all these locks, and it never leaves your computer. The server checks that the one coming in has a key to the lock without asking for a password. The host key works the other way round: it is the server's seal by which the client makes sure it came to the very server and not a fake one.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: connect, port 22
    S-->>C: host key
    C->>C: check against known_hosts
    C->>S: the user's public key
    S-->>C: signature request (challenge)
    C->>S: a signature with the private key
    S-->>C: login allowed
```

## A scenario: reaching a service that is closed from the network

A service on the server works only on `127.0.0.1:8080` (as in [module 10](../10-networking/basics.en.md)), so it is unreachable over the network. There is no need to open its port to everyone: an SSH tunnel is enough. The scenario is run on the stand from the module's preparation (containers `server` and `client` in one network; `curl` and `sshpass` are added to the image, and the password `pass123` of the user `ann` serves only for the initial key installation). It is run by the user `me` on the client; the `-n` flag of `ssh` forbids reading stdin so that a command does not swallow the rest of the script:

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

### Walkthrough

- The first connection with `BatchMode=yes` ended with code 255: the client does not know the host key of `server`, and without an interactive question `ssh` refuses to continue. This is protection against server substitution. With `StrictHostKeyChecking=accept-new` the key of a new host is recorded in `~/.ssh/known_hosts`, and a changed key of a known host will still cause a refusal.
- `ssh-keygen -t ed25519 -N ""` creates a pair: the file `id_ed25519` (private, permissions `600`) and `id_ed25519.pub`. `ssh-copy-id` appends the public key to `~/.ssh/authorized_keys` of the user `ann` on the server (`Number of key(s) added: 1`) and uses the password once. After that the login is done without a password (`hostname` and `id -un` were printed in `BatchMode`, i.e. without prompts).
- A direct request `curl http://server:8080/` was refused (code 7): the service is bound to the server's `127.0.0.1`, and a packet that arrived over the network does not reach it.
- `ssh -N -L 18080:127.0.0.1:8080 ann@server` opens port `18080` on the client and forwards connections inside the protected channel to the server's `127.0.0.1:8080`. From the service's point of view the request comes from the server itself, so `curl` to `127.0.0.1:18080` gets `hi`. The `-f` option sends `ssh` to the background after authentication, and `-N` means "do not run commands, only the tunnel".
- Port `18080` listens only on the client's loopback addresses (`127.0.0.1` and `::1`): the tunnel does not open it to the whole network. After `pkill` the request fails again: a tunnel exists while the `ssh` process works.
- Without the `-n` flag `ssh` would read stdin and swallow the rest of the script, so the scenario would stop after the login without errors. In scripts and loops `-n` is set for `ssh` by default if the command needs no input.

## Configuration and login security

The `~/.ssh/config` file turns a long command into a short one. A `Host prod` entry with the fields `HostName`, `User`, `Port` and `IdentityFile` lets you write `ssh prod` instead of `ssh -i ~/.ssh/id_ed25519 -p 2222 ann@203.0.113.10`; `scp` and `rsync` understand the same aliases. The command `ssh -G prod` shows the final settings the client will apply to the host. The `known_hosts` file stores server fingerprints, and `authorized_keys` on the server lists the keys allowed to log in. Permissions matter: the `~/.ssh` directory has mode `700` and the private key `600`, otherwise the client or the server will refuse to use them. On the server, `sshd_config` usually disables password login (`PasswordAuthentication no`) and root login (`PermitRootLogin no`) after checking that key login works.

## When to use what

| Task | Solution | Why |
|---|---|---|
| log in to a server | `ssh user@host` with a key | encryption, no password |
| run one command remotely | `ssh host command` | the exit code is passed on |
| copy files | `scp`, `rsync -e ssh` | the same channel and keys |
| shorten long commands | `~/.ssh/config` | aliases, users, keys |
| reach a closed service | a `-L` tunnel | do not open the port to the network |
| expose a local service outward | a reverse tunnel `-R` | an outgoing connection through NAT |
| access to an internal network through one server | a jump host (`-J`) | one entrance for the whole network ([advanced theory](advanced.en.md)) |
| root login by password | forbid | password brute forcing |

Comparison: instead of an SSH tunnel to reach a closed service a firewall port can be opened (simple but widens the attack surface), a VPN built (convenient for many services and users but slower to set up) or a reverse proxy used. In Kubernetes the tunnel analogue is `kubectl port-forward` ([Kubernetes: kubectl](../../../kubernetes/modules/03-local-cluster-and-kubectl/basics.en.md)). In Windows access to a remote terminal used to go over RDP or PuTTY; today the OpenSSH client is in Windows itself.

## Try it yourself

1. Why did the first connection end with code 255 and how to accept the host key automatically?
2. Why did a direct `curl` to `server:8080` fail while through the tunnel it worked?
3. What do the numbers in `-L 18080:127.0.0.1:8080` mean?

<details>
<summary>Answers</summary>

1. `Host key verification failed.` (code 255): the client does not know the host key of `server`, and `BatchMode=yes` forbids questions. Interactively `ssh` would ask to confirm the fingerprint, and `StrictHostKeyChecking=accept-new` accepts the key of a new host automatically.
2. The service listens only on `127.0.0.1` on the server, so a request over the network is refused (code 7). The `-L` tunnel connects to it from inside the server, where `127.0.0.1:8080` is reachable ([module 10](../10-networking/basics.en.md)).
3. In `-L 18080:127.0.0.1:8080` the first port is local (`18080` on the client), followed by the destination address and port as the server sees them. Closing the `ssh` process closes the tunnel: after `pkill` the request fails again.

</details>

## Common beginner mistakes

- ❌ Answering `yes` to a fingerprint without looking → ✅ compare it with the source.
- ❌ Copying the private key to the server → ✅ only the `.pub` goes to the server.
- ❌ Mode `644` on a private key → ✅ `600` (see the [advanced theory](advanced.en.md#permissions-and-debugging)).
- ❌ Long `ssh -i … -p … user@host` commands → ✅ `~/.ssh/config`.

## Summary

- SSH gives a protected login, command execution, file copying and tunnels through port 22.
- The client checks the host key against `~/.ssh/known_hosts`; a changed key of a known host means substitution or a reinstalled server.
- A key login is safer than a password: the private key (permissions `600`) stays on the client, the public one is written into `~/.ssh/authorized_keys`.
- `~/.ssh/config` collects addresses, users and keys under short names.
- A `-L` tunnel gives access to a service closed from the network without opening its port; in scripts `ssh` is run with `-n`.

**Next:** network access is ready and the storage on which data lies remains. [Module 13](../13-storage-and-disks/basics.en.md) explains disks, partitions and mounting.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [08 · Users and groups](../08-users-and-groups/basics.en.md)

## Sources

- [ssh(1) — OpenBSD manual](https://man.openbsd.org/ssh)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen)
- [ssh_config(5)](https://man.openbsd.org/ssh_config)
- [ssh-copy-id(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/ssh-copy-id.1.html)
