---
title: "Платёжная система: экспертная теория"
lang: ru
track: system-design
kind: recipe
doc: expert
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Платёжная система: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Сверка

Даже при идеальном коде записи расходятся: потерянные уведомления, ручные операции у провайдера, ошибки. Регулярно сравнивайте свои записи с отчётом:

```csharp
public static class Reconciliation
{
    public static IReadOnlyList<Difference> Compare(IEnumerable<Record> ours, IEnumerable<Record> theirs)
    {
        var mine = ours.ToDictionary(r => r.Reference, r => r.AmountCents);
        var report = theirs.ToDictionary(r => r.Reference, r => r.AmountCents);

        return mine.Keys.Union(report.Keys)
            .Order(StringComparer.Ordinal)
            .Select(k => new Difference(
                k,
                mine.TryGetValue(k, out var a) ? a : null,
                report.TryGetValue(k, out var b) ? b : null))
            .Where(d => d.Ours != d.Theirs)
            .ToList();
    }
}
```

[Ex04_Reconciliation.cs](code/Examples/Ex04_Reconciliation.cs)

Расхождение — это задача на разбор, а не повод молча исправить свои данные.

## Масштаб и конкуренция

Баланс, пересчитываемый по всем записям, не масштабируется: ведут снимки или строку баланса, обновляемую той же транзакцией. Горячий счёт (например, площадки) разбивают на несколько подсчетов.

## Отказы

| Отказ | Реакция |
|---|---|
| ответ провайдера потерян | статус «неизвестно», запрос статуса с тем же ключом |
| webhook не пришёл | опрос и сверка |
| webhook пришёл дважды | машина состояний и уникальный `transaction_id` |
| база недоступна | не принимать платёж: лучше отказать, чем потерять |

## Вопросы с собеседований

**1. Как не списать дважды?**

<details><summary>Ответ</summary>

Ключ идемпотентности на всех участках, включая вызов провайдера; уникальные индексы.

</details>

**2. Почему двойная запись?**

<details><summary>Ответ</summary>

Деньги не появляются и не исчезают; расхождение сразу видно.

</details>

**3. Что делать при таймауте?**

<details><summary>Ответ</summary>

Не считать отказом; выяснить статус.

</details>

**4. Подвох: нужна ли сверка, если есть webhook?**

<details><summary>Ответ</summary>

Да.

</details>

## Связанные материалы

- [Распределённые транзакции](../../modules/10-distributed-transactions/overview.ru.md)
- [Безопасность](../../modules/15-security-architecture/overview.ru.md)

## Источники

- [PCI Security Standards Council](https://www.pcisecuritystandards.org/)
