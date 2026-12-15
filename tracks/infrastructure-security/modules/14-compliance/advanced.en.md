---
title: "Compliance: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 14-compliance
part: 3
tags: [compliance, soc2, iso-27001, cis-benchmark, audit-evidence, controls, continuous-compliance, risk-register, policy]
versions: "SOC 2, ISO/IEC 27001:2022, CIS Benchmarks (общее описание / general description), Python 3.14"
status: draft
updated: 2026-12-15
---

# Compliance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Continuous compliance

Instead of collecting evidence before the audit — constant automated checks: cloud and cluster configuration ([cloud](../07-cloud-security/overview.en.md), [Kubernetes](../06-kubernetes-security/overview.en.md)), policy as code in CI ([IaC](../08-iac-security/overview.en.md)), scanner reports ([vulnerabilities](../10-vulnerability-management/overview.en.md)), access logs ([detection](../11-detection-and-monitoring/overview.en.md)). Results and snapshots are saved with a date — that is the evidence.

## The risk register

For each risk: description, likelihood, impact, owner, measures, residual risk and a decision (reduce, accept, transfer, avoid). Control measures refer to risks; unjustified measures are removed.

## Policies and procedures

A policy says what must be (short, approved by management); a procedure — how it is done; a control and evidence — what is actually done. A gap between a document and practice is the main audit finding.

## The audit

The auditor picks a sample: asks for evidence of controls working over a period. Prepare: the list of systems in scope, owners, fresh evidence, incident reports and reviews ([response](../12-incident-response/overview.en.md)). Do not hide problems: a documented fix is better than a found violation.

## Data and privacy

Regulatory requirements (personal data, payment data) add duties: data classification, retention periods, breach notification. Lawyers determine the applicable requirements.

## Pitfalls

- "Paper security": documents exist, practice does not.
- Too wide an audit scope — you drown; too narrow — customers do not trust.
- Evidence without a date and an owner.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [AICPA: SOC 2 (Trust Services Criteria)](https://www.aicpa-cima.com/topic/audit-assurance/audit-and-assurance-greater-than-soc-2)
- [ISO/IEC 27001:2022](https://www.iso.org/standard/27001)
- [CIS Controls](https://www.cisecurity.org/controls)
- [NIST Cybersecurity Framework](https://www.nist.gov/cyberframework)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
