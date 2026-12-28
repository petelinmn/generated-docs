---
title: "Реестры и CI: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-28
---

# Реестры и CI: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md).

## Кэш сборки в реестре

```console
$ docker buildx build --cache-to type=registry,ref=localhost:15000/learn/cache:buildcache \
    --cache-from type=registry,ref=localhost:15000/learn/cache:buildcache \
    -t localhost:15000/learn/app:2.0.0 --push .
$ curl -s http://localhost:15000/v2/_catalog
{"repositories":["learn/app","learn/cache"]}
```

Во время сборки `docker buildx` записал кэш в отдельный репозиторий реестра (`learn/cache`, тег `buildcache`) и мог читать его при следующей сборке на другой машине (в CI чистая машина без локального кэша). Основной образ отправлен флагом `--push`. Тот же приём работает с другими бэкендами: `type=gha` (кэш GitHub Actions), `type=local`.

## Пример конвейера CI

```yaml
name: build
on:
  push:
    branches: [main]
    tags: ["v*"]
jobs:
  image:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    steps:
      - uses: actions/checkout@v7
      - uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/setup-buildx-action@v4
      - uses: docker/build-push-action@v7
        with:
          context: .
          push: true
          tags: ghcr.io/${{ github.repository }}:${{ github.sha }}
          cache-from: type=gha
          cache-to: type=gha,mode=max
```

Версии действий сверены с их страницами релизов, workflow проверен actionlint 1.7.12. Подробнее о сборке образов в CI — [CI/CD · 08 Контейнеры в CI](../../../cicd/modules/08-containers-in-ci/overview.ru.md).

Шаги: получить код, войти в реестр (`GITHUB_TOKEN` вместо личного пароля), настроить Buildx, собрать и отправить образ с тегом-хешем коммита и кэшем в `gha`.

## Права и очистка

- В CI используйте токены с минимальными правами (запись только в нужный репозиторий).
- Не печатайте токены в логах; передавайте через `secrets`.
- В реестрах включайте политики хранения (удаление старых тегов), иначе они растут бесконечно.

## Лучшие практики

- Тег = версия + хеш коммита; развёртывание по неизменяемому.
- Кэш сборки хранится отдельно от релизных образов.
- Сканирование образов в конвейере перед публикацией.
- Один образ — от сборки до продакшена: не пересобирайте на каждом окружении.

## Частые ошибки

- ❌ Пересобирать образ для каждого окружения → ✅ один образ, разная конфигурация ([модуль 10](../10-runtime-configuration/overview.ru.md)).
- ❌ Личный пароль в CI → ✅ токен с ограниченными правами.
- ❌ Без политики очистки → ✅ срок хранения и удаление неиспользуемых тегов.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Cache storage backends — Docker Docs](https://docs.docker.com/build/cache/backends/)
- [Registry cache — Docker Docs](https://docs.docker.com/build/cache/backends/registry/)
- [Docker Build GitHub Actions — Docker Docs](https://docs.docker.com/build/ci/github-actions/)
