---
title: "Linux host hardening: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
versions: "Ubuntu 24.04 (WSL2, kernel 6.6), OpenSSH 10.3, Python 3.14"
status: draft
updated: 2026-12-15
---

# Linux host hardening: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## CIS baselines

The CIS Benchmarks are detailed, verifiable lists of settings for operating systems and software, with "level 1" profiles (a practical minimum without noticeable loss) and "level 2" (stricter, for higher requirements). They are applied as a basis, not blindly: each deviation is documented. Checking is automated (compliance scanners) and run regularly.

## Hardening in an image and as code

The best way is not to harden a running server by hand but to build an image or template with the hardening and verify it in a pipeline ([IaC](../08-iac-security/overview.en.md)). Then the configuration is repeatable, reviewed, and deviations (drift) are caught by comparison. Servers are replaced, not "treated".

## SSH: details

- Access through a bastion or a VPN, the SSH port is not open to the internet.
- Short-lived SSH certificates or keys tied to people instead of shared keys.
- Turn off the unneeded: forwarding, tunnels, if not required.
- Limit users and groups (`AllowUsers`, `AllowGroups`).
- Do not forget the order: the first value wins (verified on the model).

## Logging and audit

Centralize logs: a compromised host can erase local ones. Record sign-ins, `sudo`, changes to sensitive files; send events to an external store ([detection](../11-detection-and-monitoring/overview.en.md)). `auditd` rules watch paths and system calls.

## Fault tolerance of the measures

Hardening must not break operations: test in a test environment, introduce gradually (an observation mode first), have a rollback path. For example, disabling SSH passwords without verifying keys will lock you out.

## What not to do

- Disable SELinux/AppArmor "to make it work"; better to configure a profile.
- Grant `NOPASSWD: ALL` in `sudo` without a reason.
- Leave default accounts and empty passwords.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [OpenSSH: sshd_config(5)](https://man.openbsd.org/sshd_config)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
- [Ubuntu Server: Automatic updates](https://documentation.ubuntu.com/server/how-to/software/automatic-updates/)
- [Linux kernel: sysctl documentation](https://docs.kernel.org/admin-guide/sysctl/index.html)
- [auditctl(8)](https://man7.org/linux/man-pages/man8/auditctl.8.html)
