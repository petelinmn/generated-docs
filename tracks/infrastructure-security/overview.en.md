---
title: "Infrastructure security"
lang: en
track: infrastructure-security
kind: track
doc: overview
slug: infrastructure-security
tags: [infrastructure-security, hardening, secrets, container-security, kubernetes-security]
versions: ""
default_level: 4
status: draft
updated: 2026-12-15
---

# Infrastructure security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Infrastructure security protects the environment applications run in: servers, networks, containers, clusters, cloud accounts and delivery pipelines. The track collects the general principles (defence in depth, least privilege), applies them to hosts, containers, Kubernetes and the cloud, then moves to detecting attacks and responding to incidents.

**Prerequisites:** [Linux](../linux/overview.en.md), [Docker](../docker/overview.en.md), [Networks](../networks/overview.en.md); for modules 06–07, [Kubernetes](../kubernetes/overview.en.md) and [Cloud](../cloud/overview.en.md).

## Environment

| What | Tool |
|---|---|
| Where to practise | disposable containers, virtual machines, a kind cluster |
| Tools | Trivy, Falco, Vault, cert-manager, kube-bench |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Infrastructure security fundamentals](modules/01-fundamentals/overview.en.md) — attack surface, defence in depth, least privilege, shared responsibility
- [02 · Linux host hardening](modules/02-host-hardening/overview.en.md) — updates, SSH, users, `auditd`, CIS benchmarks
- [03 · Network security](modules/03-network-security/overview.en.md) — segmentation, firewalls, VPN and WireGuard, zero-trust networks
- [04 · Secrets management](modules/04-secrets-management/overview.en.md) — Vault, cloud secret stores, rotation, dynamic secrets
- [05 · Container security](modules/05-container-security/overview.en.md) — images, privileges, seccomp, capabilities, rootless, scanning

### Part 2. Advanced topics

- [06 · Kubernetes security](modules/06-kubernetes-security/overview.en.md) — RBAC, Pod Security, NetworkPolicy, admission control, secrets
- [07 · Cloud security](modules/07-cloud-security/overview.en.md) — IAM, networking, encryption, CSPM, logging
- [08 · IaC and configuration security](modules/08-iac-security/overview.en.md) — scanners, policy as code, configuration drift
- [09 · Supply chain and artifacts](modules/09-supply-chain-and-artifacts/overview.en.md) — SBOM, signing (cosign), SLSA, image registries
- [10 · Vulnerability management](modules/10-vulnerability-management/overview.en.md) — scanning, prioritisation, patching, CVE, CVSS, EPSS

### Part 3. Expert topics

- [11 · Detection and monitoring](modules/11-detection-and-monitoring/overview.en.md) — security logs, SIEM, Falco, EDR
- [12 · Incident response](modules/12-incident-response/overview.en.md) — preparation, containment, forensics, postmortem
- [13 · PKI and certificate operations](modules/13-pki-operations/overview.en.md) — an internal CA, cert-manager, mTLS, rotation
- [14 · Compliance](modules/14-compliance/overview.en.md) — SOC 2, ISO 27001, CIS, audit and evidence

## Related tracks

- [Linux](../linux/overview.en.md) — permissions, `auditd`, SSH
- [Docker](../docker/overview.en.md) — images and container isolation
- [Kubernetes](../kubernetes/overview.en.md) — RBAC, policies, secrets
- [Cloud](../cloud/overview.en.md) — Azure IAM and networking
- [CI/CD](../cicd/overview.en.md) — pipeline security
- [Cryptography](../cryptography/overview.en.md) — TLS, PKI, key management
- [Identity](../identity/overview.en.md) — access for people and services
- [Observability](../observability/overview.en.md) — logs and metrics for detection
- [Glossary](glossary.en.md) — short explanations of concepts used in the track
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)

## Sources

- [NIST SP 800-190: Application Container Security Guide](https://csrc.nist.gov/pubs/sp/800/190/final)
- [Kubernetes: Security](https://kubernetes.io/docs/concepts/security/)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
