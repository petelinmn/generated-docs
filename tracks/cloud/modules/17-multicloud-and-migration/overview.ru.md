---
title: "17 · Мультиоблако и миграция"
lang: ru
track: cloud
kind: module
doc: overview
slug: 17-multicloud-and-migration
part: 3
levels: [1, 2, 3, 4]
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 17 · Мультиоблако и миграция

🌐 **Русский** · [English](overview.en.md)

> Облака похожи по набору услуг и различаются в деталях. Мультиоблако — это цена, которую платят за конкретное требование, а не бесплатная страховка. Миграция — это не копирование серверов, а решение для каждого приложения.

## Коротко

Переносимый интерфейс и сверка данных при переносе проверены на эмуляторе Azurite. AWS, Google Cloud и инструменты миграции не использовались.

## Ключевые идеи

- Одинаковые названия не значат одинаковое поведение.
- Переносимость стоит денег: покупайте её там, где она нужна.
- Для каждого приложения — своя стратегия, включая «выключить».
- Данные переносят дольше и труднее, чем код.
- У миграции должен быть путь назад и проверка результата.

## Минимальный пример

```text
inventory ──► for each application: retire | retain | replace | migrate
                                                          │
                     rehost · replatform · refactor · rearchitect · rebuild
                                                          ▼
              pilot ──► waves ──► bulk copy ──► sync ──► cutover ──► check
```

## Когда использовать и когда нет

| Ситуация | Разумный ход |
|---|---|
| Срочно освободить датацентр | rehost, улучшения потом |
| Приложение на обычной базе и веб-сервере | replatform на управляемые сервисы |
| Приложение никому не нужно | retire |
| Есть готовый SaaS | replace |
| Требование клиента работать в двух облаках | переносимое ядро и проверка в обоих |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | соответствия AWS и GCP, стратегии миграции |
| [2. Продвинутая теория](advanced.ru.md) | переносимость, перенос данных, переключение |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 17-multicloud-and-migration level 5` |
| 6. Тесты | пока не создан — `/learn cloud 17-multicloud-and-migration level 6` |

## Связанные материалы

- [01 · Основы облаков](../../modules/01-cloud-fundamentals/overview.ru.md)
- [09 · Контейнеры](../../modules/09-containers/overview.ru.md)
- [10 · Инфраструктура как код](../../modules/10-infrastructure-as-code/overview.ru.md)
- [Архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Стратегии деплоя](../../../cicd/modules/11-deployment-strategies/overview.ru.md)
