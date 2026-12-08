---
title: "06 · Базы данных: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-08
---

# 06 · Базы данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Подключения и идентичность

- Подключайтесь через [managed identity](../02-identity-and-access/basics.ru.md) и аутентификацию Entra ID вместо пароля в строке подключения.
- Используйте пул соединений и не открывайте соединение на всё время жизни приложения.
- `CosmosClient` рассчитан на один экземпляр на приложение.
- Закрывайте публичный доступ и используйте [private endpoint](../05-networking/advanced.ru.md).

> ⚠️ Проверить: 

## Моделирование данных в Cosmos DB

- Сначала выпишите запросы, потом выбирайте ключ и форму документов.
- То, что читается вместе, кладите вместе (денормализация), но не растите документ без предела.
- Транзакции действуют в пределах одной логической партиции.
- Для второго паттерна доступа часто строят копию данных с другим ключом из change feed.
- «Горячий» ключ дробят составным значением, например `deviceId-день`.

> ⚠️ Проверить: 

## Соответствия AWS и Google Cloud

| Azure | AWS | Google Cloud |
|---|---|---|
| Azure SQL Database | RDS for SQL Server | Cloud SQL for SQL Server |
| Azure Database for PostgreSQL | RDS for PostgreSQL | Cloud SQL for PostgreSQL |
| Cosmos DB | DynamoDB | Firestore, Bigtable |

Соответствия приблизительны: модели согласованности, ключей и оплаты различаются.

## Вопросы с собеседований

<details><summary>1. Чем Managed Instance отличается от SQL Database?</summary>

Это почти полный экземпляр SQL Server.

→ [основы](basics.ru.md#реляционные-сервисы)

</details>

<details><summary>2. Что такое point read?</summary>

Чтение по `id` и ключу партиции.

→ [основы](basics.ru.md#cosmos-db)

</details>

<details><summary>3. Куда восстанавливается Azure SQL?</summary>

В новую базу.

→ [основы](basics.ru.md#что-делает-платформа-с-копиями)

</details>

<details><summary>4. Признаки хорошего ключа партиции?</summary>

Много значений и ровная нагрузка.

→ [продвинутая](advanced.ru.md#ключ-партиции)

</details>

<details><summary>5. Можно ли сменить ключ партиции?</summary>

Только переносом в новый контейнер.

→ [продвинутая](advanced.ru.md#ключ-партиции)

</details>

<details><summary>6. Чем дорог запрос без ключа партиции?</summary>

Обходит все партиции.

→ [продвинутая](advanced.ru.md#request-units)

</details>

<details><summary>7. Что гарантирует Session?</summary>

Клиент видит свои записи.

→ [продвинутая](advanced.ru.md#уровни-согласованности)

</details>

<details><summary>8. Что означает `40613`?</summary>

База временно недоступна, повторите.

→ [продвинутая](advanced.ru.md#временные-ошибки)

</details>

<details><summary>9. Где действуют транзакции Cosmos DB?</summary>

В одной логической партиции.

→ [эксперт](expert.ru.md#моделирование-данных-в-cosmos-db)

</details>

<details><summary>10. Как подключаться без пароля?</summary>

Managed identity и Entra ID.

→ [эксперт](expert.ru.md#подключения-и-идентичность)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [Репликация и партиционирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Согласованность](../../../system-design/modules/07-consistency-and-cap/overview.ru.md)
- [Microsoft SQL Server](../../../mssql/modules/01-mssql-basics/overview.ru.md)

## Источники

- [Cosmos DB consistency levels](https://learn.microsoft.com/en-us/azure/cosmos-db/consistency-levels)
- [Request units](https://learn.microsoft.com/en-us/azure/cosmos-db/request-units)
- [Partitioning](https://learn.microsoft.com/en-us/azure/cosmos-db/partitioning-overview)
- [Cosmos DB limits](https://learn.microsoft.com/en-us/azure/cosmos-db/concepts-limits)
- [vCore service tiers](https://learn.microsoft.com/en-us/azure/azure-sql/database/service-tiers-sql-database-vcore)
- [Serverless compute](https://learn.microsoft.com/en-us/azure/azure-sql/database/serverless-tier-overview)
- [Common connection errors](https://learn.microsoft.com/en-us/azure/azure-sql/database/troubleshoot-common-errors-issues)
- [Automated backups](https://learn.microsoft.com/en-us/azure/azure-sql/database/automated-backups-overview)
- [PostgreSQL flexible server](https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/overview)
