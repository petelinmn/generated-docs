---
title: "Минимальный образ"
lang: ru
track: docker
kind: recipe
doc: overview
slug: minimal-image
part: 3
levels: [1, 2, 3, 4]
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2027-01-02
---

# Минимальный образ

🌐 **Русский** · [English](overview.en.md)

> Рецепт: уменьшить образ Docker — выбрать базовый образ поменьше, вынести сборку в отдельный этап и, где это возможно, оставить в итоговом образе только нужный файл.

## Коротко

Размер образа влияет на время загрузки, место и поверхность атаки. Есть несколько уровней экономии, и нужно честно знать, что каждый даёт. Базовый образ `slim` вместо полного — десятки процентов; `alpine` — ещё меньше, но с musl вместо glibc. Многоэтапная сборка (модуль 07) оставляет в итоговом образе только результат, но для чистого Python-кода почти ничего не экономит: выигрыш появляется, когда сборка требует компилятора. Предельный случай — статический бинарник на `scratch`: образ размером в сам файл.

## Ключевые идеи

- Размер зависит прежде всего от базового образа.
- `alpine` меньше, но использует musl: часть бинарных пакетов может не работать.
- Многоэтапная сборка нужна, чтобы в итоговый образ не попали компилятор и кэши.
- Для интерпретируемых языков экономия многоэтапной сборки скромная.
- Статический бинарник + `scratch` — минимум; но нет оболочки, отладка сложнее.
- Не удаляйте файлы в следующем слое: они остаются в предыдущем (см. модуль 08).
- Размер — не единственная цель: воспроизводимость и безопасность важнее нескольких мегабайт.

## Минимальный пример

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PIP_NO_CACHE_DIR=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

```console
$ docker build -q -t learn/min:slim . > /dev/null && echo slim
slim
$ docker build -q -f Dockerfile.alpine -t learn/min:alpine . > /dev/null && echo alpine
alpine
$ docker build -q -f Dockerfile.venv -t learn/min:venv . > /dev/null && echo venv
venv
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/min:(slim|alpine|venv) ' | sort
learn/min:alpine  97.1MB
learn/min:slim  200MB
learn/min:venv  205MB
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Python-сервис без компиляции | `slim` |
| Нужен минимум и нет бинарных зависимостей | `alpine` |
| Компилируемый язык | многоэтапная сборка и `scratch` или минимальная база |
| Нужна отладка внутри контейнера | образ с оболочкой |

- ❌ Не переходите на `alpine` ради размера, не проверив зависимости.
- ❌ Не гонитесь за мегабайтами в ущерб воспроизводимости.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | slim и alpine, сравнение размеров |
| [2. Продвинутая теория](advanced.ru.md) | многоэтапная сборка, статический бинарник на `scratch` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker minimal-image level 5` |
| 6. Тесты | пока не создан — `/learn docker minimal-image level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [07 · Многоэтапная сборка и BuildKit](../../modules/07-multi-stage-and-buildkit/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)
- [Контейнеризация Python-приложения](../containerize-python-app/overview.ru.md)
