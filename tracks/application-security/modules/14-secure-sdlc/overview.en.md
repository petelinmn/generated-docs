---
title: "Secure development"
lang: en
track: application-security
kind: module
doc: overview
slug: 14-secure-sdlc
part: 3
levels: [1, 2, 3, 4]
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Secure development

🌐 [Русский](overview.ru.md) · **English**

## In short

It is cheaper to build security into development than to add it at the end. Each stage has its own check: a threat model in design, review and analyzers in code, tests and scanners in the build, monitoring after release.

## Key ideas

- Start with requirements and a threat model.
- Automation catches typical mistakes, review catches logical ones.
- Pin a found vulnerability down with a test.
- No tool finds everything.
- ASVS gives a verifiable list of requirements.

## Minimal example

```python
def can_read(user, owner):
    return user == owner

def test_stranger_is_refused():
    assert not can_read("mallory", "alice")

test_stranger_is_refused()
print("security test passed")
```

```text
security test passed
```

## When to apply it and when not

- ✅ In any project, starting with cheap measures: review, analyzers, package audit.
- ❌ Do not switch on every tool at once: hundreds of untriaged findings stop being read.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | security across development stages, review and tests |
| [2. Advanced theory](advanced.en.md) | SAST, DAST, fuzzing, .NET analyzers |
| [3. Expert theory](expert.en.md) | ASVS, process maturity, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 14-secure-sdlc level 5` |
| 6. Tests | not created yet — `/learn application-security 14-secure-sdlc level 6` |

## Related materials

- Prerequisites: [01 · Basics and threat modelling](../01-security-basics/overview.en.md), [10 · Dependencies](../10-supply-chain/overview.en.md)
- In the pipeline: [quality gates in CI](../../../cicd/modules/09-quality-gates/overview.en.md)
- Testing: [fuzzing in Go](../../../golang/modules/07-testing/overview.en.md)
