---
title: "SSH: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-03
---

# SSH: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Version: OpenSSH 10.2p1 (Ubuntu 26.04).

## Reference

### Client

| Command/flag | Purpose |
|---|---|
| `ssh [-p port] [-i key] user@host [command]` | connect |
| `-L l:host:p`, `-R r:host:p`, `-D port` | tunnels |
| `-N`, `-f`, `-n`, `-T` | no command, background, stdin from `/dev/null`, no terminal |
| `-J host` | through an intermediate host (ProxyJump) |
| `-o Option=value`, `-G`, `-v` | options, resulting configuration, debugging |
| `ssh-keygen -t ed25519`, `-R host`, `-F host`, `-l -f key` | keys and known_hosts |
| `ssh-copy-id`, `ssh-keyscan`, `ssh-add`, `ssh-agent` | distributing keys, host keys, the agent |
| `scp`, `sftp`, `rsync -a [--delete] [--dry-run] [-e ssh]` | copying |

### `~/.ssh/config`

| Option | Meaning |
|---|---|
| `Host`, `HostName`, `User`, `Port` | alias and address |
| `IdentityFile`, `IdentitiesOnly` | which key, only that one |
| `ProxyJump` | through a bastion |
| `LocalForward`, `RemoteForward` | tunnels in the configuration |
| `ServerAliveInterval` | keep the connection alive |
| `StrictHostKeyChecking yes/accept-new/no` | host key checking |

### Server (`sshd_config`)

| Option | Safe value |
|---|---|
| `PasswordAuthentication` | `no` |
| `PermitRootLogin` | `no` (default `prohibit-password`) |
| `PubkeyAuthentication` | `yes` |
| `AllowUsers`, `AllowGroups` | a list |
| `MaxAuthTries`, `LoginGraceTime` | limit attempts and time |
| `X11Forwarding`, `AllowTcpForwarding` | disable if not needed |

### File permissions

| Path | Mode |
|---|---|
| `~/.ssh` | `700` |
| the private key, `config`, `authorized_keys` | `600` |
| `*.pub`, `known_hosts` | `644` |

## Internals

- **Connection setup:** key exchange (Diffie–Hellman/hybrid post-quantum algorithms) → an encrypted channel → host key verification → user authentication.
- **Key authentication:** the client signs session data with the private key, the server verifies the signature with the public key from `authorized_keys`.
- **Channels:** sessions, tunnels and file transfers are multiplexed in one connection.
- **`sshd`** spawns a process with the user's rights for each connection after authentication.

## Gotchas

### A host key change

```console
$ ssh -o BatchMode=yes web true
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
@    WARNING: REMOTE HOST IDENTIFICATION HAS CHANGED!     @
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
Offending ECDSA key in /home/me/.ssh/known_hosts:3
Host key verification failed.
$ ssh-keygen -R server
# Host server found: line 1
/home/me/.ssh/known_hosts updated.
Original contents retained as /home/me/.ssh/known_hosts.old
$ ssh -o StrictHostKeyChecking=accept-new web hostname
Warning: Permanently added 'server' (ED25519) to the list of known hosts.
server
```

On the lab the host keys were regenerated on purpose. On a real server find out the reason first.

### A hashed known_hosts

```console
$ grep -c server ~/.ssh/known_hosts
0
$ ssh-keygen -F server | head -1 | cut -c1-20
# Host server found:
```

Host names are hashed on Ubuntu, so `grep` does not find them.

### `ssh` reads stdin

A script passed to the shell through stdin (`bash -s < script`) stopped after the first `ssh` command: it read the remaining lines as its input. The same happens in `while read …; do ssh …; done`. The fix is `ssh -n` or `< /dev/null`.

### `accept-new` does not help with a changed key

`StrictHostKeyChecking=accept-new` accepts **new** hosts, but a changed key is still rejected — this is the correct behavior.

### A syntax error in the server configuration

```console
$ printf 'PasswordAuthentication maybe\n' > /etc/ssh/sshd_config.d/99-bad.conf
$ sshd -t; echo exit=$?
/etc/ssh/sshd_config.d/99-bad.conf line 1: unsupported option "maybe".
exit=255
```

