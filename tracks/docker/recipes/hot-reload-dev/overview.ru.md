---
title: "Разработка с горячей перезагрузкой"
lang: ru
track: docker
kind: recipe
doc: overview
slug: hot-reload-dev
part: 2
levels: [1, 2, 3, 4]
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2027-01-02
---

# Разработка с горячей перезагрузкой

🌐 **Русский** · [English](overview.en.md)

> Рецепт: разработка в контейнере с горячей перезагрузкой — правка файла на хосте сразу видна в работающем приложении, без пересборки образа. Два способа: bind mount и Compose Watch.

## Коротко

Пересобирать образ после каждой правки слишком долго. Есть два способа, как правка кода попадает в запущенный контейнер. **Bind mount** монтирует файл или каталог хоста в контейнер: изменение видно сразу. **Compose Watch** (`develop.watch` и `docker compose watch`) следит за файлами на хосте и по правилам синхронизирует их в контейнер (`sync`), перезапускает (`restart`) или пересобирает образ (`rebuild`). В обоих случаях само приложение должно уметь перезагружаться при изменении файлов (здесь — отладочный режим Flask). Основа — Compose и тома.

## Ключевые идеи

- Для разработки команда запуска переопределяется (`command`): отладочный режим с перезагрузкой.
- Bind mount: `./app.py:/app/app.py` — файл хоста виден в контейнере.
- Compose Watch: правила `sync`, `rebuild` (и `restart`) для путей хоста.
- `rebuild` нужен для изменений зависимостей: их нельзя синхронизировать как файл.
- Образ для разработки и для продакшена отличаются: отладочный режим не включают в продакшене.
- На Windows и macOS bind mount может быть медленнее; Compose Watch синхронизирует по событиям.
- Права на файлы: контейнер должен уметь читать монтируемое.

## Минимальный пример

`compose.yaml`:

```yaml
services:
  web:
    build: .
    command: flask --app app run --host 0.0.0.0 --port 8000 --debug
    volumes:
      - ./app.py:/app/app.py
    ports:
      - "18131:8000"
```

```console
$ docker compose -p learn-rhr1 up -d --build --wait 2>&1 | tail -0; true
$ for i in $(seq 1 30); do curl -sf localhost:18131/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18131/
{
  "version": "v1"
}
$ sed -i 's/v1/v2/' app.py
$ sleep 4; curl -s localhost:18131/
{
  "version": "v2"
}
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Быстрая итерация над кодом | bind mount или Compose Watch |
| Изменение зависимостей | `rebuild` или пересборка |
| Проверка продакшен-образа | сборка без монтирования |
| Большое число файлов | Compose Watch: выбирайте пути |

- ❌ Не включайте отладочный режим (`--debug`) в продакшене.
- ❌ Не монтируйте весь каталог проекта вместе с `.git` и виртуальными окружениями.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | bind mount, что здесь важно |
| [2. Продвинутая теория](advanced.ru.md) | Compose Watch, сравнение со смонтированным каталогом, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker hot-reload-dev level 5` |
| 6. Тесты | пока не создан — `/learn docker hot-reload-dev level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [06 · Docker Compose](../../modules/06-compose/overview.ru.md)
- [04 · Тома и данные](../../modules/04-volumes-and-data/overview.ru.md)
- [Контейнеризация Python-приложения](../containerize-python-app/overview.ru.md)
- [Приложение с базой данных в Compose](../compose-app-with-db/overview.ru.md)
