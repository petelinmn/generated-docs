---
title: "Secrets management: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 04-secrets-management
part: 1
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
versions: "Python 3.14, cryptography 51; HashiCorp Vault (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Secrets management: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The store model (Vault)

A typical secrets store: sealed at start, unsealed with shares (Shamir); a client authenticates by a method (Kubernetes, a cloud role, AppRole), gets a token with a policy; secrets are issued by engines (static key-value pairs or dynamic ones for databases and clouds); everything is logged. Plus cloud analogs (providers' secret managers) integrated with IAM ([cloud](../07-cloud-security/overview.en.md)).

## Rotation

- Static secrets are changed on a schedule and after an incident; the application must re-read the secret without restarting or restart gracefully.
- Dynamic secrets remove rotation: they expire themselves.
- Overlap during the change: the old and new secret are both accepted for a short time.

## Secrets in Kubernetes and CI

A Kubernetes Secret object is Base64-encoded but not encrypted by default; enable data encryption in etcd and external stores ([Kubernetes](../06-kubernetes-security/overview.en.md)). In CI use short-lived tokens via OIDC instead of storing keys ([CI/CD](../../../cicd/overview.en.md)).

## Leak and response

If a secret was committed, consider it compromised: **revoke and issue a new one**, not only delete it from Git (history and clones remain). The procedure is in [incident response](../12-incident-response/overview.en.md).

## Anti-patterns

- Secrets in environment variables that end up in logs and dumps.
- One shared secret for all environments.
- The master key next to the encrypted data.
- Access to all secrets "just in case".

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [Vault: Seal/Unseal concepts](https://developer.hashicorp.com/vault/docs/concepts/seal)
- [Vault: Secrets engines](https://developer.hashicorp.com/vault/docs/secrets)
- [Shamir's secret sharing (Shamir, 1979)](https://dl.acm.org/doi/10.1145/359168.359176)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
- [cryptography: AESGCM](https://cryptography.io/en/latest/hazmat/primitives/aead/)
