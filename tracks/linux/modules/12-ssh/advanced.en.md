---
title: "SSH: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-28
---

# SSH: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The output is from real runs on the same lab. The server runs a test HTTP service listening only on `127.0.0.1:18090`.

## A local tunnel

```console
$ curl -s --max-time 2 server:18090; echo exit=$?
exit=7
$ ssh -f -N -L 18091:127.0.0.1:18090 web; sleep 0.5; curl -s localhost:18091
secret page
$ pkill -f "ssh -f -N -L 18091"
```

- Directly the service is unreachable (code 7 — refused): it listens only on the server's local address.
- `-L 18091:127.0.0.1:18090` — local port 18091 leads to `127.0.0.1:18090` **as seen from the server**.
- `-N` — no command, `-f` — go to the background after connecting.
- A reverse tunnel `-R` opens a port on the server leading to the client; `-D` is a SOCKS proxy.

## Copying: scp and rsync

```console
$ scp -q proj/a.txt web:/tmp/a.txt && ssh web cat /tmp/a.txt
one
$ rsync -a proj/ web:backup/ && ssh web "find backup -type f | sort"
backup/a.txt
backup/sub/b.txt
$ echo three > proj/c.txt; rm proj/a.txt; rsync -av --delete --dry-run proj/ web:backup/ | grep -vE "^(sending|sent|total|$)"
deleting a.txt
c.txt
$ rsync -a --delete proj/ web:backup/; ssh web "find backup -type f | sort"
backup/c.txt
backup/sub/b.txt
$ rsync -a proj web:copy2/; ssh web "find copy2 -type f | sort"
copy2/proj/c.txt
copy2/proj/sub/b.txt
```

- `rsync -a` is archive mode (recursive, with permissions and times); only changes are transferred.
- `--delete` removes from the destination what is missing in the source; check with `--dry-run` first.
- **The trailing slash on the source matters:** `proj/` copies the contents, `proj` the directory itself.

## Permissions and debugging

```console
$ chmod 644 ~/.ssh/id_ed25519; ssh -o BatchMode=yes web true 2>&1 | head -3
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
@         WARNING: UNPROTECTED PRIVATE KEY FILE!          @
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
$ chmod 600 ~/.ssh/id_ed25519
$ ssh -v web true 2>&1 | grep -E "Authenticating|Server accepts key" | sed "s/ SHA256:.*//"
debug1: Authenticating to server:22 as 'ann'
debug1: Server accepts key: /home/me/.ssh/id_ed25519 ED25519
```

`ssh` refuses to use a private key readable by others. `-v` (up to `-vvv`) shows which keys are tried and what the server answered — the first step on "Permission denied".

## The agent

```console
$ eval "$(ssh-agent -s)" >/dev/null; ssh-add ~/.ssh/id_ed25519
Identity added: /home/me/.ssh/id_ed25519 (me@client)
$ ssh-add -l | sed "s/SHA256:[^ ]*/SHA256:.../"
256 SHA256:... me@client (ED25519)
```

The agent keeps decrypted keys in memory so that you do not type the passphrase on every connection.

## Server configuration

```console
$ sshd -T | grep -E "^(passwordauthentication|permitrootlogin|pubkeyauthentication|port) "
port 22
permitrootlogin prohibit-password
pubkeyauthentication yes
passwordauthentication yes
$ grep -n "^Include" /etc/ssh/sshd_config
24:Include /etc/ssh/sshd_config.d/*.conf
```

The file `/etc/ssh/sshd_config.d/50-hardening.conf`:

```text
PasswordAuthentication no
PermitRootLogin no
AllowUsers ann
```

```console
$ sshd -t; echo exit=$?
exit=0
$ sshd -T | grep -E "^(passwordauthentication|permitrootlogin|allowusers) "
permitrootlogin no
passwordauthentication no
allowusers ann
```

After the configuration is re-read (`systemctl reload ssh` on a normal system; on the lab — `kill -HUP` of the main `sshd` process):

```console
$ sshpass -p pass123 ssh -o PubkeyAuthentication=no ann@server true; echo exit=$?
ann@server: Permission denied (publickey).
exit=255
$ ssh web id -un
ann
```

Password login is disabled, key login works. `sshd -T` shows the resulting values, `sshd -t` checks the syntax.

## Best practices

- Keys only, root login forbidden, `AllowUsers`/`AllowGroups`.
- Your settings go to `/etc/ssh/sshd_config.d/`, check with `sshd -t` before reloading.
- When changing settings remotely, keep a second session open.
- A passphrase on the key and the agent; different keys for different tasks.
- `rsync --dry-run` before `--delete`.

## Common mistakes

- ❌ Restarting `sshd` with a configuration error → ✅ `sshd -t` first.
- ❌ Deleting the `known_hosts` line on every warning → ✅ find out why the key changed.
- ❌ `rsync src dst` without understanding the slash → ✅ `src/` for the contents.
- ❌ Exposing a service just for access → ✅ an `-L` tunnel.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [ssh(1): -L, -R, -D](https://man.openbsd.org/ssh)
- [ssh-agent(1)](https://man.openbsd.org/ssh-agent)
- [rsync(1)](https://download.samba.org/pub/rsync/rsync.1)
- [Ubuntu Server: OpenSSH server](https://documentation.ubuntu.com/server/how-to/security/openssh-server/)
