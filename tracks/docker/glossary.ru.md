---
title: "Словарь терминов: Docker"
lang: ru
track: docker
kind: track
doc: glossary
slug: docker
tags: [docker, glossary]
versions: "Docker Engine 29.6, Docker Compose 5.3, Docker Desktop (Windows, WSL2)"
status: draft
updated: 2026-12-09
---

# Словарь терминов: Docker

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Контейнер

<!-- match: контейнер, контейнера, контейнеры, контейнеров, контейнеру, контейнером, контейнере, контейнерах, контейнерами -->

Изолированный процесс хоста со своей файловой системой, сетью и списком процессов. Ядро у него общее с хостом. [Подробнее](modules/01-containers-and-docker/basics.ru.md)

## Образ

<!-- match: образ, образа, образы, образов, образе, образу, image, images -->

Неизменяемый шаблон контейнера: слои с файлами и метаданные запуска. [Подробнее](modules/02-images-and-registries/basics.ru.md)

## Docker-демон

<!-- match: демон, демона, демону, демоном, dockerd, daemon -->

Фоновый сервис `dockerd`, который управляет образами, контейнерами, сетями и томами; CLI `docker` отправляет ему запросы по API. [Подробнее](modules/12-internals/basics.ru.md)

## Слой

<!-- match: слой, слоя, слои, слоёв, слое, слоем -->

Набор изменений файловой системы. Образ — стопка таких слоёв; одинаковые слои хранятся один раз. [Подробнее](modules/02-images-and-registries/basics.ru.md)

## Реестр

<!-- match: реестр, реестра, реестре, реестры, реестров, реестром, registry -->

Сервис, где хранят образы и откуда их скачивают: Docker Hub, GHCR и другие. [Подробнее](modules/02-images-and-registries/basics.ru.md)

## Тег

<!-- match: тег, тега, теги, тегов, тегом, tag, tags -->

Читаемое имя версии образа (`nginx:1.29`). Тег можно переназначить на другой образ. [Подробнее](modules/02-images-and-registries/basics.ru.md)

## Дайджест

<!-- match: дайджест, дайджеста, дайджесту, дайджесты, дайджестом, digest -->

Хэш `sha256:…` манифеста образа. В отличие от тега всегда указывает на одно и то же содержимое. [Подробнее](modules/02-images-and-registries/basics.ru.md)

## Dockerfile

<!-- match: Dockerfile -->

Текстовый рецепт сборки образа: базовый образ и инструкции поверх него. [Подробнее](modules/03-dockerfile/basics.ru.md)

## Контекст сборки

<!-- match: контекст сборки, контекста сборки, контексте сборки, build context -->

Файлы, доступные сборке: из них берут `COPY` и `ADD`. Обычно это папка, указанная в конце `docker build`. [Подробнее](modules/03-dockerfile/basics.ru.md)

## .dockerignore

<!-- match: .dockerignore -->

Список путей, которые не попадают в контекст сборки: ускоряет сборку и не пускает лишнее в образ. [Подробнее](modules/03-dockerfile/basics.ru.md)

## Кэш сборки

<!-- match: кэш сборки, кэша сборки, кэше сборки, build cache -->

Результаты прошлых шагов сборки. Шаг берётся из кэша, пока не изменились сама инструкция, её файлы и всё, что выше. [Подробнее](modules/03-dockerfile/basics.ru.md)

## ENTRYPOINT

<!-- match: ENTRYPOINT -->

Задаёт программу, которую запускает контейнер. Аргументы из `docker run` добавляются к ней. [Подробнее](modules/03-dockerfile/basics.ru.md)

## CMD

<!-- match: CMD -->

Команда или аргументы по умолчанию; их заменяют аргументы `docker run`. [Подробнее](modules/03-dockerfile/basics.ru.md)

## PID 1

<!-- match: PID 1, PID1 -->

Первый процесс контейнера. Он получает `SIGTERM` при остановке и должен сам обрабатывать сигналы и дочерние процессы. [Подробнее](modules/03-dockerfile/basics.ru.md)

## SIGTERM и SIGKILL

<!-- match: SIGTERM, SIGKILL -->

`docker stop` посылает `SIGTERM`, а если процесс не завершился за отведённое время (по умолчанию 10 секунд) — `SIGKILL`. [Подробнее](modules/03-dockerfile/basics.ru.md)

## Том

<!-- match: volume, volumes, тома, томов, томами, томах, именованный том -->

Хранилище под управлением Docker, которое живёт независимо от контейнера. [Подробнее](modules/04-volumes-and-data/basics.ru.md)

## Bind mount

<!-- match: bind mount, bind mounts, bind-монтирование -->

Подключение конкретной папки или файла хоста внутрь контейнера. [Подробнее](modules/04-volumes-and-data/basics.ru.md)

## tmpfs

