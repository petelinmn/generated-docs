---
title: "Проектирование для тестируемости: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 14-designing-for-testability
part: 3
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Проектирование для тестируемости: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Что делает код нетестируемым

Тест должен быть быстрым и повторяемым. Код, который читает `DateTime.Now`, случайное число, сеть или файл, даёт разный результат при каждом запуске. Такая зависимость **скрыта**: она не видна в сигнатуре. Тест не может её контролировать.

| Скрытая зависимость | Почему мешает | Как выставить |
|---|---|---|
| Текущее время | результат зависит от часа | передать часы |
| Случайность | непредсказуемый результат | передать генератор |
| Сеть, база, файлы | медленно, нестабильно | интерфейс или функция |
| Глобальное состояние | тесты влияют друг на друга | передать зависимость |

## Шов: часы как параметр

**Шов** (seam) — точка, где можно подменить поведение без правки кода. Простейший шов — параметр. Класс `Greeter` зависит от текущего часа скрыто; `TestableGreeter` получает часы снаружи, и тест задаёт нужное время:
```csharp
// Hidden dependency on the clock: the result depends on when the test runs
public class Greeter
{
    public string Hello() => DateTime.Now.Hour < 12 ? "good morning" : "good afternoon";
}

// A seam: the clock is passed in, so a test controls it
public class TestableGreeter(Func<DateTime> now)
{
    public string Hello() => now().Hour < 12 ? "good morning" : "good afternoon";
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new TestableGreeter(() => new DateTime(2026, 1, 1, 9, 0, 0)).Hello());
        Console.WriteLine(new TestableGreeter(() => new DateTime(2026, 1, 1, 15, 0, 0)).Hello());
    }
}
```

```python
from datetime import datetime

# Hidden dependency on the clock: the result depends on when the test runs
class Greeter:
    def hello(self): return "good morning" if datetime.now().hour < 12 else "good afternoon"

# A seam: the clock is passed in, so a test controls it
class TestableGreeter:
    def __init__(self, now): self.now = now
    def hello(self): return "good morning" if self.now().hour < 12 else "good afternoon"

print(TestableGreeter(lambda: datetime(2026, 1, 1, 9)).hello())
print(TestableGreeter(lambda: datetime(2026, 1, 1, 15)).hello())
```

```text
good morning
good afternoon
```

Один и тот же код проверен для утра и дня, независимо от времени запуска. В .NET для этого есть готовая абстракция `TimeProvider`; идея та же.

## Тестовые двойники

**Тестовый двойник** (test double) — подмена зависимости в тесте. Основные виды:

| Вид | Что делает | Когда |
|---|---|---|
| Заглушка (stub) | возвращает заранее заданный ответ | нужно подставить результат |
| Шпион (spy) | записывает вызовы, чтобы их проверить | важно, что было вызвано |
| Подделка (fake) | упрощённая рабочая реализация (например, словарь вместо БД) | нужен рабочий, но лёгкий аналог |
| Мок (mock) | двойник с заранее заданными ожиданиями вызовов | проверка протокола взаимодействия |

Пример с заглушкой и шпионом для отправки почты:
```csharp
public interface IMailer { bool Send(string to, string text); }

public class Signup(IMailer mailer)
{
    public string Register(string email)
    {
        if (!email.Contains('@')) return "invalid";
        return mailer.Send(email, "welcome") ? "registered" : "mail failed";
    }
}

public class StubMailer(bool ok) : IMailer              // stub: returns a canned answer
{ public bool Send(string to, string text) => ok; }

public class SpyMailer : IMailer                        // spy: records the calls
{
    public List<string> Sent = new();
    public bool Send(string to, string text) { Sent.Add(to); return true; }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new Signup(new StubMailer(false)).Register("a@x.io"));
        var spy = new SpyMailer();
        Console.WriteLine(new Signup(spy).Register("b@x.io"));
        new Signup(spy).Register("oops");
        Console.WriteLine($"spy saw: {string.Join(",", spy.Sent)}");
    }
}
```

```python
class Signup:
    def __init__(self, mailer): self.mailer = mailer
    def register(self, email):
        if "@" not in email: return "invalid"
        return "registered" if self.mailer.send(email, "welcome") else "mail failed"

class StubMailer:                                   # stub: returns a canned answer
    def __init__(self, ok): self.ok = ok
    def send(self, to, text): return self.ok

class SpyMailer:                                    # spy: records the calls
    def __init__(self): self.sent = []
    def send(self, to, text): self.sent.append(to); return True

print(Signup(StubMailer(False)).register("a@x.io"))
spy = SpyMailer()
print(Signup(spy).register("b@x.io"))
Signup(spy).register("oops")
print(f"spy saw: {','.join(spy.sent)}")
```

```text
mail failed
registered
spy saw: b@x.io
```

Заглушка `StubMailer(false)` проверяет ветку «письмо не ушло». Шпион видит, что письмо ушло только на допустимый адрес: на `"oops"` отправки не было. Тест проверяет **поведение** (кому отправлено), а не внутренности `Signup`.

## Типичные ошибки новичков

- ❌ `DateTime.Now` и `random` прямо в логике → ✅ передавать часы и генератор.
- ❌ Двойник на каждую зависимость, даже простую → ✅ двойник там, где зависимость медленная или недетерминированная.
- ❌ Проверка того, как вызваны приватные методы → ✅ проверка результата и наблюдаемых эффектов.
- ❌ Глобальное состояние между тестами → ✅ новое окружение на каждый тест.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [07 · Внедрение зависимостей](../07-dependency-injection/basics.ru.md)
- В C#: [Модульное тестирование](../../../csharp/modules/16-testing-unit/basics.ru.md)

## Источники

- [TimeProvider Class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider)
- [Unit testing best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
- [TestDouble (Fowler)](https://martinfowler.com/bliki/TestDouble.html)
- [Mocks Aren't Stubs (Fowler)](https://martinfowler.com/articles/mocksArentStubs.html)
