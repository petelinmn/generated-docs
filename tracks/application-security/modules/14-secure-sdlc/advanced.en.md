---
title: "Secure development: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 14-secure-sdlc
part: 3
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Secure development: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Kinds of tools

| Kind | What it does | Weak spot |
|---|---|---|
| SAST | analyses code | false positives |
| SCA | checks dependencies | known vulnerabilities only |
| secret search | looks for keys | unfamiliar formats |
| DAST | attacks the running app | sees only what it reached |
| IAST | watches from inside during tests | needs tests and an agent |
| fuzzing | feeds random input | needs a convenient entry and an oracle |

## .NET analyzers

Most of the security rules `CA3xxx` and `CA5xxx` are off by default. Code with MD5 and `Random`:

```csharp
var data = "abc"u8.ToArray();
Console.WriteLine(Convert.ToHexString(MD5.HashData(data)));
Console.WriteLine(new Random().Next());
```

An ordinary build does not react to these lines, while `dotnet build -p:AnalysisModeSecurity=All` issues warnings:

```text
CA5351: uses a broken cryptographic algorithm MD5
CA5394: Random is an insecure random number generator
```

## Fuzzing

```python
import random

def parse_header(data: bytes):
    length = data[0]
    body = data[1:1 + length]
    checksum = data[1 + length]
    return body, checksum

rng = random.Random(1)
failures = {}
for i in range(1000):
    sample = rng.randbytes(rng.randrange(0, 8))
    try:
        parse_header(sample)
    except Exception as e:
        failures.setdefault(type(e).__name__, sample)
for name, sample in sorted(failures.items()):
    print(name, len(sample))
```

```text
IndexError 2
```

The function trusts the length field. A fixed seed makes the finding reproducible; real fuzzers also track coverage.

## How to introduce checks

1. Turn on and triage findings one rule at a time.
2. Forbid new ones, keep old ones in a list with dates.
3. Explain suppressions in code.

## Best practices

- Fast checks in the PR, slow ones on a schedule.
- For each vulnerability: a test, a fix, a search for similar places.
- Safe wrappers by default beat instructions.

## Common mistakes

- ❌ Scanning a production system without agreement.
- ❌ DAST without signing in: only the sign-in page is checked.
- ❌ Piling up findings without an owner or a date.

## Related materials

- [Quality gates](../../../cicd/modules/09-quality-gates/overview.en.md)

## Sources

- [.NET: Code analysis security rules](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/security-warnings)
- [ZAP](https://www.zaproxy.org/docs/)
- [OWASP: Fuzzing](https://owasp.org/www-community/Fuzzing)
