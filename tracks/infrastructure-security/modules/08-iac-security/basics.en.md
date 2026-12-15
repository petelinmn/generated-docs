---
title: "Infrastructure as code security: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 08-iac-security
part: 2
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
versions: "Python 3.14 (модель / model); Terraform, Checkov, tfsec/Trivy, OPA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Infrastructure as code security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [cloud security](../07-cloud-security/basics.en.md), [CI/CD](../../../cicd/overview.en.md) · **Time:** ~2 h

Real scanners are not available in the test environment. The idea is shown by a Python 3.14 model: resource descriptions in JSON, a set of rules, a scanner and a comparison with the real state. The output was copied from the run.

## What is scanned

A file with resource descriptions (a simplified form; in reality it is Terraform, Bicep, etc.):

```json
{
  "resources": [
    {"type": "storage_bucket", "name": "logs", "public_access": true, "encryption": null},
    {"type": "storage_bucket", "name": "data", "public_access": false, "encryption": "kms"},
    {"type": "firewall_rule", "name": "ssh", "source": "0.0.0.0/0", "port": 22},
    {"type": "firewall_rule", "name": "web", "source": "0.0.0.0/0", "port": 443},
    {"type": "database", "name": "main", "password": "P@ssw0rd!", "publicly_accessible": true}
  ]
}
```

## Rules and the scanner

A rule is a function over a resource: it returns a message if the resource violates a requirement. The scanner applies all rules and sorts findings by severity.

```python
import json, re

RULES = []
def rule(rid, sev):
    def deco(fn):
        RULES.append((rid, sev, fn))
        return fn
    return deco

@rule("IAC001", "high")
def public_bucket(r):
    if r["type"] == "storage_bucket" and r.get("public_access"):
        return "bucket is public"

@rule("IAC002", "medium")
def unencrypted(r):
    if r["type"] == "storage_bucket" and not r.get("encryption"):
        return "no encryption at rest"

@rule("IAC003", "high")
def open_admin_port(r):
    if r["type"] == "firewall_rule" and r["source"] == "0.0.0.0/0" and r["port"] in (22, 3389):
        return f"port {r['port']} open to the world"

@rule("IAC004", "critical")
def hardcoded_secret(r):
    for k, v in r.items():
        if re.search(r"(?i)pass|secret|token", k) and isinstance(v, str):
            return f"hard-coded value in '{k}'"

@rule("IAC005", "high")
def public_db(r):
    if r["type"] == "database" and r.get("publicly_accessible"):
        return "database is publicly accessible"
```

```python
def scan(doc, suppress=()):
    found = []
    for r in doc["resources"]:
        for rid, sev, fn in RULES:
            msg = fn(r)
            if msg and f"{rid}:{r['name']}" not in suppress:
                found.append((sev, rid, r["name"], msg))
    order = {"critical": 0, "high": 1, "medium": 2}
    return sorted(found, key=lambda x: (order[x[0]], x[1]))

doc = json.load(open("main.tf.json"))
for f in scan(doc):
    print(*f, sep=" | ")
print("exit code:", 1 if any(s in ("critical", "high") for s, *_ in scan(doc)) else 0)
print("with suppression:", len(scan(doc, {"IAC003:ssh"})), "findings (was", len(scan(doc)), ")")
```

```text
critical | IAC004 | main | hard-coded value in 'password'
high | IAC001 | logs | bucket is public
high | IAC003 | ssh | port 22 open to the world
high | IAC005 | main | database is publicly accessible
medium | IAC002 | logs | no encryption at rest
exit code: 1
```

The scanner found 5 problems: a hard-coded password (critical), public storage, open SSH, a publicly accessible database (high) and missing encryption (medium). In CI the exit code `1` stops the merge. Port 443 is open to everyone, but that is expected for a web service and the rule does not touch it.

## Exceptions

Sometimes a violation is justified (for example a public site). The exception is recorded next to the code with a reason and an expiry:

```text
with suppression: 4 findings (was 5 )
```

The exception for `IAC003:ssh` removed one finding of five.

## Drift

The real state diverges from the code because of manual edits. The comparison:

```python
# drift: desired (code) vs actual (cloud)
desired = {"firewall.ssh": {"source": "10.0.0.0/8", "port": 22}, "bucket.data": {"public_access": False}}
actual = {"firewall.ssh": {"source": "0.0.0.0/0", "port": 22}, "bucket.data": {"public_access": False}, "bucket.tmp": {"public_access": True}}
def drift(d, a):
    out = []
    for k in sorted(set(d) | set(a)):
        if k not in a: out.append(f"missing: {k}")
        elif k not in d: out.append(f"unmanaged: {k}")
        elif d[k] != a[k]:
            out += [f"changed: {k}.{f} {d[k].get(f)!r} -> {a[k].get(f)!r}" for f in d[k] if d[k][f] != a[k].get(f)]
    return out
for line in drift(desired, actual):
    print(line)
```

```text
unmanaged: bucket.tmp
changed: firewall.ssh.source '10.0.0.0/8' -> '0.0.0.0/0'
```

A "manual" rule change (`0.0.0.0/0` instead of `10.0.0.0/8`) and an unmanaged storage were found. Fix through code, not with another manual edit.

> ⚠️ Verify: real scanners (Checkov, Trivy/tfsec, `terraform plan`, OPA/Conftest) and Terraform state were not run: these tools are absent from the test environment. The resource format in the model is simplified (JSON with `type`, `name` fields) and differs from HCL. Check rule identifiers, keys and commands of the real tools against their documentation.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [Terraform: Sensitive data in state](https://developer.hashicorp.com/terraform/language/state/sensitive-data)
- [Checkov documentation](https://www.checkov.io/1.Welcome/What%20is%20Checkov.html)
- [Trivy: Misconfiguration scanning](https://trivy.dev/latest/docs/scanner/misconfiguration/)
- [Open Policy Agent: Policy Language](https://www.openpolicyagent.org/docs/latest/policy-language/)
- [OWASP: Infrastructure as Code Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Infrastructure_as_Code_Security_Cheat_Sheet.html)
