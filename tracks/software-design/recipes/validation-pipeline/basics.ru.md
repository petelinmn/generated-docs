---
title: "Конвейер валидации: минимальное решение"
lang: ru
track: software-design
kind: recipe
doc: basics
slug: validation-pipeline
part: 2
tags: [validation,chain-of-responsibility,pipeline,rules,fail-fast,severity]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Конвейер валидации: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Задача

Проверить регистрацию: почта содержит `@`, пароль не короче восьми символов, возраст не меньше 18. Показать пользователю все ошибки сразу.

## Правила как функции

Правило — функция, которая возвращает сообщение об ошибке или ничего. Список правил — это и есть конвейер. Можно собрать все ошибки или остановиться на первой:
```csharp
public record SignUp(string Email, string Password, int Age);

public static class Demo
{
    // A rule is a function: it returns an error message or null
    static readonly List<Func<SignUp, string?>> Rules = new()
    {
        s => s.Email.Contains('@') ? null : "email must contain '@'",
        s => s.Password.Length >= 8 ? null : "password must be at least 8 characters",
        s => s.Age >= 18 ? null : "age must be 18 or more",
    };

    static List<string> Validate(SignUp s) =>
        Rules.Select(r => r(s)).Where(e => e is not null).Select(e => e!).ToList();      // collect all errors

    static string? FirstError(SignUp s) => Rules.Select(r => r(s)).FirstOrDefault(e => e is not null);   // fail fast

    public static void Run()
    {
        var bad = new SignUp("ann.example.com", "123", 16);
        Console.WriteLine($"all errors:  {string.Join(" | ", Validate(bad))}");
        Console.WriteLine($"first error: {FirstError(bad)}");
        Console.WriteLine($"valid input: {Validate(new SignUp("a@x.io", "longenough", 30)).Count} errors");
    }
}
```

```python
from dataclasses import dataclass

@dataclass
class SignUp:
    email: str
    password: str
    age: int

# A rule is a function: it returns an error message or None
rules = [
    lambda s: None if "@" in s.email else "email must contain '@'",
    lambda s: None if len(s.password) >= 8 else "password must be at least 8 characters",
    lambda s: None if s.age >= 18 else "age must be 18 or more",
]

def validate(s):                                                  # collect all errors
    return [e for e in (r(s) for r in rules) if e]

def first_error(s):                                               # fail fast
    return next((e for e in (r(s) for r in rules) if e), None)

bad = SignUp("ann.example.com", "123", 16)
print(f"all errors:  {' | '.join(validate(bad))}")
print(f"first error: {first_error(bad)}")
print(f"valid input: {len(validate(SignUp('a@x.io', 'longenough', 30)))} errors")
```

```text
all errors:  email must contain '@' | password must be at least 8 characters | age must be 18 or more
first error: email must contain '@'
valid input: 0 errors
```

- Невалидный ввод дал три ошибки сразу (`Validate`) или одну (`FirstError`).
- Добавить правило — добавить функцию в список; существующие правила не меняются ([OCP](../../modules/01-solid/basics.ru.md)).
- Валидный ввод дал ноль ошибок.

## Типичные ошибки новичков

- ❌ Бросать исключение на первой ошибке, когда нужен полный список → ✅ возвращать список замечаний.
- ❌ Одно большое правило на всё → ✅ маленькие независимые.
- ❌ Правила, которые меняют данные → ✅ правила только читают.
- ❌ Сообщения без указания поля → ✅ замечание знает своё поле (см. [следующий уровень](advanced.ru.md)).

## Связанные материалы

- Дальше: [для продакшена](advanced.ru.md)
- Паттерн: [06 · Chain of Responsibility](../../modules/06-behavioral-patterns-2/basics.ru.md)

## Источники

- [Chain of Responsibility (Refactoring.Guru)](https://refactoring.guru/design-patterns/chain-of-responsibility)
- [Func delegates — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)
- [Defining functions — Python tutorial](https://docs.python.org/3/tutorial/controlflow.html#defining-functions)
