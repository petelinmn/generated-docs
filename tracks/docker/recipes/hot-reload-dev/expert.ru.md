---
title: "Разработка с горячей перезагрузкой: экспертная теория"
lang: ru
track: docker
kind: recipe
doc: expert
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Разработка с горячей перезагрузкой: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовый](basics.ru.md) и [продвинутый уровни](advanced.ru.md). Версия: Docker 29.6, Compose v5.

## Справочник

| Элемент | Назначение | Проверено |
|---|---|---|
| `volumes: ./app.py:/app/app.py` | bind mount файла | да |
| `command` с `--debug` | перезагрузка Flask | да |
| `develop.watch` и `docker compose watch` | наблюдение за файлами | да |
| `action: sync` | копирование файла | да |
| `action: rebuild` | пересборка при смене зависимостей | описано; не запускалось |
| `action: restart`, `sync+restart`, `ignore` | дополнительные режимы | не запускалось |
| `docker compose up --watch` | запуск с наблюдением | не запускалось |
| polling-режимы перезагрузки на разных ОС | надёжность событий | не запускалось |

> ⚠️ Проверить: `rebuild`, `restart`, `sync+restart`, `ignore`, `up --watch` и поведение событий файловой системы на разных ОС — по документации Compose; здесь запускались только `sync` и bind mount.

## Внутреннее устройство

Bind mount не копирует данные: контейнер видит каталог хоста через драйвер файловой системы Docker (на Windows и macOS — через виртуализацию, отсюда возможная медленность). Compose Watch — это процесс клиента Compose: он получает события файловой системы хоста и выполняет действие (копирование файла в контейнер или пересборку). Перезагрузку кода в процессе выполняет приложение (в примере — перезагрузчик Flask, наблюдающий за изменениями файлов).

## Подвохи

- **Перезагрузчик должен видеть изменения:** при копировании или монтировании без событий (некоторые файловые системы) нужен режим опроса.
- **Монтирование скрывает файлы образа по тому же пути.**
- **`flask --debug` — это не для продакшена:** отладчик Werkzeug выполняет код.
- **Права на файлы между хостом и контейнером** различаются; контейнер с `USER` без доступа не прочитает монтируемое.
- **Проверка продакшен-образа:** разработческая конфигурация не доказывает работу образа без монтирования.

## Компромиссы и альтернативы

- **Bind mount или Compose Watch:** простота и скорость против явных правил и независимости от хоста.
- **Разработка в контейнере или на хосте:** контейнер даёт одинаковое окружение, хост — меньше накладных расходов.
- **Dev Containers/IDE:** встраивают редактор в контейнер.

> ⚠️ Проверить: возможности Dev Containers и сравнение с Compose Watch — по документации; не запускалось.

## Вопросы с собеседований

<details><summary>1. Как правка кода попадает в работающий контейнер без пересборки?</summary>

Через bind mount (файл хоста виден в контейнере) или Compose Watch (копирование по событию).

→ [основы](basics.ru.md#bind-mount)

</details>

<details><summary>2. Почему приложение должно уметь перезагружаться?</summary>

Файл обновляется, но процесс держит старый код в памяти; в примере перезагрузку делает отладочный режим Flask.

→ [основы](basics.ru.md#что-здесь-важно)

</details>

<details><summary>3. Почему монтируют файл, а не весь каталог?</summary>

Меньше событий, и монтирование не затеняет файлы образа.

→ [основы](basics.ru.md#что-здесь-важно)

</details>

<details><summary>4. Что делает действие `sync` в Compose Watch?</summary>

Копирует изменённый файл хоста в контейнер.

→ [продвинутый уровень](advanced.ru.md#compose-watch)

</details>

<details><summary>5. Зачем действие `rebuild`?</summary>

Зависимости нельзя синхронизировать файлом: нужна пересборка образа.

→ [продвинутый уровень](advanced.ru.md#compose-watch)

</details>

<details><summary>6. Чем bind mount отличается от Compose Watch?</summary>

Mount — прямой доступ к файлам хоста; Watch — копии по событиям и правила действий.

→ [продвинутый уровень](advanced.ru.md#bind-mount-или-compose-watch)

</details>

<details><summary>7. Почему нельзя включать `--debug` в продакшене?</summary>

Отладчик Werkzeug выполняет код и раскрывает трассировки.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>8. Что скрывает bind mount?</summary>

Файлы образа по тому же пути внутри контейнера.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>9. Что делать, если перезагрузчик не видит изменений?</summary>

Включить режим опроса или использовать Compose Watch.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>10. Достаточно ли проверить dev-конфигурацию?</summary>

Нет: образ без монтирования нужно проверить отдельно.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [04 · Тома и данные](../../modules/04-volumes-and-data/overview.ru.md)
- [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)

## Источники

- [Docker Compose: Use Compose Watch](https://docs.docker.com/compose/how-tos/file-watch/)
- [Docker: Bind mounts](https://docs.docker.com/engine/storage/bind-mounts/)
- [Flask: Debug mode](https://flask.palletsprojects.com/en/stable/debugging/)
