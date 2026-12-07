---
title: "Security: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-07
---

# Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Hardening checklist

| Area | Action |
|---|---|
| Login | keys only, no root, limit with `AllowUsers` |
| Privileges | `sudo` per command, system users for services |
| Network | a default-deny firewall, unneeded services off |
| Software | updates, trusted repositories only |
| Services | `NoNewPrivileges`, `ProtectSystem=strict`, `PrivateTmp`, `CapabilityBoundingSet` |
| File systems | `nodev,nosuid,noexec` for `/tmp` and removable media |
| Kernel | `kernel.kptr_restrict`, `kernel.unprivileged_bpf_disabled`, `net.ipv4.tcp_syncookies` |
| Observation | centralised logs, auditing, alerts |
| Recovery | tested off-server backups |

`systemd-analyze security <unit>` rates a service's isolation. Reference requirement sets are the CIS Benchmarks.

> ⚠️ Check: the listed systemd directives and kernel parameters were not applied here.

## Internals

The kernel checks an access in stages: ordinary permissions and ACLs with capabilities taken into account, then the security module (LSM), AppArmor or SELinux; a refusal at any stage forbids the operation. `sudo` is a SUID program: it starts with root rights, reads the policy and only then runs the allowed command, switching the user.

## Gotchas

- **`sudo` for an editor, pager or `find`** equals full root: a shell can be started from them.
- **`*` patterns in sudoers** match spaces too, so it is easy to allow too much.
- **Membership in the `docker` group** is equivalent to root.
- **The first match in `sshd_config` wins:** a value in `sshd_config.d` overrides the main file if `Include` comes first.
- **Firewall and Docker:** published ports bypass ufw rules.
- **A non-standard SSH port** reduces log noise but is not protection.

> ⚠️ Check: the `*` behaviour in sudoers and Docker's published ports bypassing ufw are from the documentation and were not reproduced here.

## Trade-offs

- **Strict policies** improve protection and raise maintenance cost.
- **Automatic updates** close holes faster but sometimes break a service.
- **AppArmor** is easier to write, **SELinux** more expressive.
- **fail2ban** is cheap but does not stop distributed guessing; keys are stronger.

## Interview questions

<details><summary>1. What is least privilege?</summary>

Granting only the rights the task needs.

→ [basics](basics.en.md#least-privilege)

</details>

<details><summary>2. Why edit sudoers with `visudo`?</summary>

It checks the syntax and prevents breaking sudo.

→ [basics](basics.en.md#sudo)

</details>

<details><summary>3. Why is `sudo` better than logging in as root?</summary>

Rights are targeted and actions are logged.

→ [basics](basics.en.md#sudo)

</details>

<details><summary>4. How to see the effective sshd settings?</summary>

`sshd -T`.

→ [basics](basics.en.md#ssh-and-ports)

</details>

<details><summary>5. What does the SUID bit do?</summary>

The program runs with the file owner's rights.

→ [advanced](advanced.en.md#suid-and-capabilities)

</details>

<details><summary>6. What are capabilities for?</summary>

To grant part of root's powers instead of all.

→ [advanced](advanced.en.md#suid-and-capabilities)

</details>

<details><summary>7. How does MAC differ from DAC?</summary>

The administrator sets the policy and the file owner cannot change it.

→ [advanced](advanced.en.md#apparmor-and-selinux)

</details>

<details><summary>8. How to test a fail2ban filter?</summary>

`fail2ban-regex` on a log sample.

→ [advanced](advanced.en.md#fail2ban)

</details>

<details><summary>9. Why is `sudo vim` dangerous?</summary>

A root shell can be started from the editor.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why is the `docker` group dangerous?</summary>

Its member is effectively root on the host.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. What happens if permissions allow but AppArmor forbids?</summary>

The operation is denied.

→ [expert](expert.en.md#internals)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Files and permissions](../../modules/04-files-and-permissions/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [10 · Networking](../../modules/10-networking/overview.en.md)

## Sources

- [sudoers manual](https://www.sudo.ws/docs/man/sudoers.man/)
- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [AppArmor in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/apparmor/)
- [SELinux notebook](https://github.com/SELinuxProject/selinux-notebook)
- [fail2ban](https://github.com/fail2ban/fail2ban)
