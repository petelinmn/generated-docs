---
title: "Проектирование для тестируемости: продвинутый уровень"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 14-designing-for-testability
part: 3
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Проектирование для тестируемости: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Чистые функции и функциональное ядро

**Чистая функция** возвращает результат только по аргументам и ничего не меняет вовне. Её тестируют без двойников. Идея **«функциональное ядро, императивная оболочка»** (functional core, imperative shell): правила собраны в чистом ядре, а чтение, запись и печать — в тонкой оболочке по краям:
```csharp
// Functional core: pure decision, no I/O, trivially testable
public record Item(string Name, decimal Price);

public static class Demo
{
    static decimal Total(IEnumerable<Item> items, bool vip)
    {
        var sum = items.Sum(i => i.Price);
        return vip ? sum * 0.9m : sum;
    }

    // Imperative shell: reads input and prints, contains no rules
    public static void Run()
    {
        var items = new[] { new Item("a", 10m), new Item("b", 30m) };
        Console.WriteLine($"regular: {Total(items, false)}");
        Console.WriteLine($"vip: {Total(items, true)}");
    }
}
```

```python
# Functional core: pure decision, no I/O, trivially testable
def total(prices, vip):
    s = sum(prices)
    return s * 0.9 if vip else s

# Imperative shell: reads input and prints, contains no rules
prices = [10, 30]
print(f"regular: {total(prices, False)}")
print(f"vip: {total(prices, True)}")
```

```text
regular: 40
vip: 36.0
```

`Total` проверяется одним вызовом с готовыми данными, без базы и без часов. Вывод Python отличается типом числа (`36.0`): `0.9` даёт `float`. Так устроены и [порты и адаптеры](../10-architectural-patterns/advanced.ru.md): ядро не знает о вводе-выводе.

## Что подменять, а что нет

| Зависимость | Подход |
|---|---|
| Время, случайность | подмена за швом |
| Внешняя служба по сети | двойник или тестовый сервер |
| База данных | подделка для логики, настоящая БД в интеграционном тесте |
| Ваша чистая логика | не подменять: вызывать напрямую |
| Типы стандартной библиотеки (список, строка) | не подменять |

Правило: **подменяйте границы системы, а не собственные классы.** Двойник внутреннего класса связывает тест с реализацией.

## Пирамида тестов

| Уровень | Скорость | Количество | Что проверяет |
|---|---|---|---|
| Модульные | миллисекунды | много | логику класса или функции |
| Интеграционные | секунды | меньше | стыки с БД, сетью |
| Сквозные | десятки секунд | мало | сценарий целиком |

Чем выше доля логики в чистом ядре, тем больше быстрых модульных тестов и меньше медленных.

## Мок или подделка

- **Мок** фиксирует ожидания вызовов и ломается при рефакторинге, который не меняет поведение.
- **Подделка** (например, репозиторий в памяти) проверяет результат и устойчива к изменению реализации.

Для зависимостей с состоянием (репозиторий, очередь) предпочитайте подделку; для проверки факта вызова внешнего эффекта достаточно шпиона ([09](../09-data-access-patterns/advanced.ru.md)).

## Как выбрать

| Задача | Приём |
|---|---|
| Результат зависит от времени | часы за швом |
| Логика смешана с вводом-выводом | чистое ядро и тонкая оболочка |
| Нужно проверить вызов внешнего эффекта | шпион |
| Нужна замена хранилища | подделка в памяти |
| Нужно проверить стык с БД | интеграционный тест |

## Лучшие практики

- Выставляйте скрытые зависимости как параметры или интерфейсы.
- Держите правила в чистых функциях.
- Подменяйте границы системы, а не внутренние классы.
- Называйте тесты по поведению: «регистрация с неверной почтой отклонена».
- Один тест — одна причина падения.

## Частые ошибки

- ❌ Мок на каждый вызов → ✅ подделка или проверка результата.
- ❌ Тест повторяет код реализации → ✅ тест описывает поведение.
- ❌ Общее изменяемое состояние между тестами → ✅ изоляция.
- ❌ Двойник вместо интеграционного теста там, где важен стык → ✅ настоящая интеграция.

## Связанные материалы

- Раньше: [базовая теория](basics.ru.md), [07 · Внедрение зависимостей](../07-dependency-injection/advanced.ru.md), [10 · Архитектурные шаблоны](../10-architectural-patterns/advanced.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- В C#: [Модульное тестирование](../../../csharp/modules/16-testing-unit/advanced.ru.md), [Интеграционное тестирование](../../../csharp/modules/17-testing-integration/overview.ru.md)

## Источники

- [Mocks Aren't Stubs (Fowler)](https://martinfowler.com/articles/mocksArentStubs.html)
- [TestPyramid (Fowler)](https://martinfowler.com/bliki/TestPyramid.html)
- [Functional core, imperative shell (Destroy All Software)](https://www.destroyallsoftware.com/screencasts/catalog/functional-core-imperative-shell)