With such an error a restart of `sshd` leaves the server without SSH. Always `sshd -t` before `reload`.

## Trade-offs and alternatives

- **Keys or SSH certificates (CA):** certificates simplify management on hundreds of servers.
- **A bastion (`ProxyJump`) or a VPN:** a bastion is simpler, a VPN is broader.
- **`scp` or `rsync`/`sftp`:** `rsync` for syncing, `scp` for a one-off file.
- **SSH or SSM/cloud consoles:** cloud agents remove the need for an open port 22.

## Interview questions

<details><summary>1. How does key authentication work?</summary>

The server checks that the client holds the private key matching the public one in `authorized_keys`; the private key itself is never sent.

→ [Basics](basics.en.md#user-keys)

</details>

<details><summary>2. What is `known_hosts` for?</summary>

It stores host keys: if the server is spoofed, the key will not match and `ssh` refuses to connect.

→ [Basics](basics.en.md#the-first-connection-and-the-host-key)

</details>

<details><summary>3. What to do on `REMOTE HOST IDENTIFICATION HAS CHANGED`?</summary>

Find out why (server reinstall or an attack), then remove the old entry with `ssh-keygen -R host` and verify the new fingerprint.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>4. Why does `ssh` refuse a key with mode `644`?</summary>

The private key is readable by others — `ssh` treats it as compromised and does not use it.

→ [Advanced](advanced.en.md#permissions-and-debugging)

</details>

<details><summary>5. What does `ssh -L 8080:127.0.0.1:80 host` do?</summary>

Opens local port 8080 whose connections go to `127.0.0.1:80` as seen from `host`.

→ [Advanced](advanced.en.md#a-local-tunnel)

</details>

<details><summary>6. How does `-L` differ from `-R` and `-D`?</summary>

`-L` — a local port to a remote service, `-R` — a port on the server to the client, `-D` — a SOCKS proxy.

→ [Advanced](advanced.en.md#a-local-tunnel)

</details>

<details><summary>7. How is `rsync` better than `scp`?</summary>

It transfers only changes, keeps attributes, supports `--delete`, `--dry-run`, excludes.

→ [Advanced](advanced.en.md#copying-scp-and-rsync)

</details>

<details><summary>8. What does the slash in `rsync proj/ dst` mean?</summary>

With the slash the contents are copied, without it the directory `proj` itself goes into `dst`.

→ [Advanced](advanced.en.md#copying-scp-and-rsync)

</details>

<details><summary>9. How to check the `sshd` configuration before a restart?</summary>

`sshd -t` — syntax, `sshd -T` — the resulting values.

→ [Advanced](advanced.en.md#server-configuration)

</details>

<details><summary>10. Which SSH server settings are the security baseline?</summary>

`PasswordAuthentication no`, `PermitRootLogin no`, `AllowUsers`/`AllowGroups`, updates, MFA and fail2ban where possible.

→ [Advanced](advanced.en.md#server-configuration)

</details>

<details><summary>11. What is `ssh-agent` for?</summary>

It keeps decrypted keys in memory so you do not type the passphrase on every connection.

→ [Advanced](advanced.en.md#the-agent)

</details>

<details><summary>12. Why does `grep server ~/.ssh/known_hosts` find nothing?</summary>

Ubuntu hashes host names (`HashKnownHosts yes`); search with `ssh-keygen -F server`.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>13. Why does `ssh` in a `while read` loop 'eat' the remaining lines?</summary>

`ssh` reads stdin; use `ssh -n` or `< /dev/null`.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>14. What code does `ssh host cmd` return?</summary>

The remote command's code; 255 is an error of `ssh` itself (connection, authentication).

→ [Basics](basics.en.md#commands-on-the-server)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Access and permissions: [08 · Users and groups](../08-users-and-groups/overview.en.md)

## Sources

- [ssh(1)](https://man.openbsd.org/ssh)
- [ssh_config(5)](https://man.openbsd.org/ssh_config)
- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen)
- [OpenSSH release notes](https://www.openssh.com/releasenotes.html)
