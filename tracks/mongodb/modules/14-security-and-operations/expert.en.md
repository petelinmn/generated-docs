---
title: "Security and operations: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Security and operations: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Authentication mechanisms

SCRAM-SHA-256 by default; also x.509, LDAP and OIDC (Enterprise/Atlas). Set members authenticate each other with a keyfile or x.509.

## The rights model

A role is a set of privileges "action on a resource" plus inherited roles. Built-in: `read`, `readWrite`, `dbAdmin`, `userAdmin`, `clusterAdmin`, `root`. For an application a custom role with the minimum of actions is made.

## Injections

Operators in user input (`{$ne: null}`) and `$where` with JavaScript are the main ways; check types and switch server-side JavaScript off if it is not needed (`security.javascriptEnabled: false`).

## Reference

| Setting | Meaning |
|---|---|
| `security.authorization: enabled` | switch rights on |
| `net.bindIp` | which addresses to listen on |
| `net.tls` | TLS |
| `auditLog` | auditing (Enterprise/Atlas) |

| Command | Purpose |
|---|---|
| `db.createUser`, `db.createRole`, `db.grantRolesToUser` | access |
| `mongodump`, `mongorestore` | logical copies |
| `db.currentOp()`, `db.killOp()` | current operations |

## Gotchas

### Gotcha 1. `--bind_ip_all` and an open port

A database without a password on the internet is a frequent cause of leaks.

### Gotcha 2. `root` for the application

An application vulnerability becomes full access to the cluster.

### Gotcha 3. A password in a connection string in the repository

Secrets go through environment variables or a vault.

## Code review checklist

- [ ] Authentication is on
- [ ] Roles are minimal
- [ ] TLS and a closed network
- [ ] Secrets outside the code
- [ ] Restore from a copy is tested
- [ ] Upgrades and monitoring are planned

## Interview questions

**1. What to switch on first?**

<details><summary>Answer</summary>

Authentication.

</details>

**2. What is RBAC?**

<details><summary>Answer</summary>

Rights through roles.

</details>

**3. Built-in roles?**

<details><summary>Answer</summary>

`read`, `readWrite`, `dbAdmin`, `root` and others.

</details>

**4. How do nodes trust each other?**

<details><summary>Answer</summary>

A keyfile or x.509.

</details>

**5. Trick: is replication enough instead of backup?**

<details><summary>Answer</summary>

No: a deletion is replicated too.

</details>

**6. What is PITR?**

<details><summary>Answer</summary>

Point-in-time recovery.

</details>

**7. What is CSFLE?**

<details><summary>Answer</summary>

Field encryption on the client side.

</details>

**8. Where are injections?**

<details><summary>Answer</summary>

Operators and `$where` from input.

</details>

**9. Why is `root` for an app bad?**

<details><summary>Answer</summary>

Excess rights.

</details>

**10. How to upgrade without downtime?**

<details><summary>Answer</summary>

A rolling upgrade: secondaries in turn, then stepDown.

</details>

## Cheat sheet

```text
auth on, bindIp restricted, TLS, least-privilege roles
backup: dump (small) / snapshots + PITR (large); test restores
replication is not backup
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Security checklist](https://www.mongodb.com/docs/manual/administration/security-checklist/)
- [MongoDB Manual: Role-based access control](https://www.mongodb.com/docs/manual/core/authorization/)
- [MongoDB Manual: TLS/SSL](https://www.mongodb.com/docs/manual/tutorial/configure-ssl/)
- [MongoDB Manual: Backup methods](https://www.mongodb.com/docs/manual/core/backups/)
- [MongoDB Manual: Client-Side Field Level Encryption](https://www.mongodb.com/docs/manual/core/csfle/)
