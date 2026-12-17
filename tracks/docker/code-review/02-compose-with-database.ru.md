---
title: "02 · Compose-файл с базой данных"
lang: ru
track: docker
kind: code-review
doc: task
slug: 02-compose-with-database
part: 2
tags: [code-review]
versions: "Docker Engine 29, Compose 5, BuildKit"
status: draft
updated: 2026-12-16
---


# 02 · Compose-файл с базой данных 🟡

🌐 **Русский** · [English](02-compose-with-database.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

`compose.yaml` для рабочей машины команды: веб-сервис и PostgreSQL. Компьютер подключён к общей офисной сети.

Требования:

- Пароль базы **не хранится в репозитории**; без него `docker compose up` не стартует.
- Версии образов закреплены.
- Данные базы переживают `docker compose down` и обновление образа.
- Базу не видно из офисной сети (только с этой машины). Веб-сервис виден: его открывают коллеги.
- Веб запускается только когда база **готова принимать подключения**, и перезапускается после сбоя.

## Код

`compose.yaml`:

```yaml
services:
  db:
    image: postgres:latest
    environment:
      POSTGRES_PASSWORD: example123
    ports:
      - "5432:5432"
  web:
    image: learn/web:1.4
    depends_on:
      - db
    environment:
      DATABASE_URL: postgres://postgres:example123@db:5432/postgres
    ports:
      - "8080:8080"
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**6 проблем:** 1 блокер, 4 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · важно · у базы нет тома: данные теряются**

Образ `postgres` объявляет `VOLUME`, поэтому Docker создаёт анонимный том, но после `docker compose down` и новой сборки контейнера создаётся новый анонимный, и база выглядит пустой (старый том остаётся сиротой). Нужен именованный том: `db-data:/var/lib/postgresql/data` и раздел `volumes:` верхнего уровня.

**Комментарий к PR:** «Нужен именованный том для данных»

</details>

<details><summary>Проблема 2</summary>

**Строка 3 · важно · образ базы с тегом `latest`**

`docker compose pull` однажды принесёт новую мажорную версию PostgreSQL, и контейнер не сможет прочитать каталог данных старой версии. Закрепи версию (`postgres:17.12-alpine`), а переход на следующую мажорную делай осознанно, с дампом или `pg_upgrade`.

**Комментарий к PR:** «Закрепи версию образа»

</details>

<details><summary>Проблема 3</summary>

**Строки 5 и 13 · блокер · пароль записан в `compose.yaml`**

Пароль в репозитории виден всем, кто его читал, и остаётся в истории git навсегда. Требование: пароля нет в репозитории, и без него стек не стартует. Значение берут из окружения или файла `.env` (не в git) через `${POSTGRES_PASSWORD:?сообщение}`: синтаксис `:?` останавливает `docker compose` с ошибкой, если переменная пуста. Уже закоммиченный пароль нужно сменить.

**Комментарий к PR:** «Блокер: пароль — из окружения через `${VAR:?...}`»

</details>

<details><summary>Проблема 4</summary>

**Строка 7 · важно · порт базы опубликован на все интерфейсы**

`"5432:5432"` без адреса слушает `0.0.0.0`: база доступна всей офисной сети, а Docker при этом обходит правила `ufw`/брандмауэра хоста. Требование — только с этой машины, поэтому `"127.0.0.1:5432:5432"`; если веб-сервис — единственный клиент, порт можно вообще не публиковать: контейнеры видят друг друга по имени сервиса.

**Комментарий к PR:** «Привяжи порт к `127.0.0.1`»

</details>

<details><summary>Проблема 5</summary>

**Строка 8 · мелочь · нет политики перезапуска**

Без `restart` упавший контейнер так и останется остановленным, а после перезагрузки машины стек не поднимется. Для долгоживущих сервисов ставят `restart: unless-stopped`.

**Комментарий к PR:** «Добавь `restart: unless-stopped`»

</details>

<details><summary>Проблема 6</summary>

**Строка 11 · важно · `depends_on` ждёт запуска контейнера, а не готовности базы**

Короткая форма `depends_on` означает `service_started`: веб стартует, как только процесс базы запущен, но она ещё инициализирует каталог и отвергает подключения. Нужны `healthcheck` у базы (`pg_isready`) и `condition: service_healthy`.

**Комментарий к PR:** «Добавь `healthcheck` и `service_healthy`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 15.** Порт веб-сервиса без адреса — как раз то, что нужно: по требованию его открывают коллеги из сети. Замечание «порт на все интерфейсы» относится только к базе.

</details>

<details><summary>Замечания вне счёта</summary>

Файл `.env` с паролем нужно добавить в `.gitignore`, а в репозитории держать `.env.example`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/compose-with-database/compose.yaml](code/fixed/compose-with-database/compose.yaml), [code/tests/compose-with-database.bats](code/tests/compose-with-database.bats).

```bash
cd tracks/docker/code-review/code
bats tests/compose-with-database.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Docker Compose](../modules/06-compose/overview.ru.md)
- [Compose на практике](../modules/09-compose-in-practice/overview.ru.md)
- [Тома и данные](../modules/04-volumes-and-data/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Compose: interpolation](https://docs.docker.com/reference/compose-file/interpolation/)
- [Compose: depends_on](https://docs.docker.com/reference/compose-file/services/#depends_on)
- [Docker: published ports and firewall](https://docs.docker.com/engine/network/packet-filtering-firewalls/)
- [Compose: volumes](https://docs.docker.com/reference/compose-file/volumes/)

</details>
