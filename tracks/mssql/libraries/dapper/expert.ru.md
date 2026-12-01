---
title: "Dapper: экспертная теория"
lang: ru
track: mssql
kind: library
doc: expert
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Dapper: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Dapper строит и кэширует код отображения для сочетания запроса и типов. Поэтому динамически склеенный SQL с вписанными значениями раздувает кэш и открывает инъекции — используйте параметры.

## Подвохи

- Строковый параметр по умолчанию передаётся как `nvarchar`; для `varchar`-столбца используйте `DbString { IsAnsi = true }`.
- Транзакцию нужно передать параметром `transaction:`.
- `IN @ids` разворачивается в отдельные параметры: большие списки лучше передавать табличным параметром.
- `QuerySingleAsync` бросает `InvalidOperationException`, если строк несколько.

## Компромиссы

| | Dapper | EF Core |
|---|---|---|
| SQL | пишете вы | генерируется из LINQ |
| изменения объектов | не отслеживаются | отслеживаются |
| миграции | нет | есть |

## Вопросы с собеседований

**1. Что такое микро-ORM?**

<details><summary>Ответ</summary>

Отображение результатов без модели и отслеживания.

</details>

**2. Защищает ли Dapper от инъекций?**

<details><summary>Ответ</summary>

Только если значения передаются параметрами.

</details>

**3. `Single` против `First`?**

<details><summary>Ответ</summary>

Первый требует единственности.

</details>

**4. Как передать список?**

<details><summary>Ответ</summary>

`IN @ids` или табличный параметр.

</details>

**5. Буферизован ли `QueryAsync`?**

<details><summary>Ответ</summary>

Да по умолчанию.

</details>

**6. Что такое `splitOn`?**

<details><summary>Ответ</summary>

Граница между объектами в строке.

</details>

**7. Кто открывает соединение?**

<details><summary>Ответ</summary>

Dapper, если оно закрыто.

</details>

**8. Подвох: `ExecuteAsync` с массивом — это bulk?**

<details><summary>Ответ</summary>

Нет, команда выполняется для каждого элемента; для объёмов берите `SqlBulkCopy`.

</details>

**9. Где транзакция?**

<details><summary>Ответ</summary>

Параметр `transaction`.

</details>

**10. Когда выбрать EF Core?**

<details><summary>Ответ</summary>

Когда нужны модель, отслеживание и миграции.

</details>

## Шпаргалка

- Только параметры.
- Метод по ожидаемому числу строк.
- Большие объёмы — не через `ExecuteAsync`.

## Источники

- [Dapper README](https://github.com/DapperLib/Dapper)

## Связанные материалы

- [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
