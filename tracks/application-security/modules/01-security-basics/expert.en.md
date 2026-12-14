---
title: "Security basics and threat modelling: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Security basics and threat modelling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Almost every vulnerability is a gap between how a check understood the data and how the executor understood it. A check sees a string, while a database, a browser or a file system sees a language with its own rules. That is why two different measures work: validation on input (is this an acceptable value?) and safe passing on output (how to make the value stay a value?).

```mermaid
flowchart LR
    I[Input bytes] --> C[Decode and normalize] --> V[Validate] --> L[Logic] --> O[Encode or parameterize] --> X[Interpreter]
```

The order matters: decode and normalize before validation, and do not transform afterwards.

## Reference

### OWASP Top 10:2025

| Code | Category | Where in the track |
|---|---|---|
| A01 | Broken Access Control (including SSRF) | modules 05, 06 |
| A02 | Security Misconfiguration | module 09 |
| A03 | Software Supply Chain Failures | module 10 |
| A04 | Cryptographic Failures | the cryptography track |
| A05 | Injection (including XSS) | modules 02, 03 |
| A06 | Insecure Design | this module, module 12 |
| A07 | Authentication Failures | a separate authentication topic |
| A08 | Software or Data Integrity Failures | modules 08, 10 |
| A09 | Security Logging and Alerting Failures | module 13 |
| A10 | Mishandling of Exceptional Conditions | module 13 |

The Top 10 is an awareness list, not a verification standard. For requirements and acceptance there is OWASP ASVS (version 5.0.0). The CWE Top 25 for 2025 begins with XSS, SQL injection, CSRF and missing authorization.

### Other ways to model threats

| Approach | The idea | When |
|---|---|---|
| STRIDE | six categories over the elements of a diagram | everyday development |
| attack tree | the attacker's goal and the paths to it | one important asset |
| abuse cases | user stories from the attacker's point of view | work with business requirements |
| LINDDUN | privacy threats | personal data |

### What to check in input

| Property | Example rule |
|---|---|
| size | the body is within a set limit |
| type | a number is parsed with the invariant culture |
| range | 1–100 |
| format | an allowing expression with `\A` and `\z` |
| set | the value is in a list |
| consistency | the end is not before the start |
| ownership | the object belongs to the user |

## Gotchas

### An enum accepts any number

```csharp
Console.WriteLine(Enum.TryParse<Role>("42", out var r) + " " + r + " " + Enum.IsDefined(r));

enum Role { User, Admin }
```

```text
True 42 False
```

`TryParse` answers whether the string can be converted, not whether the value is declared. Check `Enum.IsDefined` or compare with an allowed list.

### Integer overflow

```csharp
int price = 1000, qty = 5_000_000;
Console.WriteLine(unchecked(price * qty));
try { Console.WriteLine(checked(price * qty)); } catch (OverflowException) { Console.WriteLine("OverflowException"); }
```

```text
705032704
OverflowException
```

Without `checked` the total silently became different. Limit the quantity and check arithmetic on money.

### Look-alike characters after normalization

```csharp
var fw = "ａｄｍｉｎ";
Console.WriteLine(fw == "admin");
Console.WriteLine(fw.Normalize(System.Text.NormalizationForm.FormKC) == "admin");
```

```text
False
True
```

If a name was checked for uniqueness before normalization and something later normalizes it, a second "admin" appears. Normalize before the check.

### Case depends on culture

```csharp
var tr = CultureInfo.GetCultureInfo("tr-TR");
Console.WriteLine("FILE".ToLower(tr) == "file");
Console.WriteLine(string.Equals("FILE", "file", StringComparison.OrdinalIgnoreCase));
```

```text
False
True
```

In the Turkish culture the lower case of `I` is `ı`. For identifiers use `Ordinal` or `OrdinalIgnoreCase`.

### assert does not protect

```python
def check(u):
    assert u == "alice", "not allowed"
    return True

try:
    print(check("mallory"))
except AssertionError as e:
    print("AssertionError", e)
```

```text
AssertionError not allowed
```

When run with `python -O` the `assert` statements are removed, and the same code prints `True`. Write permission checks with an ordinary `if`.

## Trade-offs and alternatives

- Strict validation cuts off attacks and also real people: names with an apostrophe, non-Latin names, single-word names.
- Detailed error messages help both the user and the attacker; separate them by recipient.
- Fail closed lowers availability when the authorization service fails. A short-lived permission cache is a compromise worth recording in the threat model.
- Defense in depth costs money and complexity; spend them where the risk is higher.

## Interview questions

**1. How does a vulnerability differ from a threat and a risk?**

<details><summary>Answer</summary>

A threat is what may happen, a vulnerability is a weak spot, a risk is likelihood together with damage.

</details>

**2. Is input validation enough to have no injection?**

<details><summary>Answer</summary>

No. Valid data may contain special characters (`O'Brien`). Parameterization and output encoding are needed.

</details>

**3. Why is an allowlist better than a denylist?**

<details><summary>Answer</summary>

A case forgotten in an allowlist leads to a refusal, in a denylist it lets an attack through.

</details>

**4. What is fail closed?**

<details><summary>Answer</summary>

An error in a check denies the action.

</details>

**5. Does a check in the browser protect?**

<details><summary>Answer</summary>

No: a request can be sent directly. The check belongs on the server.

</details>

**6. What does R in STRIDE mean and how is it mitigated?**

<details><summary>Answer</summary>

Repudiation, denying an action one has performed. It needs an audit log that is hard to change.

</details>

**7. Can a vulnerability with CVSS 9.8 be a small risk?**

<details><summary>Answer</summary>

Yes, if the vulnerable function is not used or not reachable by an attacker. CVSS rates severity, not your context. Unreachability has to be verified, not assumed.

</details>

**8. How does CWE differ from CVE?**

<details><summary>Answer</summary>

CWE is a type of weakness, CVE is a specific instance in a specific product.

</details>

**9. What is wrong with `^\d+$`?**

<details><summary>Answer</summary>

`$` lets a trailing newline through, `\d` accepts any Unicode digit. Use `\A[0-9]+\z`.

</details>

**10. Where is the trust boundary between two of your own microservices?**

<details><summary>Answer</summary>

There is one between them too: either may be compromised. Mutual authentication and data checks are needed.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| check a format | `\A[...]{n,m}\z` and a timeout |
| accept JSON | a separate request type |
| accept a number | parse, range, `checked` |
| compare identifiers | `StringComparison.Ordinal*` |
| a permission check failed | deny |
| a new feature | a flow diagram, boundaries, STRIDE |

## Related materials

- [LLM application security](../../../llm/modules/16-security/overview.en.md)
- [CI security](../../../cicd/modules/14-pipeline-security/overview.en.md)
- [Docker security in depth](../../../docker/modules/13-security-deep-dive/overview.en.md): a container threat model

## Sources

- [OWASP Top 10:2025](https://top10.owasp.org/2025)
- [OWASP ASVS](https://asvs.owasp.org/)
- [MITRE: CWE Top 25](https://cwe.mitre.org/top25/)
- [Python: assert](https://docs.python.org/3/reference/simple_stmts.html#the-assert-statement)
