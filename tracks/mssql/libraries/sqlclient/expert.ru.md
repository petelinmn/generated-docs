---
title: "Microsoft.Data.SqlClient: экспертная теория"
lang: ru
track: mssql
kind: library
doc: expert
slug: sqlclient
part: 2
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Microsoft.Data.SqlClient: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Повторы

Есть настраиваемая логика повторов на соединении и командах:

```csharp
c.RetryLogicProvider = SqlConfigurableRetryFactory.CreateExponentialRetryProvider(
    new SqlRetryLogicOption
    {
        NumberOfTries = 3,
        DeltaTime = TimeSpan.FromSeconds(1),
        MaxTimeInterval = TimeSpan.FromSeconds(5),
    });
```

Повторяйте только то, что безопасно выполнить дважды.

## Типы параметров

Задавайте тип и размер явно. `AddWithValue` выводит тип из значения: строка станет `nvarchar`, и сравнение с `varchar`-столбцом может отключить [поиск по индексу](../../modules/05-indexes/advanced.ru.md); разные длины строк плодят разные планы.

## Подвохи

- `localhost` и `127.0.0.1` могут вести к разным процессам.
- `Encrypt=True` по умолчанию: старые строки подключения к серверу без доверенного сертификата перестают работать.
- Забытое закрытие читателя или соединения исчерпывает пул.
- После таймаута соединение остаётся открытым, но состояние транзакции нужно проверить.

## Компромиссы

| Выбор | Когда |
|---|---|
| чистый SqlClient | максимум контроля, TVP, bulk |
| [Dapper](../dapper/overview.ru.md) | свой SQL без ручного маппинга |
| [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md) | модель, миграции, LINQ |

## Вопросы с собеседований

**1. Как работает пул?**

<details><summary>Ответ</summary>

Переиспользует соединения по строке подключения.

</details>

**2. Зачем параметры?**

<details><summary>Ответ</summary>

Защита от инъекций и повторное использование планов.

</details>

**3. Чем плох `AddWithValue`?**

<details><summary>Ответ</summary>

Тип и длина выводятся из значения.

</details>

**4. Таймаут по умолчанию для команды?**

<details><summary>Ответ</summary>

30 секунд.

</details>

**5. Как быстро вставить 100 тысяч строк?**

<details><summary>Ответ</summary>

`SqlBulkCopy` или табличный параметр.

</details>

**6. Что в `SqlException.Number` при deadlock?**

<details><summary>Ответ</summary>

1205\.

</details>

**7. Нужно ли передавать транзакцию команде?**

<details><summary>Ответ</summary>

Да.

</details>

**8. Подвох: безопасно ли повторять `INSERT` после обрыва?**

<details><summary>Ответ</summary>

Неизвестно, выполнился ли он; нужна идемпотентность.

</details>

**9. Что такое MARS?**

<details><summary>Ответ</summary>

Несколько активных наборов результатов на соединении; по умолчанию выключено.

</details>

**10. Почему не держать одно соединение на приложение?**

<details><summary>Ответ</summary>

Оно не рассчитано на параллельное использование.

</details>

## Шпаргалка

- `await using`.
- Параметры с типом и размером.
- Транзакцию — в команду.

## Источники

- [Configurable retry logic](https://learn.microsoft.com/sql/connect/ado-net/configurable-retry-logic)
- [SqlParameterCollection.AddWithValue](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlparametercollection.addwithvalue)

## Связанные материалы

- [Производительность](../../modules/09-performance-plans/overview.ru.md)
