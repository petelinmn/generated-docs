---
title: "Glossary: Infrastructure security"
lang: en
track: infrastructure-security
kind: track
doc: glossary
slug: infrastructure-security
tags: [infrastructure-security, hardening, glossary]
versions: "Ubuntu 24.04, OpenSSL 3.5, Kubernetes 1.36, Python 3.14"
status: draft
updated: 2026-12-15
---

# Glossary: Infrastructure security

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Attack surface

<!-- match: attack surface -->

Everything an attacker can reach: open ports, interfaces, accounts, dependencies. A smaller surface means fewer ways in. [More](modules/01-fundamentals/basics.en.md)

## Defence in depth

<!-- match: defence in depth, defense in depth, layered defence -->

Several independent layers of protection: bypassing one does not open the whole system. [More](modules/01-fundamentals/basics.en.md)

## Least privilege

<!-- match: least privilege, principle of least privilege -->

Each subject gets only the rights needed for its task and only for the needed time. [More](modules/01-fundamentals/basics.en.md)

## Shared responsibility

<!-- match: shared responsibility -->

The cloud model: the provider answers for the platform, you for configuration, permissions and data. [More](modules/07-cloud-security/basics.en.md)

## Hardening

<!-- match: hardening, host hardening -->

Bringing a system to a secure configuration: updates, a minimum of services, strict permissions, safe parameters. [More](modules/02-host-hardening/basics.en.md)

## setuid

<!-- match: setuid -->

A permission bit that runs a program with the file owner's rights (often root). Such programs are a privilege-escalation target. [More](modules/02-host-hardening/basics.en.md)

## sysctl

<!-- match: sysctl -->

The Linux kernel parameter interface: ASLR, kernel log restrictions, SYN-flood protection. Values must be persisted in `/etc/sysctl.d/`. [More](modules/02-host-hardening/basics.en.md)

## auditd

<!-- match: auditd -->

The Linux audit subsystem: records selected kernel events (file access, system calls) by rules. [More](modules/02-host-hardening/basics.en.md)

## Network segmentation

<!-- match: network segmentation, segmentation -->

Dividing a network into zones with different rules so that compromising one node does not open the whole network. [More](modules/03-network-security/basics.en.md)

## Default deny

<!-- match: default deny, deny by default, deny-by-default -->

A policy where only explicitly described traffic or access is allowed; everything else is denied. [More](modules/03-network-security/basics.en.md)

## Bastion host

<!-- match: bastion, bastion host -->

A hardened node — the single entry to the management zone with a detailed log. [More](modules/03-network-security/basics.en.md)

## WireGuard

<!-- match: WireGuard -->

A modern VPN on Curve25519 and ChaCha20-Poly1305; peers are identified by public keys, `AllowedIPs` defines routes. [More](modules/03-network-security/basics.en.md)

## Lateral movement

<!-- match: lateral movement -->

An attacker's move from one compromised node to others inside the network. [More](modules/03-network-security/basics.en.md)

## Envelope encryption

<!-- match: envelope encryption -->

Data is encrypted with a data key, which is wrapped by a master key; changing the master key does not require re-encrypting data. [More](modules/04-secrets-management/basics.en.md)

## Shamir's secret sharing

<!-- match: Shamir, secret sharing -->

Splitting a secret into n shares of which any k recover it, and fewer than k give nothing. [More](modules/04-secrets-management/basics.en.md)

## Dynamic secret

<!-- match: dynamic secret, dynamic secrets -->

Credentials created on request with a limited lifetime (a lease) and revoked when it expires. [More](modules/04-secrets-management/basics.en.md)

## Secret rotation

<!-- match: rotation, secret rotation, key rotation -->

A planned or unplanned secret change without downtime; limits the window of use of a leaked value. [More](modules/04-secrets-management/basics.en.md)

## Namespaces (Linux)

<!-- match: ~namespaces, ~Linux namespaces -->

A Linux kernel mechanism giving a process its own view of PIDs, network, mounts and users; the basis of containers. [More](modules/05-container-security/basics.en.md)

## Capabilities

<!-- match: capabilities, `CapEff`, `cap_drop` -->

Splitting root's rights into separate privileges; a process keeps only the needed ones. [More](modules/05-container-security/basics.en.md)

## seccomp

<!-- match: seccomp -->

A process's system-call filter; forbids calls the application does not need. [More](modules/05-container-security/basics.en.md)

## no_new_privs

<!-- match: no_new_privs, NoNewPrivs -->

A process flag forbidding gaining new rights through setuid and file capabilities; inherited by descendants. [More](modules/05-container-security/basics.en.md)

## Rootless

<!-- match: rootless -->

A mode where the daemon and containers run as an ordinary user; root inside a container maps to an unprivileged UID. [More](modules/05-container-security/basics.en.md)

## Pod Security Standards

<!-- match: Pod Security Standards, Pod Security Admission -->

Three Pod security profiles in Kubernetes: privileged, baseline, restricted; applied by namespace labels. [More](modules/06-kubernetes-security/basics.en.md)

