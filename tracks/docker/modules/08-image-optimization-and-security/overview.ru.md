---
title: "Оптимизация и безопасность образов"
lang: ru
track: docker
kind: module
doc: overview
slug: 08-image-optimization-and-security
part: 2
levels: [1, 2, 3, 4]
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Оптимизация и безопасность образов

🌐 **Русский** · [English](overview.en.md)

> Меньше образ — быстрее доставка и меньше поверхность атаки; меньше прав у процесса — меньше ущерба при взломе.

## Коротко

Оптимизация образа — это выбор лёгкого базового образа, многоэтапная сборка, порядок слоёв и `.dockerignore`. Безопасность контейнера строится на **наименьших привилегиях**: непривилегированный пользователь (`USER`), файловая система только для чтения (`--read-only`), сброс возможностей ядра (`--cap-drop ALL`) и отсутствие секретов в образе.

## Ключевые идеи

- **Размер базового образа:** `alpine` 4 МБ, `python:3.12-alpine` 18 МБ, `python:3.12-slim` 43 МБ.
- **Не root:** по умолчанию процесс в контейнере — root; `USER` меняет это.
- **`--read-only`:** запись возможна только в явные тома и tmpfs.
- **Capabilities:** root в контейнере по умолчанию получает набор возможностей ядра; `--cap-drop ALL` убирает их все.
- **Меньше пакетов — меньше уязвимостей:** ставьте только нужное.
- **Секреты не в образе:** см. [модуль 07](../07-multi-stage-and-buildkit/advanced.ru.md#секреты-сборки).

## Минимальный пример

```dockerfile
FROM alpine:3.20
RUN adduser -D -u 10001 appuser
USER appuser
CMD ["id"]
```

```console
$ docker run --rm learn/nonroot:1  # USER appuser
uid=10001(appuser) gid=10001(appuser) groups=10001(appuser)
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Любой образ в production | не root, минимум пакетов |
| Сервис без записи на диск | `--read-only` |
| Утилита с особыми правами | добавьте только нужные capabilities |

- ❌ Не запускайте контейнеры с `--privileged` без крайней необходимости.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | размер образов, `USER`, `--read-only` |
| [2. Продвинутая теория](advanced.ru.md) | capabilities, `no-new-privileges`, сканирование, секреты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 08-image-optimization-and-security level 5` |
| 6. Тесты | пока не создан — `/learn docker 08-image-optimization-and-security level 6` |

## Связанные материалы

- Раньше: [07 · Многоэтапная сборка и BuildKit](../07-multi-stage-and-buildkit/overview.ru.md)
- Дальше: [09 · Compose на практике](../09-compose-in-practice/overview.ru.md)
- В Kubernetes: [Безопасность](../../../kubernetes/modules/17-security/overview.ru.md)
- Основа: [Linux: пакеты](../../../linux/modules/07-packages/overview.ru.md)
- Проверки безопасности в CI: [CI/CD · 09 Quality gates](../../../cicd/modules/09-quality-gates/overview.ru.md)
- [Контейнеризация Python-приложения](../../recipes/containerize-python-app/overview.ru.md) — рецепт: кэш слоёв, не root, healthcheck
- [Минимальный образ](../../recipes/minimal-image/overview.ru.md) — рецепт: slim, alpine, scratch
- [hadolint](../../tools/hadolint/overview.ru.md)
- [dive](../../tools/dive/overview.ru.md)
