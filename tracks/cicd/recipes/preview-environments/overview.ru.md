---
title: "Preview-окружение для pull request"
lang: ru
track: cicd
kind: recipe
doc: overview
slug: preview-environments
part: 3
levels: [1, 2, 3, 4]
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Preview-окружение для pull request

🌐 **Русский** · [English](overview.en.md)

> На каждый pull request поднимается своя копия приложения и удаляется, когда pull request закрыт.

## Коротко

Основа — namespace на pull request: создать при открытии, обновить при push, удалить при закрытии. Production-версия добавляет квоты, ссылку в комментарии, уборку забытых окружений и защиту от кода из форков. Скрипты выполнены в кластере kind с заранее загруженным образом; workflow проверены actionlint, на GitHub не запускались, DNS и Ingress не настраивались.

## Ключевые идеи

- Один pull request — один namespace — одна команда удаления.
- Повторный запуск безопасен: скрипты идемпотентны.
- Квоты не дают окружениям съесть кластер.
- Событие `closed` может потеряться — нужна периодическая уборка.
- Preview запускает непроверенный код: изолируйте его от всего ценного.

## Минимальный пример

```bash
bash preview-up.sh 7 ghcr.io/owner/app:pr-7
bash preview-down.sh 7
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Веб-приложение, ревью нужно «вживую» | preview на pull request |
| Библиотека без UI | тесты, окружение не нужно |
| Тяжёлое состояние и общие базы | общий staging или изолированные копии данных |
| Статический сайт | preview у хостинга статики |
| GitOps уже внедрён | генератор pull request в Argo CD ApplicationSet |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | namespace на pull request: создать и удалить |
| [2. Продвинутая теория](advanced.ru.md) | квоты, комментарий со ссылкой, уборка сирот, безопасность форков |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd preview-environments level 5` |
| 6. Тесты | пока не создан — `/learn cicd preview-environments level 6` |

## Связанные материалы

- [11 · Стратегии развёртывания](../../modules/11-deployment-strategies/overview.ru.md)
- [14 · Безопасность конвейера](../../modules/14-pipeline-security/overview.ru.md)
- [Развёртывание в Kubernetes](../../recipes/deploy-to-kubernetes/overview.ru.md)
- [Образ в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)
- [GitHub CLI](../../tools/gh/overview.ru.md)
- [Пробы и ресурсы](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
