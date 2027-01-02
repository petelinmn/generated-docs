---
title: "hadolint"
lang: ru
track: docker
kind: library
doc: overview
slug: hadolint
part: 2
levels: [1, 2, 3, 4]
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# hadolint

🌐 **Русский** · [English](overview.en.md)

> Линтер Dockerfile: находит рискованные и неэффективные инструкции до сборки.

## Коротко

hadolint разбирает Dockerfile, проверяет его по правилам `DLxxxx`, а команды в `RUN` отдаёт ShellCheck (правила `SCxxxx`). Всё про сам hadolint здесь взято из документации: он не запускался. Для сравнения запущена встроенная проверка `docker build --check` из Docker 29.6.1 — это другой инструмент с другими правилами.

## Ключевые идеи

- Проверка статическая: образ не собирается.
- У каждого правила есть код и уровень серьёзности.
- Порог `--failure-threshold` влияет только на код возврата.
- Исключения задаются комментарием или файлом конфигурации.
- Линтер не заменяет сканер уязвимостей.

## Минимальный пример

```bash
hadolint Dockerfile
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Практики Dockerfile и shell в `RUN` | hadolint |
| Проверки самого BuildKit | `docker build --check` |
| Уязвимости в пакетах образа | сканер (Docker Scout, Trivy) |
| Лишнее место в слоях | [dive](../dive/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что проверяет и как читать правила |
| [2. Продвинутая теория](advanced.ru.md) | конфигурация, исключения, CI, сравнение с docker build --check |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker hadolint level 5` |
| 6. Тесты | пока не создан — `/learn docker hadolint level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)
- [dive](../../tools/dive/overview.ru.md)
- [actionlint](../../../cicd/tools/actionlint/overview.ru.md)
- [pre-commit](../../../cicd/tools/pre-commit/overview.ru.md)
