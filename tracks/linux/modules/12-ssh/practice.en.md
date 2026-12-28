---
title: "Practicum: SSH"
lang: en
track: linux
kind: module
doc: practice
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-28
---

# Practicum: SSH

🌐 [Русский](practice.ru.md) · **English**

Two containers, a server and a client, in a network of their own: checking the host key, logging in with a key, the config file, copying and a tunnel. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: a server and a client

```bash
export MSYS_NO_PATHCONV=1     # Git Bash on Windows: do not rewrite paths inside containers
mkdir -p ssh-lab && cd ssh-lab
cat > Dockerfile <<'EOF'
FROM ubuntu:26.04
ENV DEBIAN_FRONTEND=noninteractive
RUN apt-get update && apt-get install -y --no-install-recommends openssh-server openssh-client rsync curl procps sshpass python3 && rm -rf /var/lib/apt/lists/* && mkdir -p /run/sshd
CMD ["/usr/sbin/sshd","-D","-e"]
EOF
docker build -q -t learn/ssh:1 . | cut -c1-19
docker network create learn-ssh > /dev/null
docker run -d --name learn-sshd --hostname server --network learn-ssh learn/ssh:1 > /dev/null
docker run -d --name learn-sshc --hostname client --network learn-ssh learn/ssh:1 sleep infinity > /dev/null
docker exec learn-sshd bash -c 'useradd -m -s /bin/bash ann; echo ann:pass123 | chpasswd'
docker exec learn-sshc useradd -m -s /bin/bash me
C='docker exec -u me -w /home/me -e HOME=/home/me learn-sshc bash -c'     # run a command on the client
```

```text
sha256:5dc95c5d3dc0
```

From here on every command runs on the client through `$C '...'`. The password `pass123` is for a practice container only.

## Part 1. The host key

```bash
$C 'ssh -o BatchMode=yes ann@server true'; echo "exit=$?"          # the server is unknown
$C 'ssh-keyscan -t ed25519 server 2>/dev/null | cut -c1-40'
docker exec learn-sshd ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub     # compare this fingerprint over a trusted channel
$C 'mkdir -p -m 700 ~/.ssh && ssh-keyscan -t ed25519 server 2>/dev/null > ~/.ssh/known_hosts && ssh-keygen -lf ~/.ssh/known_hosts'
```

```text
Host key verification failed.
exit=255
# server:22 SSH-2.0-OpenSSH_10.2p1 Ubunt
server ssh-ed25519 AAAAC3NzaC1lZDI1NTE5A
256 SHA256:FWgYREpo1ofx/171UPNAScl61zjDOfjPpsPXOvks07A root@buildkitsandbox (ED25519)
256 SHA256:FWgYREpo1ofx/171UPNAScl61zjDOfjPpsPXOvks07A server (ED25519)
```

**Check:** the two fingerprints are the same.

## Part 2. Logging in with a key

```bash
$C 'ssh-keygen -q -t ed25519 -N "" -C me@client -f ~/.ssh/id_ed25519; ls ~/.ssh'
$C 'sshpass -p pass123 ssh-copy-id ann@server 2>&1 | grep "^Number"'
$C 'ssh ann@server "hostname; id -un; stat -c %a ~/.ssh ~/.ssh/authorized_keys"'
$C 'ssh ann@server "exit 5"'; echo "exit=$?"                       # the exit code of the remote command
```

```text
id_ed25519
id_ed25519.pub
known_hosts
Number of key(s) added: 1
server
ann
700
600
exit=5
```

## Part 3. The config file

```bash
$C 'printf "Host web\n    HostName server\n    User ann\n    IdentityFile ~/.ssh/id_ed25519\n    ServerAliveInterval 30\n" > ~/.ssh/config'
$C 'ssh web hostname'
$C 'ssh -G web 2>/dev/null | grep -E "^(hostname|user|port|serveraliveinterval) "'
```

```text
server
user ann
hostname server
port 22
serveraliveinterval 30
```

## Part 4. Copying

```bash
$C 'echo report > r.txt && scp -q r.txt web: && ssh web cat r.txt'
$C 'mkdir -p site && echo a > site/a.html && rsync -av site/ web:site/ | head -4'
$C 'rsync -av site/ web:site/ | head -4'                          # the second run sends nothing
$C 'printf "ls\nget r.txt r-back.txt\n" | sftp -q -b - web && ls r-back.txt'
```

```text
report
sending incremental file list
created directory site
./
a.html
sending incremental file list

sent 70 bytes  received 12 bytes  164.00 bytes/sec
total size is 2  speedup is 0.02
sftp> ls
r.txt  site
sftp> get r.txt r-back.txt
r-back.txt
```

## Part 5. A tunnel

```bash
docker exec -d -u ann -w /home/ann learn-sshd python3 -m http.server 8000 --bind 127.0.0.1
$C 'sleep 1; curl -s --max-time 2 http://server:8000/ -o /dev/null; echo "direct: exit=$?"'
$C 'ssh -f -N -L 9000:127.0.0.1:8000 web && sleep 1 && curl -s --max-time 2 -o /dev/null -w "through the tunnel: %{http_code}\n" http://127.0.0.1:9000/'
```

```text
direct: exit=7
through the tunnel: 200
```

**Check:** the port is not reachable directly (the service listens on `127.0.0.1` only), through the tunnel the code is 200.

## Cleaning up

```bash
docker rm -f learn-sshd learn-sshc
docker network rm learn-ssh
docker rmi learn/ssh:1 | head -1
cd .. && rm -r ssh-lab
```

```text
learn-sshd
learn-sshc
learn-ssh
Untagged: learn/ssh:1
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
