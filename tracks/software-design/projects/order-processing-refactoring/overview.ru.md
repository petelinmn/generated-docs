---
title: "Проект: рефакторинг системы заказов"
lang: ru
track: software-design
kind: project
doc: overview
slug: order-processing-refactoring
part: 3
tags: [refactoring,legacy-code,characterization-tests,strategy,dependency-injection,validation,domain-events]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-03
---

# Проект: рефакторинг системы заказов

🌐 **Русский** · [English](overview.en.md)

> Берём «комок грязи» — один статический метод, в котором лежат проверки, скидки, налоги, склад и письма, — и шаг за шагом превращаем его в проверяемый дизайн с паттернами. Поведение при этом не меняется ни на копейку.

**Закрепляет модули:** [01 · SOLID](../../modules/01-solid/overview.ru.md), [05 · Поведенческие паттерны, часть 1](../../modules/05-behavioral-patterns-1/overview.ru.md), [07 · Внедрение зависимостей](../../modules/07-dependency-injection/overview.ru.md), [08 · Запахи кода и рефакторинг](../../modules/08-code-smells-and-refactoring/overview.ru.md), [09 · Паттерны доступа к данным](../../modules/09-data-access-patterns/overview.ru.md), [12 · Антипаттерны](../../modules/12-anti-patterns/overview.ru.md), [14 · Проектирование для тестируемости](../../modules/14-designing-for-testability/overview.ru.md)
**Рецепты:** [Конвейер валидации](../../recipes/validation-pipeline/overview.ru.md)
**Время:** ~8–10 ч

## Исходный код

Язык выбирайте сами: C# или Python. Скопируйте исходник в `src/legacy` и не правьте его, пока не напишете тесты. Метод считает заказ: проверяет его, применяет скидку, налог и доставку, списывает остатки со склада и «отправляет» письмо.

```csharp
// The legacy order processor: static, global state, I/O inside, every rule in one method
public static class OrderProcessor
{
    public static List<string> Log = new();
    public static Dictionary<string, int> Stock = new() { ["book"] = 5, ["pen"] = 100 };

    public static decimal Process(string customerType, string country, List<(string sku, int qty, decimal price)> items, string email, bool express)
    {
        if (items.Count == 0) { Log.Add("error: empty order"); return -1; }
        decimal total = 0;
        foreach (var it in items)
        {
            if (!Stock.ContainsKey(it.sku) || Stock[it.sku] < it.qty) { Log.Add("error: no stock for " + it.sku); return -1; }
            total += it.price * it.qty;
        }
        if (customerType == "vip") total *= 0.8m;
        else if (customerType == "student") total *= 0.9m;
        else if (total > 100) total *= 0.95m;
        if (country == "DE") total *= 1.19m;
        else if (country == "FR") total *= 1.2m;
        else if (country == "US") total *= 1.07m;
        else { Log.Add("error: unsupported country " + country); return -1; }
        if (express) total += 15;
        else if (total < 50) total += 5;
        total = Math.Round(total, 2);
        foreach (var it in items) Stock[it.sku] -= it.qty;
        Log.Add($"mail to {email}: total {total}");
        return total;
    }
}

public static class Demo
{
    public static void Run()
    {
        var scenarios = new (string name, string type, string country, List<(string, int, decimal)> items, bool express)[]
        {
            ("regular small",  "regular", "DE", new() { ("pen", 2, 1.5m) }, false),
            ("regular big",    "regular", "FR", new() { ("book", 4, 30m) }, false),
            ("vip express",    "vip",     "US", new() { ("book", 1, 30m) }, true),
            ("student",        "student", "DE", new() { ("pen", 10, 2m) }, false),
            ("unknown country","regular", "JP", new() { ("pen", 1, 1m) }, false),
            ("no stock",       "regular", "DE", new() { ("book", 9, 30m) }, false),
        };
        foreach (var s in scenarios)
            Console.WriteLine($"{s.name,-16} -> {OrderProcessor.Process(s.type, s.country, s.items, "ann@x.io", s.express)}");
        Console.WriteLine($"stock after: book={OrderProcessor.Stock["book"]}, pen={OrderProcessor.Stock["pen"]}");
        foreach (var l in OrderProcessor.Log) Console.WriteLine("log: " + l);
    }
}
```

```python
# The legacy order processor: global state, I/O inside, every rule in one function
log = []
stock = {"book": 5, "pen": 100}

def process(customer_type, country, items, email, express):
    if not items:
        log.append("error: empty order"); return -1
    total = 0
    for sku, qty, price in items:
        if sku not in stock or stock[sku] < qty:
            log.append("error: no stock for " + sku); return -1
        total += price * qty
    if customer_type == "vip": total *= 0.8
    elif customer_type == "student": total *= 0.9
    elif total > 100: total *= 0.95
    if country == "DE": total *= 1.19
    elif country == "FR": total *= 1.2
    elif country == "US": total *= 1.07
    else:
        log.append("error: unsupported country " + country); return -1
    if express: total += 15
    elif total < 50: total += 5
    total = round(total, 2)
    for sku, qty, _ in items: stock[sku] -= qty
    log.append(f"mail to {email}: total {total}")
    return total

scenarios = [
    ("regular small",   "regular", "DE", [("pen", 2, 1.5)], False),
    ("regular big",     "regular", "FR", [("book", 4, 30)], False),
    ("vip express",     "vip",     "US", [("book", 1, 30)], True),
    ("student",         "student", "DE", [("pen", 10, 2)], False),
    ("unknown country", "regular", "JP", [("pen", 1, 1)], False),
    ("no stock",        "regular", "DE", [("book", 9, 30)], False),
]
for name, kind, country, items, express in scenarios:
    print(f"{name:<16} -> {process(kind, country, items, 'ann@x.io', express)}")
print(f"stock after: book={stock['book']}, pen={stock['pen']}")
for line in log: print("log: " + line)
```

