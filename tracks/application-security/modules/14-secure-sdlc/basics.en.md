---
title: "Secure development: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 14-secure-sdlc
part: 3
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Secure development: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** git, tests, CI · **Time:** ~1.5 h

## Why it matters

A vulnerability found during design costs one conversation. The same vulnerability after a breach is an incident, notifications and rework.

## Checks by stage

| Stage | What to do |
|---|---|
| requirements | what we protect and from whom |
| design | threat model |
| code | safe APIs, analyzers, review |
| build | tests, dependency audit, secret search |
| verification | DAST, manual testing |
| operation | logs, alerts, updates |

## Review from the attacker's point of view

- Where does this data come from and who controls it?
- Where is the right to this object checked?
- What happens on a repeat, a negative number, a huge size?
- What happens on an error?
- Is a framework protection turned off?

## A test for a vulnerability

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

Negative tests ("a stranger is refused") are rarer than positive ones yet protect against the most expensive mistakes.

## Beginner mistakes

- ❌ Checking security before release → ✅ in every change.
- ❌ "The scanner is green, so it is safe" → ✅ people check the logic.
- ❌ Turning a rule off so that the build passes → ✅ fix or explain.

## Related materials

- [Threat model](../01-security-basics/basics.en.md)

## Sources

- [OWASP SAMM](https://owaspsamm.org/)
- [NIST SSDF, SP 800-218](https://csrc.nist.gov/pubs/sp/800/218/final)
