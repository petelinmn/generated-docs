---
title: "Контейнеризация Python-приложения"
lang: ru
track: docker
kind: recipe
doc: overview
slug: containerize-python-app
part: 2
levels: [1, 2, 3, 4]
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2027-01-02
---

# Контейнеризация Python-приложения

🌐 **Русский** · [English](overview.en.md)

> Рецепт: упаковать Python-приложение в образ Docker так, чтобы сборка использовала кэш слоёв, процесс работал не от root, а контейнер сообщал о своём здоровье.

## Коротко

Наивный `Dockerfile` (`COPY . .`, затем `pip install`) работает, но пересобирает установку зависимостей при каждой правке кода, запускает процесс от root и тянет в образ лишнее. Рецепт доводит его до рабочего вида в три шага: порядок слоёв ради кэша (модуль 03), пользователь без прав root и `HEALTHCHECK`, затем файл `.dockerignore` и проверка результата. Приложение — Flask под gunicorn.

## Ключевые идеи

- Сначала копируйте `requirements.txt` и ставьте зависимости, затем — код: так слой зависимостей кэшируется.
- Процесс должен работать не от root: создайте пользователя с числовым uid.
- `CMD` в exec-форме (`["gunicorn", ...]`): процесс получает сигналы остановки.
- `HEALTHCHECK` позволяет оркестратору и `docker ps` видеть состояние.
- `.dockerignore` не пускает в контекст сборки `.git`, `.env`, виртуальные окружения.
- `PYTHONUNBUFFERED=1` — логи сразу, без буфера; `PIP_NO_CACHE_DIR=1` — без кэша pip в образе.
- Для разработки с автоперезагрузкой — отдельный рецепт.

## Минимальный пример

`app.py`:

```python
import os
from flask import Flask, jsonify

app = Flask(__name__)


@app.get("/")
def index():
    return jsonify(message="hello", uid=os.getuid())


@app.get("/health")
def health():
    return "ok"
```

`requirements.txt`:

```text
flask==3.1.*
gunicorn==23.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
WORKDIR /app
COPY . .
RUN pip install -r requirements.txt
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

```console
$ docker build -q -t learn/rpy:1 . > /dev/null && echo built
built
```

```console
$ docker run -d --name learn-rpy -p 18101:8000 learn/rpy:1 > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18101/health >/dev/null && break; sleep 0.5; done; curl -s localhost:18101/
{"message":"hello","uid":0}
```

Приложение отвечает, но `uid` равен 0: процесс работает от root.

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Веб-сервис на Python | этот рецепт |
| Нужен минимальный размер | минимальный образ |
| Несколько сервисов | Compose |
| Скрипт без сервера | обычный образ без `HEALTHCHECK` |

- ❌ Не запускайте сервис от root без причины.
- ❌ Не кладите секреты в образ: они остаются в слоях (см. модуль 08).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | исходный `Dockerfile`, что в нём не так, улучшенный вариант |
| [2. Продвинутая теория](advanced.ru.md) | кэш слоёв, размер, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker containerize-python-app level 5` |
| 6. Тесты | пока не создан — `/learn docker containerize-python-app level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)
- [Минимальный образ](../minimal-image/overview.ru.md)
- [Приложение с базой данных в Compose](../compose-app-with-db/overview.ru.md) — следующий шаг
