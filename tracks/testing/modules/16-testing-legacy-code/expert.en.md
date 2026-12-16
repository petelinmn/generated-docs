---
title: "Testing legacy code: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Testing legacy code: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Why a reference and not expectations

When there are many undocumented rules, listing expectations by hand is impossible. Generate many inputs, including threshold edges, and compare the whole output. Non-deterministic parts (date, id, order) are normalised or replaced.

## If a bug is found

A characterization test will pin it too. Do not fix it silently: open a task and change behaviour in a separate commit, updating the reference deliberately.

## Where to stop

Only what is going to change is covered. Full coverage of an old system rarely pays off.

## Reference

| Task | Means |
|---|---|
| pin output | golden master, ApprovalTests, `syrupy`, `Verify` (.NET) |
| replace time | a parameter, `TimeProvider`, a seam |
| replace a module | `monkeypatch`, `patch` |
| find execution paths | coverage |
| check the protection | mutation testing |
| compare old and new | a parallel (shadow) run |

## Gotchas

### Gotcha 1. The reference is overwritten without looking

Updating a reference without reading the diff makes the test a dummy.

### Gotcha 2. Few inputs

Without values at threshold edges changes pass unnoticed.

### Gotcha 3. A big refactoring in one step

On a difference it is unclear what is to blame.

## Code review checklist

- [ ] There are behaviour tests before the change
- [ ] Inputs cover thresholds and empty cases
- [ ] The reference is read and under version control
- [ ] Edits for seams are minimal
- [ ] A behaviour change is a separate commit
- [ ] Steps are small

## Interview questions

**1. What is legacy code according to Feathers?**

<details><summary>Answer</summary>

Code without tests.

</details>

**2. What is a characterization test?**

<details><summary>Answer</summary>

A test describing the current behaviour.

</details>

**3. What is a golden master?**

<details><summary>Answer</summary>

A saved reference output to compare with.

</details>

**4. What is a seam?**

<details><summary>Answer</summary>

A place where behaviour can be replaced without editing that place.

</details>

**5. Trick: fix a found bug at once?**

<details><summary>Answer</summary>

No, separately and deliberately.

</details>

**6. What is a sprout method?**

<details><summary>Answer</summary>

New logic in a separate tested function.

</details>

**7. What to do with the current time in a reference?**

<details><summary>Answer</summary>

Replace it.

</details>

**8. How much to cover?**

<details><summary>Answer</summary>

What you change and what is around.

</details>

**9. How does git help?**

<details><summary>Answer</summary>

Small commits and fast rollback.

</details>

**10. How to check the quality of protection?**

<details><summary>Answer</summary>

With mutations or a deliberate breakage.

</details>

## Cheat sheet

```text
1 pin behaviour  2 find a seam  3 refactor in small steps
golden master: record -> read -> commit -> compare
behaviour change = separate commit
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Michael Feathers: Working Effectively with Legacy Code](https://www.oreilly.com/library/view/working-effectively-with/0131177052/)
- [Martin Fowler: Legacy Seam](https://martinfowler.com/bliki/LegacySeam.html)
- [ApprovalTests](https://approvaltests.com/)
