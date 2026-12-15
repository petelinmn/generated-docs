---
title: "Secrets management: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 04-secrets-management
part: 1
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
versions: "Python 3.14, cryptography 51; HashiCorp Vault (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Secrets management: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Envelope encryption.** The DEK is a random AES-GCM key for data; the KEK/master key encrypts the DEK. AES-GCM is authenticated encryption: it checks integrity and the bound context (AAD). In the example the 12-byte nonce is generated randomly for each operation; a nonce repeat under one key breaks AES-GCM, hence a data key per record.

**Shamir's scheme.** The secret is the value of a degree k−1 polynomial at zero over a finite field (here the prime field 2¹²⁷−1); shares are values at points 1…n; recovery is Lagrange interpolation. Any k points define the polynomial, k−1 do not (information-theoretic security; verified: 2 shares do not give the key).

**Dynamic secrets.** The store creates credentials in the target system and revokes them when the lease expires. A lease can be renewed or revoked early.

**Scanning.** Patterns (regular expressions) plus string entropy; false positives are unavoidable, so a confirmation process and an exclusion list are needed.

> ⚠️ Verify: HashiCorp Vault commands and configuration (`vault operator init`, `vault kv`, secrets engines, policies) and cloud secret stores were not run: the test environment has no Vault or cloud. Vault is described by concepts; check exact commands and parameters against the Vault documentation.

## Reference

| Mechanism | Purpose | Note |
|---|---|---|
| a secrets store | storing and issuing | encryption, policies, log |
| DEK/KEK | envelope encryption | cheap master key change |
| Shamir k of n | protecting the master key | fewer than k — nothing |
| dynamic secrets | short-lived credentials | lease and revocation |
| rotation | changing a secret | without downtime |
| scanning | finding leaks | before merge and over history |
| AAD | encryption context | wrong context — `InvalidTag` |

## Gotchas

### Gotcha 1. Deleting from Git does not revoke a secret

History and clones keep the value; the secret must be revoked and replaced.

### Gotcha 2. Nonce reuse

In AES-GCM a nonce repeat under one key exposes data and the authentication key; in the example the nonce is random and the key is per record.

### Gotcha 3. Base64 is not encryption

A Kubernetes Secret is encoded, not encrypted, until encryption in etcd is enabled.

### Gotcha 4. Fewer than k shares

Two shares of the three needed do not give the key (verified); but losing n−k+1 shares blocks recovery forever.

### Gotcha 5. Secrets in environment variables

They end up in dumps, crash logs and child processes.

### Gotcha 6. The scanner does not find everything

Non-standard formats are missed; processes are needed, not only a tool.

## Code review checklist

- [ ] No secrets in repositories and images; a scanner runs before merge and over history.
- [ ] Secrets are issued by identity, policies are minimal, access is logged.
- [ ] The master key is protected (shares/KMS) and is not next to the data.
- [ ] There is a rotation plan and the ability to revoke any secret quickly is tested.
- [ ] Where possible — dynamic short-lived secrets.
- [ ] Different secrets for different environments and services.
- [ ] Secrets do not get into logs, dumps and error messages.

## Interview questions

**1. Why must a secret not be stored in Git?**

<details><summary>Answer</summary>

History and clones keep the value; deleting in a commit does not revoke the secret.

</details>

**2. What is envelope encryption?**

<details><summary>Answer</summary>

Data is encrypted with a data key, which is wrapped by a master key; changing the master key is cheap.

</details>

**3. (Trick) (Trick) What happens when decrypting with a different context (AAD)?**

<details><summary>Answer</summary>

`InvalidTag`: the context is authenticated together with the data (verified).

</details>

**4. How many Shamir shares of 3-of-5 are needed to recover?**

<details><summary>Answer</summary>

Any 3; two give nothing (verified).

</details>

**5. What is a dynamic secret?**

<details><summary>Answer</summary>

Credentials created on request with a limited lifetime (a lease).

</details>

**6. (Trick) (Trick) A secret was committed and deleted in the next commit. Is that enough?**

<details><summary>Answer</summary>

No: revoke and issue a new one; the value remains in history and clones.

</details>

**7. Is a Kubernetes Secret encrypted by default?**

<details><summary>Answer</summary>

No, only Base64-encoded; encryption in etcd must be enabled.

</details>

**8. Why is rotation needed?**

<details><summary>Answer</summary>

It limits the window of use of a leaked secret.

</details>

**9. (Trick) (Trick) Why must a nonce not be repeated in AES-GCM?**

<details><summary>Answer</summary>

A repeat under one key exposes data and the authentication key.

</details>

**10. Why are secrets in environment variables risky?**

<details><summary>Answer</summary>

They end up in dumps, logs and child processes.

</details>

## Cheat sheet

```text
not in Git/images   issue by identity   log
DEK + master key (Shamir k of n)
dynamic secrets with a lease   rotation   scanner
leak = revoke and replace
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [Vault: Seal/Unseal concepts](https://developer.hashicorp.com/vault/docs/concepts/seal)
- [Vault: Secrets engines](https://developer.hashicorp.com/vault/docs/secrets)
- [Shamir's secret sharing (Shamir, 1979)](https://dl.acm.org/doi/10.1145/359168.359176)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
- [cryptography: AESGCM](https://cryptography.io/en/latest/hazmat/primitives/aead/)