Вывод — **эталон поведения**; новый код обязан выдавать те же числа (запуск C#):

```text
regular small    -> 8.57
regular big      -> 136.80
vip express      -> 40.68
student          -> 26.42
unknown country  -> -1
no stock         -> -1
stock after: book=0, pen=88
log: mail to ann@x.io: total 8.57
log: mail to ann@x.io: total 136.80
log: mail to ann@x.io: total 40.68
log: mail to ann@x.io: total 26.42
log: error: unsupported country JP
log: error: no stock for book
```

Python печатает те же суммы, но `136.8` вместо `136.80`: это формат чисел, а не расхождение логики.

## Требования

### Обязательные

- Поведение не меняется: все эталонные сценарии дают прежние результаты, остатки и сообщения журнала.
- Тесты-характеризации написаны **до** рефакторинга и проходят на старом коде.
- Правила (валидация, скидка, налог, доставка) вынесены в отдельные части, каждая тестируется отдельно.
- Склад, письма и время недоступны правилам напрямую: они подключены через интерфейсы.
- Ошибки не кодируются числом `-1`: используется явный результат или исключение.
- Нет статического изменяемого состояния.

### Дополнительные

- Новая страна или тип клиента добавляется без правки существующих правил.
- Письмо отправляется доменным событием после успешного сохранения.
- Заказ с двумя строками одного товара обрабатывается корректно (см. подсказки).
- Конвейер валидации собирает все ошибки, а не только первую.
- Те же шаги выполнены на втором языке.

## Архитектура

Цель рефакторинга — ядро без ввода-вывода и тонкая оболочка, как в [портах и адаптерах](../../modules/10-architectural-patterns/overview.ru.md):

```mermaid
flowchart LR
    Client[Вызывающий код] --> Service[OrderService]
    Service --> Validation[Конвейер валидации]
    Service --> Pricing[Расчёт цены]
    Pricing --> Discount[Стратегии скидок]
    Pricing --> Tax[Стратегии налога]
    Pricing --> Shipping[Правило доставки]
    Service --> Stock[(Склад: интерфейс)]
    Service --> Events[Доменное событие OrderPlaced]
    Events --> Mailer[Письма: интерфейс]
```

## Этапы

1. **Зафиксируйте поведение.** Напишите тесты-характеризации по эталонным сценариям (суммы, остатки, журнал), включая сценарии с ошибками. Запустите их на старом коде ([08](../../modules/08-code-smells-and-refactoring/advanced.ru.md)).
2. **Найдите запахи.** Выпишите 6–8 запахов и антипаттернов (магические числа, `-1`, статика, божественный метод, строки вместо типов).
3. **Введите типы.** Замените строки типов клиента и страны перечислениями или объектами-значениями, деньги — типом денег, `-1` — результатом.
4. **Вынесите расчёт.** Выделите чистые функции цены: скидка, налог, доставка. Тесты остаются зелёными.
5. **Стратегии.** Скидки и налоги — через [Strategy](../../modules/05-behavioral-patterns-1/overview.ru.md): новый тип или страна — новая запись.
6. **Конвейер валидации.** Вынесите проверки в правила ([рецепт](../../recipes/validation-pipeline/overview.ru.md)).
7. **Порты и внедрение зависимостей.** Склад и письма — интерфейсы; соберите объекты в одном месте ([07](../../modules/07-dependency-injection/overview.ru.md)); в тестах используйте подделки ([14](../../modules/14-designing-for-testability/overview.ru.md)).
8. **События.** Письмо отправляется по событию `OrderPlaced` после списания остатков.
9. **Обзор.** Пройдитесь по [антипаттернам](../../modules/12-anti-patterns/overview.ru.md): что осталось, что добавили лишнего.

## Критерии готовности

- Тесты-характеризации проходят на старом и на новом коде.
- Все правила покрыты отдельными тестами; подделки заменяют склад и письма.
- Нет статических изменяемых полей, `-1` и строк-«типов».
- В `README.md` описаны шаги рефакторинга и принятые решения.
- Добавление страны или скидки не требует правки существующих файлов с правилами (проверьте на практике).

## Подсказки

<details><summary>С чего начать тесты</summary>

Подставьте в тест те же аргументы, что в эталонных сценариях, и сверьте итог, остатки и журнал. Сброс общего состояния между тестами нужен: старый код хранит остатки глобально, и результат сценариев зависит от порядка.

</details>

<details><summary>Какие странности есть в старом поведении</summary>

Здесь перечислено только то, что видно из кода: большая скидка 5 % применяется только обычным клиентам и только при сумме строго больше 100; доставка 5 добавляется после налога и только без экспресса; экспресс стоит 15 и заменяет эту надбавку; остатки проверяются построчно, поэтому две строки одного товара могут «уйти в минус» (проверено: две строки по 3 `book` при остатке 5 дали заказ и остаток `-1`). Эти странности — часть эталона: сначала сохраните их, исправляйте отдельным коммитом.

</details>

<details><summary>Как не потерять поведение при замене строк</summary>

Сначала введите перечисление и преобразование из строки на границе, а правила оставьте прежними. Только потом разносите правила по стратегиям.

</details>

<details><summary>Деньги и округление</summary>

C# использует `decimal`, Python в исходнике — `float`. Округление до двух знаков происходит один раз в конце; если округлить раньше, суммы разойдутся с эталоном. В Python для денег подойдёт `decimal.Decimal`, но проверьте, что эталонные суммы совпали.

</details>

## Решение

Ваш код — в [src/](src/).
