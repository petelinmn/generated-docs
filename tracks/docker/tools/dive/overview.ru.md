---
title: "dive"
lang: ru
track: docker
kind: library
doc: overview
slug: dive
part: 2
levels: [1, 2, 3, 4]
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# dive

🌐 **Русский** · [English](overview.en.md)

> Интерактивный просмотр слоёв образа: что добавила каждая инструкция и сколько места потрачено впустую.

## Коротко

dive показывает слои и дерево файлов каждого из них, оценивает «эффективность» образа и умеет работать как проверка в CI. Сведения о самом dive взяты из документации: он не запускался. Чтобы увидеть причину потерь на деле, те же слои разобраны `docker history` и небольшим скриптом поверх `docker save` (Docker 29.6.1).

## Ключевые идеи

- Слой неизменяем: удаление в следующем слое места не освобождает.
- «Потери» — дубли, перемещения и не до конца удалённые файлы.
- Оценка эффективности — экспериментальная эвристика.
- В CI задают пороги в `.dive-ci`.
- Файл, «удалённый» из образа, остаётся доступен тому, у кого есть образ.

## Минимальный пример

```bash
dive nginx:1.29-alpine
CI=true dive my-app:latest
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Найти, какой слой раздул образ | dive или `docker history` |
| Увидеть конкретные файлы в слоях | dive |
| Проверить Dockerfile до сборки | [hadolint](../hadolint/overview.ru.md) |
| Найти уязвимости | сканер образов |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | зачем смотреть в слои и как читать интерфейс |
| [2. Продвинутая теория](advanced.ru.md) | режим CI, правила, источники образов, свой анализ слоёв |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker dive level 5` |
| 6. Тесты | пока не создан — `/learn docker dive level 6` |

## Связанные материалы

- [07 · Multi-stage и BuildKit](../../modules/07-multi-stage-and-buildkit/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)
- [12 · Внутреннее устройство](../../modules/12-internals/overview.ru.md)
- [hadolint](../../tools/hadolint/overview.ru.md)
- [Образ в GHCR](../../../cicd/recipes/docker-image-to-ghcr/overview.ru.md)