<!-- match: tmpfs -->

Каталог в оперативной памяти: ничего не пишется на диск и пропадает после остановки контейнера. [Подробнее](modules/04-volumes-and-data/basics.ru.md)

## Сеть bridge

<!-- match: bridge, bridge-сеть, bridge-сети -->

Виртуальная сеть на хосте, режим по умолчанию. В созданных пользователем bridge-сетях контейнеры находят друг друга по имени. [Подробнее](modules/05-networking/basics.ru.md)

## Публикация порта

<!-- match: публикация порта, публикации портов, опубликованный порт, `-p` -->

Проброс порта хоста в контейнер (`-p 8080:80`). Без указания адреса порт открыт на всех интерфейсах хоста. [Подробнее](modules/05-networking/basics.ru.md)

## EXPOSE

<!-- match: EXPOSE -->

Документирует порт, который слушает приложение. Сам по себе наружу ничего не открывает. [Подробнее](modules/05-networking/basics.ru.md)

## Docker Compose

<!-- match: Docker Compose, Compose -->

Инструмент, который по файлу `compose.yaml` поднимает несколько связанных контейнеров одной командой. [Подробнее](modules/06-compose/basics.ru.md)

## Сервис Compose

<!-- match: сервис, сервиса, сервисы, сервисов, сервису, сервисом -->
<!-- in: modules/06-compose, modules/09-compose-in-practice -->

Описание контейнера в `compose.yaml`: образ, порты, тома, окружение. Из одного сервиса может запускаться несколько контейнеров. [Подробнее](modules/06-compose/basics.ru.md)

## depends_on

<!-- match: depends_on -->

Порядок запуска сервисов. Ждать готовности зависимости заставляет только условие `service_healthy`. [Подробнее](modules/09-compose-in-practice/basics.ru.md)

## Профиль Compose

<!-- match: профиль, профиля, профили, профилей -->
<!-- in: modules/09-compose-in-practice -->

Метка, по которой часть сервисов запускается только по запросу (`--profile`). [Подробнее](modules/09-compose-in-practice/basics.ru.md)

## Healthcheck

<!-- match: healthcheck, HEALTHCHECK, healthchecks -->

Команда, которой Docker периодически проверяет, работает ли приложение. Сам Docker из-за статуса `unhealthy` контейнер не перезапускает. [Подробнее](modules/09-compose-in-practice/basics.ru.md)

## Политика перезапуска

<!-- match: политика перезапуска, политики перезапуска, `--restart` -->

Правило, когда перезапускать остановившийся контейнер: `no`, `on-failure`, `always`, `unless-stopped`. [Подробнее](modules/10-runtime-configuration/basics.ru.md)

## Драйвер логов

<!-- match: драйвер логов, драйвера логов, logging driver, log driver, json-file -->

Определяет, куда Docker складывает вывод контейнеров; по умолчанию это файлы `json-file`. [Подробнее](modules/10-runtime-configuration/basics.ru.md)

## ulimit

<!-- match: ulimit, ulimits -->

Ограничения процесса в Linux, например число открытых файлов. [Подробнее](modules/10-runtime-configuration/basics.ru.md)

## BuildKit

<!-- match: BuildKit -->

Современный сборщик Docker: параллельные этапы, монтирования для кэша и секретов. [Подробнее](modules/07-multi-stage-and-buildkit/basics.ru.md)

## buildx

<!-- match: buildx -->

Плагин CLI для расширенных возможностей BuildKit: свои сборщики и мультиплатформенные образы. [Подробнее](modules/15-multi-platform-and-supply-chain/basics.ru.md)

## Multi-stage сборка

<!-- match: multi-stage -->

Несколько `FROM` в одном Dockerfile: собирают в большом образе, а в итоговый копируют только результат. [Подробнее](modules/07-multi-stage-and-buildkit/basics.ru.md)

## Cache mount

<!-- match: cache mount, cache mounts, `--mount=type=cache` -->

Каталог кэша (например, пакетов), который сохраняется между сборками и не попадает в образ. [Подробнее](modules/07-multi-stage-and-buildkit/basics.ru.md)

## Секрет сборки

<!-- match: секрет сборки, секреты сборки, build secret, build secrets, `--mount=type=secret` -->

Пароль или токен, доступный только на время шага `RUN` и не остающийся в слоях. [Подробнее](modules/07-multi-stage-and-buildkit/basics.ru.md)

## scratch

<!-- match: `scratch`, FROM scratch -->

Пустая основа образа: в нём только то, что скопировали сами. [Подробнее](modules/07-multi-stage-and-buildkit/basics.ru.md)

## Distroless

<!-- match: distroless -->

Образы только с приложением и нужными библиотеками — без shell и менеджера пакетов. [Подробнее](modules/08-image-optimization-and-security/basics.ru.md)

## Alpine

<!-- match: Alpine -->

