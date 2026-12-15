---
title: "Infrastructure as code security: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 08-iac-security
part: 2
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
versions: "Python 3.14 (модель / model); Terraform, Checkov, tfsec/Trivy, OPA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Infrastructure as code security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Static analysis.** A scanner parses code into a structure (resources and attributes) and matches it against rules; in the model these are functions over a dictionary. Values known only at apply time (computed, from variables) are not always statically visible: so the `plan` is checked too.

**Plan and apply.** IaC tools build the desired state from code, compare it with the state and show changes; checking the plan sees computed values.

**Drift.** The "desired — actual" comparison gives three classes: `missing` (absent in reality), `unmanaged` (absent in code), `changed` (differs). The model produced `unmanaged` and `changed` (verified).

**Policies.** Rules are expressed as data: an input document → a set of violations; this declarative form lets you check any structure (code, plan, a cluster object).

**Exceptions.** A good exception mechanism requires a reason, an owner and an expiry; eternal exceptions pile up as security debt.

> ⚠️ Verify: real scanners (Checkov, Trivy/tfsec, `terraform plan`, OPA/Conftest) and Terraform state were not run: these tools are absent from the test environment. The resource format in the model is simplified (JSON with `type`, `name` fields) and differs from HCL. Check rule identifiers, keys and commands of the real tools against their documentation.

## Reference

| Concept | What it does | Note |
|---|---|---|
| static scanner | rules over code | does not see computed values |
| plan check | sees final values | after `plan` |
| policy as code | common rules | OPA/Rego and analogs |
| drift | code ≠ reality | `missing`/`unmanaged`/`changed` |
| exception | a justified violation | reason, owner, expiry |
| state file | maps code to resources | may contain secrets |
| exit code | stops the merge | `1` on critical/high |

## Gotchas

### Gotcha 1. Open port 443 is not a violation

The rule looks at management ports; the web port is open on purpose (verified: `web` is not in the list).

### Gotcha 2. A state file with secrets

Passwords from code end up in the state in clear text; encrypt and restrict access.

### Gotcha 3. Scanner false confidence

A clean report does not mean security: a scanner does not know the business context.

### Gotcha 4. Manual edits in the console

Create drift (`changed`, `unmanaged`) and bypass review.

### Gotcha 5. Eternal exceptions

Accumulate; set an expiry and an owner.

### Gotcha 6. `latest` module versions

A swapped module reaches the infrastructure; pin versions.

## Code review checklist

- [ ] The IaC scanner and policy checks run in CI and block merging on critical/high.
- [ ] Exceptions have a reason, an owner and an expiry.
- [ ] No secrets in code; state is stored encrypted with locking.
- [ ] Applying is only from the pipeline; manual edits are forbidden or detected.
- [ ] Drift is checked regularly, divergences are fixed by code.
- [ ] Modules and providers are pinned by version.
- [ ] Pipeline rights are minimal, credentials short-lived.

## Interview questions

**1. What is "shift left"?**

<details><summary>Answer</summary>

Checks as early as possible: IDE, pre-commit, pull request.

</details>

**2. What does a static IaC scanner find?**

<details><summary>Answer</summary>

Typical mistakes in code: public resources, open ports, hard-coded secrets, no encryption.

</details>

**3. (Trick) (Trick) Port 443 is open to `0.0.0.0/0`. A violation?**

<details><summary>Answer</summary>

Not necessarily: a public web port is normal; the rule catches management ports (verified).

</details>

**4. What is drift?**

<details><summary>Answer</summary>

A divergence of the real state from code (manual edits).

</details>

**5. Which three classes of divergence does the comparison give?**

<details><summary>Answer</summary>

`missing`, `unmanaged`, `changed`.

</details>

**6. (Trick) (Trick) Why is a state file dangerous?**

<details><summary>Answer</summary>

May contain secrets in clear text.

</details>

**7. Why does an exception need an expiry?**

<details><summary>Answer</summary>

Otherwise exceptions pile up as security debt.

</details>

**8. What does checking the `plan` give beyond the code?**

<details><summary>Answer</summary>

Sees computed values.

</details>

**9. (Trick) (Trick) Does a clean scanner report mean security?**

<details><summary>Answer</summary>

No: it does not know context and logic errors.

</details>

**10. Why is protecting the IaC pipeline itself important?**

<details><summary>Answer</summary>

Its account often has wide rights: a target of attack.

</details>

## Cheat sheet

```text
shift left: IDE → PR → plan → apply
rules + policy as code   exit code on high
encrypt state   drift: missing/unmanaged/changed
exceptions with an expiry   versions pinned
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [Terraform: Sensitive data in state](https://developer.hashicorp.com/terraform/language/state/sensitive-data)
- [Checkov documentation](https://www.checkov.io/1.Welcome/What%20is%20Checkov.html)
- [Trivy: Misconfiguration scanning](https://trivy.dev/latest/docs/scanner/misconfiguration/)
- [Open Policy Agent: Policy Language](https://www.openpolicyagent.org/docs/latest/policy-language/)
- [OWASP: Infrastructure as Code Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Infrastructure_as_Code_Security_Cheat_Sheet.html)
