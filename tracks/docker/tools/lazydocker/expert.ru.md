---
title: "lazydocker: экспертная теория"
lang: ru
track: docker
kind: library
doc: expert
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# lazydocker: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Осторожно с очисткой

Групповые действия включают prune — удаление всех неиспользуемых объектов, а не только объектов текущего проекта. Из CLI можно ограничиться меткой:

```console
$ docker volume create --label learn=lazy learn-lazy-data
learn-lazy-data
$ docker volume ls --filter label=learn=lazy -q
learn-lazy-data
$ docker volume prune -f --filter label=learn=lazy
Total reclaimed space: 0B
$ docker volume ls --filter label=learn=lazy -q
learn-lazy-data
$ docker volume prune -af --filter label=learn=lazy
Deleted Volumes:
learn-lazy-data

Total reclaimed space: 0B
```

Именованный том обычный `volume prune` не удаляет: для этого нужен `-a`. Тома содержат данные, и восстановить их нельзя.

```console
$ docker compose down 2>&1
 Container learn-lazy-web-1 Stopping 
 Container learn-lazy-worker-1 Stopping 
 Container learn-lazy-worker-1 Stopped 
 Container learn-lazy-worker-1 Removing 
 Container learn-lazy-worker-1 Removed 
 Container learn-lazy-web-1 Stopped 
 Container learn-lazy-web-1 Removing 
 Container learn-lazy-web-1 Removed 
 Network learn-lazy_default Removing 
 Network learn-lazy_default Removed 
$ docker ps -a --filter label=com.docker.compose.project=learn-lazy -q | wc -l
0
```

`down` без `-v` удаляет контейнеры и сети, но не тома.

## Шаблоны команд Compose

```yaml
commandTemplates:
  dockerCompose: docker compose -f compose.yaml -f compose.dev.yaml
```

`commandTemplates` переопределяет, какими командами lazydocker управляет сервисами (`up`, `down`, `restartService`, `serviceLogs` и другие). Убедиться, какие сервисы видит выбранный набор файлов, можно так:

```console
$ docker compose config --services
worker
web
```

## Удалённый хост и права

- lazydocker работает через Docker API, поэтому учитывает те же `DOCKER_HOST` и контексты, что и CLI; проверьте, к какому демону вы подключены, прежде чем удалять.
- Доступ к сокету Docker равносилен root на хосте. Запуск lazydocker в контейнере требует примонтировать сокет.
- Свои команды из чужого конфигурационного файла выполняются в вашей системе — читайте их.
- Всё, что делается регулярно, стоит записать командами или в Makefile: нажатия клавиш не воспроизводимы.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какая клавиша открывает панель контейнеров?</summary>

`3`.

→ [основы](basics.ru.md#панели)

</details>

<details><summary>2. Какой клавишей открыть shell?</summary>

`E`.

→ [основы](basics.ru.md#действия-с-контейнером)

</details>

<details><summary>3. Чем `s` отличается от `D`?</summary>

`s` останавливает сервис, `D` снимает проект.

→ [продвинутая](advanced.ru.md#сервисы)

</details>

<details><summary>4. Когда применяются настройки?</summary>

После перезапуска.

→ [продвинутая](advanced.ru.md#файл-настроек)

</details>

<details><summary>5. Удаляет ли обычный `volume prune` именованный том?</summary>

Нет.

→ [эксперт](expert.ru.md#осторожно-с-очисткой)

</details>

<details><summary>6. Что равносильно доступу к сокету Docker?</summary>

Права root на хосте.

→ [эксперт](expert.ru.md#удалённый-хост-и-права)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [06 · Compose](../../modules/06-compose/overview.ru.md)
- [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)
- [14 · Поиск неисправностей](../../modules/14-troubleshooting/overview.ru.md)
- [dive](../../tools/dive/overview.ru.md)
- [k9s](../../../kubernetes/tools/k9s/overview.ru.md)

## Источники

- [lazydocker README](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/README.md)
- [Configuration](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/docs/Config.md)
- [Keybindings](https://github.com/jesseduffield/lazydocker/blob/v0.25.2/docs/keybindings/Keybindings_en.md)
- [docker volume prune](https://docs.docker.com/reference/cli/docker/volume/prune/)