## NetworkPolicy

<!-- match: NetworkPolicy -->

A Kubernetes object limiting Pod network connections; works only if the CNI supports it. [More](modules/06-kubernetes-security/basics.en.md)

## Admission control

<!-- match: admission control, admission controller -->

Checking and mutating Kubernetes objects before they are written to etcd; policies (Kyverno, Gatekeeper) are built on it. [More](modules/06-kubernetes-security/basics.en.md)

## IAM

<!-- match: IAM -->

Identity and access management in the cloud: who can perform which actions on which resources. [More](modules/07-cloud-security/basics.en.md)

## CSPM

<!-- match: CSPM -->

Cloud Security Posture Management: continuous comparison of cloud configuration with baselines. [More](modules/07-cloud-security/basics.en.md)

## Infrastructure as code (IaC)

<!-- match: IaC, infrastructure as code -->

Describing servers, networks and permissions in files that are reviewed and applied by a pipeline. [More](modules/08-iac-security/basics.en.md)

## Drift

<!-- match: configuration drift, drift -->

A divergence of the real state of infrastructure from the code describing it. [More](modules/08-iac-security/basics.en.md)

## Policy as code

<!-- match: policy as code -->

Security rules written as code (for example Rego) and checked automatically. [More](modules/08-iac-security/basics.en.md)

## SBOM

<!-- match: SBOM -->

Software Bill of Materials: a machine-readable list of an artifact's components; used to find systems affected by a vulnerability. [More](modules/09-supply-chain-and-artifacts/basics.en.md)

## Provenance and SLSA

<!-- match: provenance, SLSA -->

A signed description of what, where and by whom an artifact was built; SLSA — build maturity levels. [More](modules/09-supply-chain-and-artifacts/basics.en.md)

## Dependency confusion

<!-- match: dependency confusion -->

An attack: a package with an internal name and a higher version is published in an external registry and the build takes it. [More](modules/09-supply-chain-and-artifacts/basics.en.md)

## Digest

<!-- match: ~digest, content digest -->

A hash of an artifact's content; unlike a tag, immutable. [More](modules/09-supply-chain-and-artifacts/basics.en.md)

## CVE

<!-- match: CVE -->

A public vulnerability identifier (`CVE-YEAR-NUMBER`); not a severity score. [More](modules/10-vulnerability-management/basics.en.md)

## CVSS

<!-- match: CVSS -->

A severity scoring system for vulnerabilities from 0 to 10 by a metric vector; describes the vulnerability, not your environment's risk. [More](modules/10-vulnerability-management/basics.en.md)

## EPSS and KEV

<!-- match: EPSS, KEV -->

EPSS — the probability of exploitation in the next 30 days; KEV — the CISA catalog of vulnerabilities already being exploited. [More](modules/10-vulnerability-management/basics.en.md)

## SIEM

<!-- match: SIEM -->

A system for collecting, correlating and analyzing logs with alerts. [More](modules/11-detection-and-monitoring/basics.en.md)

## Falco

<!-- match: Falco -->

A runtime detector of process and container behavior by rules over system calls. [More](modules/11-detection-and-monitoring/basics.en.md)

## EDR

<!-- match: EDR -->

Endpoint Detection and Response: watching processes and files on hosts and the ability to isolate a node. [More](modules/11-detection-and-monitoring/basics.en.md)

## Rule precision

<!-- match: precision, rule precision -->

The share of true positives among all of a rule's alerts; low precision is noise. [More](modules/11-detection-and-monitoring/basics.en.md)

## Containment

<!-- match: containment -->

The response phase: stop spreading (isolation, revoking access) without losing evidence. [More](modules/12-incident-response/basics.en.md)

## Chain of custody

<!-- match: chain of custody -->

A record of who did what with evidence and when; a hash chain makes tampering visible. [More](modules/12-incident-response/basics.en.md)

## mTLS

<!-- match: mTLS -->

Mutual TLS: both sides present certificates; the basis of service identity. [More](modules/13-pki-operations/basics.en.md)

## SAN

<!-- match: SAN, Subject Alternative Name -->

A certificate field with the list of allowed names; the host name is checked against it, not CN. [More](modules/13-pki-operations/basics.en.md)

## cert-manager

<!-- match: cert-manager -->

A Kubernetes controller that automatically issues and renews certificates. [More](modules/13-pki-operations/basics.en.md)

## Control and evidence

<!-- match: audit evidence, evidence -->

A control is a measure with an owner and a check; evidence is a fresh artifact that it works. [More](modules/14-compliance/basics.en.md)

## SOC 2

<!-- match: SOC 2 -->

An auditor's report on an organization's measures meeting the trust criteria (security and others). [More](modules/14-compliance/basics.en.md)

## ISO/IEC 27001

<!-- match: ISO 27001, ISO/IEC 27001 -->

A standard for an information security management system (ISMS) with certification. [More](modules/14-compliance/basics.en.md)
