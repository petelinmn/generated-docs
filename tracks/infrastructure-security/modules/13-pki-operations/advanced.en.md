---
title: "PKI operations: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
versions: "OpenSSL 3.5.6, TLS 1.3; cert-manager (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# PKI operations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Hierarchy and key protection

The root CA is used rarely and kept offline (or in an HSM); an intermediate CA with constraints (`pathlen`, name constraints) issues day to day. Compromising an intermediate does not expose the root: it is revoked and the root stays. In the example the root CA has `pathlen:1`: one level of intermediates is allowed under it.

## Short lifetimes and automation

The shorter the lifetime (days, weeks), the less revocation and key leaks matter. This is possible only with automation: **cert-manager** in Kubernetes issues and renews certificates from a description (`Certificate`, `Issuer`), **ACME** automates issuing for public names ([Kubernetes](../06-kubernetes-security/overview.en.md)). Renewal starts early (`renewBefore`).

## mTLS and service identity

The client certificate is the service's identity (a name in the SAN or a URI): authorization decisions are based on it ([service authentication](../../../identity/modules/10-service-authentication/overview.en.md), [zero trust](../03-network-security/overview.en.md)). A service mesh takes over issuing and rotation.

## Revocation

CRL and OCSP report revocation, but clients apply them inconsistently; short lifetimes are more reliable. For critical keys — a quick path: revoke, issue a new one, update trust.

## Monitoring and outages

Watch the expiry of all certificates (an inventory), alert weeks ahead, check chains (the intermediate expires too), keep a fallback plan for CA replacement. For a CA key incident — a full trust replacement plan ([response](../12-incident-response/overview.en.md)).

## PKI secrets

Service private keys are issued through a secrets store or generated in place, not copied ([secrets](../04-secrets-management/overview.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [OpenSSL: req, x509, verify, s_server, s_client](https://docs.openssl.org/3.5/man1/)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [RFC 6125: Service Identity in TLS](https://www.rfc-editor.org/rfc/rfc6125)
- [cert-manager documentation](https://cert-manager.io/docs/)
- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