Маленький дистрибутив Linux на musl вместо glibc, часто используемый как базовый образ. [Подробнее](modules/08-image-optimization-and-security/basics.ru.md)

## Non-root

<!-- match: non-root, `=USER` -->

Запуск процесса в контейнере не от root, чтобы взлом приложения давал меньше прав. [Подробнее](modules/08-image-optimization-and-security/basics.ru.md)

## Capabilities

<!-- match: capabilities, capability, `--cap-drop`, `--cap-add` -->

Части прав root в Linux, которые можно выдавать и отбирать по отдельности. [Подробнее](modules/13-security-deep-dive/basics.ru.md)

## seccomp

<!-- match: seccomp -->

Фильтр системных вызовов ядра. Docker по умолчанию применяет профиль, запрещающий опасные вызовы. [Подробнее](modules/13-security-deep-dive/basics.ru.md)

## no-new-privileges

<!-- match: no-new-privileges -->

Запрещает процессам получать новые права, например через setuid-программы. [Подробнее](modules/13-security-deep-dive/basics.ru.md)

## Сокет Docker

<!-- match: docker.sock, сокет Docker, сокета Docker, `/var/run/docker.sock` -->

Вход в API демона. Доступ к нему фактически равен правам root на хосте. [Подробнее](modules/13-security-deep-dive/basics.ru.md)

## Rootless

<!-- match: rootless -->

Режим, в котором сам демон и контейнеры работают от обычного пользователя. [Подробнее](modules/13-security-deep-dive/basics.ru.md)

## Namespaces

<!-- match: namespaces, namespace, пространства имён, пространств имён -->

Механизм ядра Linux, дающий процессу собственный взгляд на систему: процессы, сеть, файловые системы, пользователей. [Подробнее](modules/12-internals/basics.ru.md)

## cgroups

<!-- match: cgroups, cgroup -->

Механизм ядра Linux, который ограничивает и учитывает CPU, память и другие ресурсы группы процессов. [Подробнее](modules/12-internals/basics.ru.md)

## OverlayFS

<!-- match: OverlayFS, overlay2 -->

Файловая система, склеивающая слои образа и слой изменений контейнера в одно дерево. [Подробнее](modules/12-internals/basics.ru.md)

## Copy-on-write

<!-- match: copy-on-write -->

Файл из нижнего слоя копируется в слой контейнера только при первом изменении. [Подробнее](modules/12-internals/basics.ru.md)

## containerd

<!-- match: containerd -->

Сервис, который по поручению `dockerd` управляет жизненным циклом контейнеров и образами. [Подробнее](modules/12-internals/basics.ru.md)

## runc

<!-- match: runc -->

Низкоуровневая программа, которая настраивает namespaces и cgroups и запускает процесс контейнера по спецификации OCI. [Подробнее](modules/12-internals/basics.ru.md)

## OCI

<!-- match: OCI -->

Open Container Initiative — открытые стандарты формата образов, их запуска и распространения. [Подробнее](modules/12-internals/basics.ru.md)

## OOM

<!-- match: OOM, OOMKilled -->

Нехватка памяти: ядро убивает процесс, например при превышении лимита контейнера. [Подробнее](modules/14-troubleshooting/basics.ru.md)

## Код выхода 137

<!-- match: `137`, код 137, кодом 137 -->

128 + 9: процесс убит сигналом `SIGKILL` — из-за нехватки памяти или принудительной остановки. [Подробнее](modules/14-troubleshooting/basics.ru.md)

## Мультиплатформенный образ

<!-- match: мультиплатформенный, мультиплатформенные, мультиплатформенных, multi-platform -->

Один тег, за которым стоят образы для разных архитектур, например `linux/amd64` и `linux/arm64`. [Подробнее](modules/15-multi-platform-and-supply-chain/basics.ru.md)

## QEMU

<!-- match: QEMU -->

Эмулятор процессора: позволяет собирать образ под чужую архитектуру, но заметно медленнее. [Подробнее](modules/15-multi-platform-and-supply-chain/basics.ru.md)

## SBOM

<!-- match: SBOM -->

Software Bill of Materials — список компонентов и их версий внутри образа. [Подробнее](modules/15-multi-platform-and-supply-chain/basics.ru.md)

## Attestation и provenance

<!-- match: attestation, attestations, provenance -->

Прилагаемые к образу сведения о том, из чего, чем и как он собран. [Подробнее](modules/15-multi-platform-and-supply-chain/basics.ru.md)

## hadolint

<!-- match: hadolint -->

Линтер Dockerfile: находит рискованные и неэффективные конструкции. [Подробнее](tools/hadolint/basics.ru.md)

## dive

<!-- match: `dive` -->

Утилита для просмотра содержимого слоёв образа и поиска лишнего веса. [Подробнее](tools/dive/basics.ru.md)
