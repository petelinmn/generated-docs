---
title: "Exercises: validation pipeline"
lang: en
track: software-design
kind: recipe
doc: exercises
slug: validation-pipeline
part: 2
tags: [validation,chain-of-responsibility,pipeline,rules,fail-fast,severity]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: validation pipeline

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the [minimal solution](basics.en.md).

## 1. 🟢 A name length rule

**Task:** add a rule "the name is 2 to 20 characters" to the pipeline and check the names `"A"` and `"Ann"`.

**Expected result:** one error for `"A"`, zero for `"Ann"`.

<details><summary>Hint</summary>

A rule returns a message or `None`.

</details>

<details><summary>Solution</summary>

```python
rules = [lambda name: None if 2 <= len(name) <= 20 else "name must be 2-20 characters"]

def validate(value):
    return [e for e in (r(value) for r in rules) if e]

print(validate("A"), validate("Ann"))   # ['name must be 2-20 characters'] []
```

</details>

## 2. 🟡 Stop at a critical error

**Task:** make the other rules not run when the email is empty.

**Expected result:** only one error for an empty email.

<details><summary>Hint</summary>

Check the required rule first and return at once.

</details>

<details><summary>Solution</summary>

```python
def validate(email, age):
    if not email:
        return ["email is required"]          # stop: other rules assume an email
    errors = []
    if "@" not in email: errors.append("email must contain '@'")
    if age < 18: errors.append("age must be 18 or more")
    return errors

print(validate("", 10))          # ['email is required']
print(validate("a.io", 10))      # ["email must contain '@'", 'age must be 18 or more']
```

</details>

## 3. 🔴 Warnings and errors

**Task:** add severity. The result `valid` must be true if there are only warnings.

**Expected result:** `valid=True` with one warning, `False` with an error.

<details><summary>Hint</summary>

`valid = not any(severity == "error" ...)`.

</details>

<details><summary>Solution</summary>

```python
def validate(password):
    issues = []
    if len(password) < 8: issues.append(("error", "too short"))
    elif password.isalpha(): issues.append(("warning", "add a digit"))
    return (not any(sev == "error" for sev, _ in issues)), issues

print(validate("abc"))        # (False, [('error', 'too short')])
print(validate("abcdefgh"))   # (True, [('warning', 'add a digit')])
```

</details>
