---
title: "17 · Мультиоблако и миграция: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 17-multicloud-and-migration
part: 3
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 17 · Мультиоблако и миграция: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Мультиоблако

Под этим словом скрываются разные вещи:

| Вариант | Цена | Что даёт |
|---|---|---|
| Разные приложения в разных облаках | умеренная: две платформы для команд | лучший сервис под задачу, наследие слияний |
| Переносимое приложение «на всякий случай» | постоянная: только общие возможности | выход из облака дешевле, если случится |
| Одно приложение в двух облаках одновременно | очень высокая: сеть, данные, права, наблюдение | защита от отказа целого поставщика |

Для большинства задач доступности несколько зон и [второй регион](../13-reliability-and-disaster-recovery/overview.ru.md) того же облака дешевле и надёжнее, чем второе облако. Оправданные причины: требование регулятора или клиента, уникальный сервис, приобретённая компания.

## Привязка и выход

Привязку создают в первую очередь **данные** (объём и стоимость выноса), затем модель прав, управляемые сервисы без аналогов и навыки команды. Полезнее не избегать её, а знать цену выхода: список зависимостей, формат экспорта, оценка срока. Это можно записать в решении об архитектуре и пересматривать.

## Частые ошибки

- Rehost всего и ожидание экономии без дальнейших изменений.
- Миграция без инвентаризации: забытые интеграции и задания по расписанию.
- Перенос данных проверен только по числу строк.
- Нет плана отката и владельца решения о нём.
- Права «как было» переведены в слишком широкие роли.
- Обёртка над всеми SDK, которой хватает только на самые простые операции.

## Вопросы с собеседований

<details><summary>1. Аналог S3 в Azure?</summary>

Blob Storage.

→ [основы](basics.ru.md#соответствия-сервисов)

</details>

<details><summary>2. Достаточно ли соответствия по названию?</summary>

Нет, различается поведение.

→ [основы](basics.ru.md#соответствия-сервисов)

</details>

<details><summary>3. Rehost против replatform?</summary>

Только место против смены платформы с правками.

→ [основы](basics.ru.md#стратегии-миграции)

</details>

<details><summary>4. Как теперь называется Azure Migrate?</summary>

Azure Catalyst.

→ [основы](basics.ru.md#инструменты)

</details>

<details><summary>5. Что доказывает переносимость?</summary>

Один набор тестов на всех реализациях.

→ [продвинутая](advanced.ru.md#переносимость)

</details>

<details><summary>6. Почему мало одной массовой копии?</summary>

Источник меняется во время копирования.

→ [продвинутая](advanced.ru.md#перенос-данных)

</details>

<details><summary>7. Что такое точка невозврата?</summary>

Момент, после которого откат требует обратной синхронизации.

→ [продвинутая](advanced.ru.md#переключение-и-откат)

</details>

<details><summary>8. Что обычно дешевле второго облака для доступности?</summary>

Зоны и второй регион.

→ [эксперт](expert.ru.md#мультиоблако)

</details>

<details><summary>9. Что сильнее всего привязывает?</summary>

Данные.

→ [эксперт](expert.ru.md#привязка-и-выход)

</details>

<details><summary>10. Почему сверка числа строк мала?</summary>

Содержимое может различаться.

→ [эксперт](expert.ru.md#частые-ошибки)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы облаков](../../modules/01-cloud-fundamentals/overview.ru.md)
- [09 · Контейнеры](../../modules/09-containers/overview.ru.md)
- [10 · Инфраструктура как код](../../modules/10-infrastructure-as-code/overview.ru.md)
- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Стратегии деплоя](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Select a migration strategy](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/plan/select-cloud-migration-strategy)
- [Azure Catalyst](https://azure.microsoft.com/en-us/products/catalyst)
- [Azure Migrate documentation](https://learn.microsoft.com/en-us/azure/migrate/migrate-services-overview)
- [Database Migration Service](https://learn.microsoft.com/en-us/azure/dms/dms-overview)
- [AWS to Azure](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)
- [Google Cloud to Azure](https://learn.microsoft.com/en-us/azure/architecture/gcp-professional/services)
- [AzCopy](https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azcopy-v10)
