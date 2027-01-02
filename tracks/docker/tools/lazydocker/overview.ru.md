---
title: "lazydocker"
lang: ru
track: docker
kind: library
doc: overview
slug: lazydocker
part: 2
levels: [1, 2, 3, 4]
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# lazydocker

🌐 **Русский** · [English](overview.en.md)

> Терминальный интерфейс для Docker и Compose: контейнеры, логи, статистика и частые действия на одном экране.

## Коротко

lazydocker показывает панели проекта, сервисов, контейнеров, образов, томов и сетей и выполняет действия по клавише. Это оболочка над тем же Docker API: всё, что он делает, можно сделать командами. Сведения о lazydocker взяты из документации — интерактивный интерфейс не запускался; команды-эквиваленты выполнены в Docker 29.6.1.

## Ключевые идеи

- Один экран вместо набора `ps`, `logs`, `stats`.
- Панели переключаются цифрами 1–6.
- Свои команды добавляются в `config.yml`.
- Удаление — по клавише: читайте подтверждение.
- Знание CLI остаётся нужным для скриптов и серверов.

## Минимальный пример

```bash
cd my-project
lazydocker
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Локальная разработка с Compose | lazydocker |
| Скрипты и CI | Docker CLI |
| Графический интерфейс и расширения | Docker Desktop |
| Kubernetes | k9s |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | панели, клавиши и эквиваленты в CLI |
| [2. Продвинутая теория](advanced.ru.md) | свои команды, настройки, безопасность |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker lazydocker level 5` |
| 6. Тесты | пока не создан — `/learn docker lazydocker level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [06 · Compose](../../modules/06-compose/overview.ru.md)
- [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)
- [14 · Поиск неисправностей](../../modules/14-troubleshooting/overview.ru.md)
- [dive](../../tools/dive/overview.ru.md)
- [k9s](../../../kubernetes/tools/k9s/overview.ru.md)
