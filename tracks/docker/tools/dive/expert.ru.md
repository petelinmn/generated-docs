---
title: "dive: экспертная теория"
lang: ru
track: docker
kind: library
doc: expert
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# dive: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Удалённый секрет остаётся в образе

```dockerfile
FROM alpine:3.22
COPY secret.txt /app/
RUN rm /app/secret.txt
```

```console
$ docker build -q -t learn/dive:secret . >/dev/null
$ docker run --rm learn/dive:secret ls -A /app
$ docker save learn/dive:secret -o image.tar && mkdir x && tar -xf image.tar -C x && for l in x/blobs/sha256/*; do tar -xOf "$l" app/secret.txt 2>/dev/null; done; true
demo-not-a-secret
```

В контейнере файла нет, но из архива слоёв он извлекается. Именно такие находки удобно искать в дереве dive. Секрет нужно отозвать и пересобрать образ с `--mount=type=secret`.

## Источники и конфигурация

| `--source` | Откуда читается образ |
|---|---|
| `docker` (по умолчанию) | Docker Engine, отсутствующий образ скачивается |
| `podman` | хранилище или сокет Podman |
| `docker-archive` | архив `docker save` |
| `oci-archive`, `oci-dir` | OCI-раскладка |
| `registry` | напрямую из registry без движка |
| `containerd` | демон containerd (`CONTAINERD_NAMESPACE`) |

Другие флаги: `--platform linux/arm64` для мультиплатформенного образа, `--json файл` — записать результат без интерфейса. Настройки интерфейса лежат в `.dive.yaml`; пути показывает `dive config locations`.

## Ограничения и альтернативы

- Запуск dive в контейнере требует сокета Docker, а это фактически root на хосте: делайте это только с доверенным образом и закреплённой версией.
- Высокая эффективность не означает маленький образ: толстая база не считается «потерей».
- Эвристика может считать потерей намеренное изменение файлов базового образа.
- `docker history` показывает размеры слоёв без файлов и доступен всегда.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Освобождает ли `RUN rm` место?</summary>

Нет, если файл из предыдущего слоя.

→ [основы](basics.ru.md#образ-с-потерями)

</details>

<details><summary>2. Как убрать промежуточные файлы из образа?</summary>

Multi-stage или одна инструкция.

→ [основы](basics.ru.md#исправление)

</details>

<details><summary>3. Что включает режим CI?</summary>

Переменная `CI=true`.

→ [продвинутая](advanced.ru.md#режим-ci)

</details>

<details><summary>4. Как записано удаление в слое?</summary>

Маркером `.wh.`.

→ [продвинутая](advanced.ru.md#свой-анализ-слоёв)

</details>

<details><summary>5. Безопасно ли удалить секрет следующей инструкцией?</summary>

Нет.

→ [эксперт](expert.ru.md#удалённый-секрет-остаётся-в-образе)

</details>

<details><summary>6. Чем опасен запуск dive с сокетом?</summary>

Это почти root на хосте.

→ [эксперт](expert.ru.md#ограничения-и-альтернативы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · Multi-stage и BuildKit](../../modules/07-multi-stage-and-buildkit/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)
- [12 · Внутреннее устройство](../../modules/12-internals/overview.ru.md)
- [hadolint](../../tools/hadolint/overview.ru.md)
- [Образ в GHCR](../../../cicd/recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [dive README](https://github.com/wagoodman/dive/blob/v0.13.1/README.md)
- [Image layers](https://docs.docker.com/get-started/docker-concepts/building-images/understanding-image-layers/)
- [OCI image layer changesets](https://github.com/opencontainers/image-spec/blob/main/layer.md)
