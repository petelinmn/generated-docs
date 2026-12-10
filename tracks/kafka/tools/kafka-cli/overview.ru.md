---
title: "Kafka CLI"
lang: ru
track: kafka
kind: library
doc: overview
slug: kafka-cli
part: 1
levels: [1, 2, 3, 4]
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-07
---

# Kafka CLI

🌐 **Русский** · [English](overview.en.md)

> Консольные утилиты из дистрибутива Kafka: темы, отправка и чтение, группы потребителей, настройки и диагностика.

## Коротко

Скрипты `kafka-*.sh` лежат в каталоге `bin/` дистрибутива (в Docker-образе — `/opt/kafka/bin`) и подключаются к брокеру через `--bootstrap-server`. Ими удобно проверить, что происходит в кластере, без своего кода. Все команды и вывод получены на Kafka 4.3.1.

## Ключевые идеи

- `--bootstrap-server` обязателен почти везде.
- Параметры защиты передают файлом `--command-config`.
- Сброс смещений сначала проверяют с `--dry-run`.
- Число партиций можно только увеличить.
- Изменяющие команды в рабочем кластере требуют осторожности.

## Минимальный пример

```bash
docker run -d --name learn-kafka apache/kafka:4.3.1
docker exec -it learn-kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --list
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Разовая проверка и отладка | CLI |
| Повторяемое управление темами | декларативно: Terraform, операторы, скрипты в git |
| Просмотр глазами | веб-интерфейсы для Kafka |
| Действия из приложения | admin-клиент библиотеки |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | темы, отправка и чтение из консоли, группы |
| [2. Продвинутая теория](advanced.ru.md) | смещения и их сброс, настройки, удаление записей, нагрузочные тесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka kafka-cli level 5` |
| 6. Тесты | пока не создан — `/learn kafka kafka-cli level 6` |

## Связанные материалы

- [01 · Основы Kafka](../../modules/01-kafka-basics/overview.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [09 · Мониторинг](../../modules/09-monitoring/overview.ru.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- [Linux: обработка текста и конвейеры](../../../linux/modules/05-text-processing/overview.ru.md)
Аналог в другом треке: [redis-cli](../../../redis/tools/redis-cli/overview.ru.md).
