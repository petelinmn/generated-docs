---
title: "01 · Образ небольшого сервиса"
lang: ru
track: docker
kind: code-review
doc: task
slug: 01-service-image
part: 1
tags: [code-review]
versions: "Docker Engine 29, Compose 5, BuildKit"
status: draft
updated: 2026-12-16
---


# 01 · Образ небольшого сервиса 🟢

🌐 **Русский** · [English](01-service-image.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Dockerfile нового сервиса. В каталоге проекта лежат `app.sh` (сам сервис), `install.sh` (ставит зависимости из `deps.txt`; долгий шаг) и локальный файл `.env` с токеном для разработки.

Требования:

- Токен `API_TOKEN` **не хранится в образе**: сервис получает его при запуске (`docker run -e API_TOKEN=...`).
- Образ воспроизводим: сборка в разное время даёт ту же базу.
- Правка `app.sh` не должна заново ставить зависимости (шаг `install.sh` берётся из кэша).
- Сервис не работает от root, а `.env` и другие локальные файлы в образ не попадают.

## Код

`Dockerfile`:

```dockerfile
FROM alpine:latest
ENV API_TOKEN=s3cret-token-value
WORKDIR /app
COPY . /app
RUN sh ./install.sh
EXPOSE 8080
CMD ["sh", "./app.sh"]
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 1 блокер и 4 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · важно · базовый образ `latest`**

`latest` — просто тег, который сдвигается при каждом выпуске: сборка сегодня и через месяц даёт разные образы, а откат «на предыдущую сборку» невозможен. Требование — воспроизводимость, поэтому нужен конкретный тег (`alpine:3.22`), а для строгости — ещё и дайджест (`alpine:3.22@sha256:...`).

**Комментарий к PR:** «Закрепи версию базового образа»

</details>

<details><summary>Проблема 2</summary>

**Строка 2 · блокер · секрет записан в образ через `ENV`**

Значение из `ENV` попадает в метаданные образа: его покажут `docker inspect` и `docker history`, оно уедет в реестр вместе с образом и будет в каждом контейнере. Требование прямо запрещает хранить токен в образе. Токен передают при запуске (`-e`, `--env-file`, секреты оркестратора); если он нужен во время сборки, используют секрет BuildKit (`RUN --mount=type=secret`), он не остаётся в слоях. Токен из `.env` нужно считать скомпрометированным и выпустить новый.

**Комментарий к PR:** «Блокер: секрет не в `ENV`, а в окружении запуска»

</details>

<details><summary>Проблема 3</summary>

**Строка 4 · важно · `COPY .` перед установкой зависимостей ломает кэш**

Слой `COPY . /app` меняется при любой правке любого файла, а значит, и все следующие слои пересобираются, включая долгий `install.sh`. Сначала копируют только то, от чего зависит установка (`deps.txt`, `install.sh`), ставят зависимости, и лишь потом копируют остальной код: правка `app.sh` затронет только последний слой.

**Комментарий к PR:** «Копируй зависимости отдельно и раньше кода»

</details>

<details><summary>Проблема 4</summary>

**Строка 4 · важно · `COPY .` забирает `.env` и всё остальное из каталога**

Без `.dockerignore` в образ попадает всё, что лежит в каталоге: `.env` с токеном, `.git` с историей, заметки. Файл с секретом в слое читается любым, у кого есть образ, даже если его потом удалили `RUN rm`. Нужен `.dockerignore` и точечные `COPY`.

**Комментарий к PR:** «Добавь `.dockerignore`»

</details>

<details><summary>Проблема 5</summary>

**Строка 7 · важно · контейнер работает от root**

Без инструкции `USER` процесс работает от root: при уязвимости в сервисе у атакующего права root внутри контейнера, а при ошибке в настройках — и шанс выйти на хост. Нужен отдельный пользователь (`adduser`, `USER app`), его создают после установки, чтобы `install.sh` ещё имел права.

**Комментарий к PR:** «Запусти сервис от непривилегированного пользователя»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 6.** `EXPOSE` ничего не публикует, и кажется, что строка бесполезна, но это верная документация: она говорит, какой порт слушает сервис, и используется ключом `-P`. Публикует порт только `-p`. Замечание тут не нужно.

</details>

<details><summary>Замечания вне счёта</summary>

Для небольшого сервиса можно добавить `HEALTHCHECK`; в этом PR не требуется.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/service-image/Dockerfile](code/fixed/service-image/Dockerfile), [code/tests/service-image.bats](code/tests/service-image.bats).

```bash
cd tracks/docker/code-review/code
bats tests/service-image.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Dockerfile](../modules/03-dockerfile/overview.ru.md)
- [Оптимизация и безопасность образов](../modules/08-image-optimization-and-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Dockerfile reference: ENV](https://docs.docker.com/reference/dockerfile/#env)
- [Docker: Build secrets](https://docs.docker.com/build/building/secrets/)
- [Docker: Build cache](https://docs.docker.com/build/cache/)
- [Docker: .dockerignore](https://docs.docker.com/build/concepts/context/#dockerignore-files)
- [Dockerfile best practices](https://docs.docker.com/build/building/best-practices/)

</details>
