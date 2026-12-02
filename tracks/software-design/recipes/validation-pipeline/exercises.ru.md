---
title: "Упражнения: конвейер валидации"
lang: ru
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

# Упражнения: конвейер валидации

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на [минимальное решение](basics.ru.md).

## 1. 🟢 Правило длины имени

**Задача:** добавьте в конвейер правило «имя от 2 до 20 символов» и проверьте имена `"A"`, `"Ann"`.

**Ожидаемый результат:** для `"A"` одна ошибка, для `"Ann"` — ноль.

<details><summary>Подсказка</summary>

Правило возвращает сообщение или `None`.

</details>

<details><summary>Решение</summary>

```python
rules = [lambda name: None if 2 <= len(name) <= 20 else "name must be 2-20 characters"]

def validate(value):
    return [e for e in (r(value) for r in rules) if e]

print(validate("A"), validate("Ann"))   # ['name must be 2-20 characters'] []
```

</details>

## 2. 🟡 Остановка на критической ошибке

**Задача:** сделайте так, чтобы при пустой почте остальные правила не выполнялись.

**Ожидаемый результат:** для пустой почты только одна ошибка.

<details><summary>Подсказка</summary>

Проверьте обязательное правило первым и верните сразу.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Предупреждения и ошибки

**Задача:** добавьте серьёзность. Результат `valid` должен быть истинным, если есть только предупреждения.

**Ожидаемый результат:** `valid=True` при одном предупреждении, `False` при ошибке.

<details><summary>Подсказка</summary>

`valid = not any(severity == "error" ...)`.

</details>

<details><summary>Решение</summary>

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
