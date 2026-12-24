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
status: draft
updated: 2026-12-24
---

# Проектирование для тестируемости: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Тест должен быть быстрым и повторяемым. Код, который читает текущее время, случайное число, сеть или файл, даёт разный результат при каждом запуске, а его зависимость скрыта в теле функции. Модуль показывает, как сделать такие зависимости видимыми — через швы (seams), параметры и интерфейсы — и как заменять настоящие объекты тестовыми двойниками; сквозной сценарий на приветствии по времени суток, купонах и платёжном шлюзе показывает заглушку, шпиона и имитацию сбоя. Опирается на внедрение зависимостей из [модуля 07](../07-dependency-injection/basics.ru.md) (параметр или конструктор как шов) и на рефакторинг из [модуля 08](../08-code-smells-and-refactoring/basics.ru.md); сами тесты на pytest описаны в [тестировании на Python](../../../python/modules/12-testing-pytest/basics.ru.md).

К концу модуля читатель умеет:

- найти скрытую зависимость, мешающую тесту;
- сделать шов: передать часы или генератор параметром;
- выбрать заглушку, шпиона или имитацию сбоя;
- понять, когда тест использует реальную зависимость по ошибке.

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

## Аналогия: тренажёр вместо самолёта

Пилота учат на тренажёре: время суток, погоду и отказ двигателя можно задать по желанию, и ничего не разобьётся. Настоящий самолёт — реальная сеть и реальные деньги; тренажёр — тестовый двойник. Шов — то место, где вместо рычагов настоящего самолёта подключают рычаги тренажёра.

```mermaid
flowchart LR
    T[test] --> C[checkout]
    C --> G{gateway}
    G --> S[Stub: canned answer]
    G --> Y[Spy: records calls]
    G --> F[Failing: simulates error]
    G -.production.-> R[real gateway]
```

## Сценарий: время, случайность и платёжный шлюз

`greet_hidden` читает часы напрямую, `greet` принимает функцию `now` с реальным значением по умолчанию. `pick_coupon` принимает генератор случайных чисел. `StubGateway`, `SpyGateway` и `FailingGateway` заменяют настоящий `Gateway`, который обращается к сети. Скрипт `testable.py` использует только стандартную библиотеку (Python 3.13):

```python
import random
from datetime import datetime

# Hidden dependency: result depends on when the test runs.
def greet_hidden():
    return "morning" if datetime.now().hour < 12 else "afternoon"

# Seam: the clock is a parameter with a production default.
def greet(now=datetime.now):
    return "morning" if now().hour < 12 else "afternoon"
print("test 9h:", greet(lambda: datetime(2030, 1, 1, 9)), "| 15h:", greet(lambda: datetime(2030, 1, 1, 15)))

# Randomness behind a seam.
def pick_coupon(rng): return f"SAVE{rng.randint(10, 99)}"
print("seeded:", pick_coupon(random.Random(1)), pick_coupon(random.Random(1)))

# Test doubles for a payment gateway.
class Gateway:
    def charge(self, cents): raise RuntimeError("real network")
class StubGateway:                 # returns canned answers
    def charge(self, cents): return "ok"
class SpyGateway:                  # records calls
    def __init__(self): self.calls = []
    def charge(self, cents): self.calls.append(cents); return "ok"
class FailingGateway:              # simulates a failure
    def charge(self, cents): raise ConnectionError("down")

def checkout(gateway, cents):
    try:
        return gateway.charge(cents)
    except ConnectionError:
        return "retry later"
print("stub:", checkout(StubGateway(), 500))
spy = SpyGateway(); checkout(spy, 500); checkout(spy, 700)
print("spy:", spy.calls)
print("failure path:", checkout(FailingGateway(), 500))
try: checkout(Gateway(), 500)
except RuntimeError as e: print("real one in a test:", e)
```

```text
test 9h: morning | 15h: afternoon
seeded: SAVE27 SAVE27
stub: ok
spy: [500, 700]
failure path: retry later
real one in a test: real network
```

### Разбор

- Шов с часами: параметр `now` позволяет в тесте подставить любое время, поэтому `9` часов даёт `morning`, а `15` — `afternoon` независимо от того, когда запущен тест. В рабочем коде параметр не передают, и используется `datetime.now`.
- Случайность: два генератора с одним зерном (`random.Random(1)`) дают один купон `SAVE27`, поэтому результат воспроизводим. Это общий приём для чего угодно недетерминированного.
- Двойники: заглушка возвращает готовый ответ (`stub: ok`), шпион запоминает вызовы (`spy: [500, 700]`) и позволяет проверить, что именно отправлено, а `FailingGateway` вызывает путь ошибки, который с настоящей сетью воспроизвести трудно (`failure path: retry later`).
- Последняя строка (`real one in a test: real network`) показывает цену ошибки: если в тест попал настоящий шлюз, тест падает или, что хуже, обращается к настоящей системе. Поэтому зависимость нужно передавать явно, а не создавать внутри.

## Когда что использовать

| Двойник | Что делает | Когда брать |
|---|---|---|
| заглушка (stub) | возвращает готовые ответы | нужен результат зависимости |
| шпион (spy) | запоминает вызовы | нужно проверить, что отправлено |
| имитация сбоя | выбрасывает ошибку | проверка обработки ошибок |
| подделка (fake) | упрощённая рабочая реализация, например база в памяти | нужно поведение, но без инфраструктуры |
| настоящая зависимость | реальная система | интеграционный тест, отдельный от юнит-тестов |

Сравнение: готовые библиотеки подмен (`unittest.mock`, `freezegun` для времени) удобны, но скрывают шов: явный параметр виден читателю и работает без магии. Интеграционные тесты с настоящей базой и сетью всё равно нужны, но их запускают отдельно и помечают.

## Попробуйте сами

1. Вызовите `greet` с часом `12`. Что вернётся и почему это важно проверить?
2. Создайте `random.Random(2)` вместо `Random(1)`. Изменится ли купон?
3. Чем шпион отличается от заглушки в проверке `checkout`?

<details>
<summary>Ответы</summary>

1. Вернётся `afternoon`: условие `hour < 12` на границе ложно. Граничные значения — первое, что стоит проверять; именно шов позволяет задать их точно.
2. Да, получится `SAVE17`: другое зерно даёт другую последовательность. Зерно фиксирует результат, а не отключает случайность.
3. Заглушка отвечает, но ничего не запоминает: по ней проверяется возвращаемое значение. Шпион записывает вызовы и позволяет проверить, что в шлюз ушла сумма `500` ровно один раз.

</details>

## Итоги

- Скрытая зависимость — время, случайность, сеть, файлы, глобальное состояние — мешает тесту.
- Шов — параметр, конструктор или интерфейс, через который поведение подменяется без правки кода.
- Заглушка отвечает, шпион запоминает, имитация сбоя проверяет путь ошибки.
- Тест не должен случайно обращаться к настоящей системе.

**Дальше:** код проектируется проверяемым; как проектировать интерфейс программы для других программ — ресурсы, методы и статус-коды — в модуле [«REST-архитектура»](../15-rest-architecture/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [07 · Внедрение зависимостей](../07-dependency-injection/basics.ru.md)
- В C#: [Модульное тестирование](../../../csharp/modules/16-testing-unit/basics.ru.md)

## Источники

- [TimeProvider Class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider)
- [Unit testing best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
- [TestDouble (Fowler)](https://martinfowler.com/bliki/TestDouble.html)
- [Mocks Aren't Stubs (Fowler)](https://martinfowler.com/articles/mocksArentStubs.html)
