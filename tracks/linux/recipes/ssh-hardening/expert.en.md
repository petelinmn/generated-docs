---
title: "SSH hardening: expert"
lang: en
track: linux
kind: recipe
doc: expert
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# SSH hardening: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Directive reference

| Directive | Recommendation |
|---|---|
| `PermitRootLogin` | `no` (`prohibit-password` by default) |
| `PasswordAuthentication`, `KbdInteractiveAuthentication` | `no` |
| `AuthenticationMethods` | `publickey,keyboard-interactive` for a second factor |
| `AllowUsers`, `AllowGroups`, `DenyUsers` | an allow list |
| `MaxAuthTries`, `LoginGraceTime`, `MaxStartups` | against guessing |
| `AllowTcpForwarding`, `AllowAgentForwarding`, `X11Forwarding`, `PermitTunnel` | off unless needed |
| `ClientAliveInterval`, `ClientAliveCountMax` | drop dead sessions |
| `LogLevel VERBOSE` | key fingerprints in logs |
| `TrustedUserCAKeys`, `RevokedKeys` | SSH certificates and revocation |
| `KexAlgorithms`, `Ciphers`, `MACs` | keep the defaults of a recent version |

This version's key exchange algorithms, including post-quantum ones:

```console
$ ssh -Q kex | grep -E 'mlkem|sntrup'
sntrup761x25519-sha512
sntrup761x25519-sha512@openssh.com
mlkem768x25519-sha256
$ sshd -T | grep -E '^kexalgorithms' | tr ',' '\n' | head -3
kexalgorithms mlkem768x25519-sha256
sntrup761x25519-sha512
sntrup761x25519-sha512@openssh.com
```

> ⚠️ Check: the second factor and SSH certificates were not set up here.

## Server authenticity

The client verifies a server by its **host key** and remembers it in `known_hosts`. On the first connection compare the fingerprint through an independent channel:

```console
$ ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub | awk '{print $1, substr($2,1,12) "…", $NF}'
256 SHA256:Wo3HH… (ED25519)
$ ssh-keygen -F 127.0.0.1 | grep -c ed25519
1
```

`accept-new` accepts a new key but rejects a changed one; `no` disables the protection against impersonation — do not use it.

## Gotchas

- **`PasswordAuthentication no` without `KbdInteractiveAuthentication no`** may leave password login through PAM.
- **cloud-init files in `sshd_config.d`** (`50-cloud-init.conf`) may enable passwords; your file must be read first.
- **Ubuntu with socket activation:** changing `Port` needs a restart of `ssh.socket`.
- **`AllowGroups` without yourself in the group** locks you out.
- **Agent forwarding** lets root on the server use your agent; use `ProxyJump`.
- **fail2ban** complements but does not replace keys.

> ⚠️ Check: the cloud-init and socket activation behaviour was not reproduced here.

## A safe rollout

1. Open a second session.
2. Add the file and run `sshd -t`.
3. Reload the configuration (do not reboot).
4. Connect again from another window.
5. Only then close the old session.
6. For a fleet, one server at a time with a rollback plan.

## Interview questions

<details><summary>1. What to do before disabling passwords?</summary>

Install a key and test logging in with it.

→ [basics](basics.en.md#a-key-first)

</details>

<details><summary>2. How does `sshd -t` differ from `sshd -T`?</summary>

The former checks syntax, the latter prints effective settings.

→ [basics](basics.en.md#the-configuration)

</details>

<details><summary>3. How to avoid locking yourself out?</summary>

Keep the session until a new one opens.

→ [basics](basics.en.md#the-configuration)

</details>

<details><summary>4. Which value wins on a repeated directive?</summary>

The first.

→ [advanced](advanced.en.md#typos-and-order)

</details>

<details><summary>5. What is `Match` for?</summary>

Separate rules for some connections.

→ [advanced](advanced.en.md#match)

</details>

<details><summary>6. How to allow a key just one command?</summary>

`restrict,command="…"`.

→ [advanced](advanced.en.md#restricted-keys)

</details>

<details><summary>7. Why did key login stop after a `chmod`?</summary>

`StrictModes` rejects a file writable by others.

→ [advanced](advanced.en.md#file-permissions)

</details>

<details><summary>8. What does the host key verify?</summary>

That you connected to the same server.

→ [expert](expert.en.md#server-authenticity)

</details>

<details><summary>9. Why is agent forwarding risky?</summary>

The server's admin can use your keys while you are connected.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Does changing the port help?</summary>

It only reduces noise.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)

## Sources

- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [sshd(8): authorized_keys format](https://man.openbsd.org/sshd.8)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen.1)
- [OpenSSH in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/openssh-server/)
