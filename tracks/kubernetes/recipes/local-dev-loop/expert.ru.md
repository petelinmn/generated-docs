---
title: "Цикл разработки: экспертная теория"
lang: ru
track: kubernetes
kind: recipe
doc: expert
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2026-12-07
---

# Цикл разработки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Способы доставки изменений

| Способ | Скорость | Что нужно | Проверено |
|---|---|---|---|
| build → `kind load` → новый тег | средняя | kind | да |
| тот же тег + `rollout restart` | средняя | `IfNotPresent` | да |
| локальный реестр и push | средняя | настройка кластера | нет |
| `kubectl cp` / sync | высокая | перезагрузка кода в приложении, `tar` | копирование — да |
| Skaffold `dev` | высокая | `skaffold.yaml` | нет |
| Tilt `up` | высокая | `Tiltfile` | нет |
| ephemeral-контейнер для отладки | — | `kubectl debug` | нет |

> ⚠️ Проверить: строки со статусом «нет» — по документации инструментов.

## Внутреннее устройство

`kind load` экспортирует образ из Docker и импортирует в containerd внутри узла-контейнера. kubelet при `IfNotPresent` использует уже имеющийся образ с таким именем. Deployment создаёт новые поды только при изменении **шаблона** — имени и тега образа, а не содержимого образа.

## Подвохи

- **Имя образа без реестра** в кластере выглядит как `docker.io/learn/dev-web`: политика `Always` приведёт к попытке скачать его из Docker Hub.
- **`imagePullPolicy` по умолчанию** зависит от тега в момент создания объекта.
- **Многоузловой kind:** образ загружается на все узлы кластера, это занимает время.
- **port-forward не балансирует** — он идёт в один под.
- **Изменения через `exec`/`cp` не воспроизводимы.**

> ⚠️ Проверить: поведение на многоузловом кластере здесь не проверялось.

## Компромиссы и альтернативы

- **Разработка без Kubernetes** (Compose, локальный процесс) быстрее, но не показывает особенностей кластера.
- **Удалённая разработка в кластере** (Telepresence, mirrord): локальный процесс с трафиком из кластера.
- **CI-проверка** на kind перед слиянием.

> ⚠️ Проверить: Telepresence и mirrord — по документации; не запускались.

## Вопросы с собеседований

<details><summary>1. Как доставить локальный образ в kind?</summary>

`kind load docker-image <образ> --name <кластер>`.

→ [basics](basics.ru.md#первый-запуск)

</details>

<details><summary>2. Пересобрали образ с тем же тегом — почему ничего не изменилось?</summary>

Шаблон Deployment не изменился, новые поды не создаются.

→ [basics](basics.ru.md#тот-же-тег-не-обновляет-поды)

</details>

<details><summary>3. Как надёжно обновлять в цикле разработки?</summary>

Уникальный тег на каждую сборку и `kubectl set image`.

→ [basics](basics.ru.md#скрипт-цикла)

</details>

<details><summary>4. Зачем `imagePullPolicy: IfNotPresent`?</summary>

Чтобы использовать загруженный образ, а не искать его в реестре.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>5. Чем опасен тег `latest` локально?</summary>

Политика по умолчанию `Always`: кластер пойдёт в реестр.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>

<details><summary>6. Достаточно ли `kubectl cp` для обновления кода?</summary>

Нет: процесс должен перечитать код, и изменения пропадут с подом.

→ [advanced](advanced.ru.md#копирование-файлов-без-пересборки)

</details>

<details><summary>7. Что делает `port-forward`?</summary>

Туннелирует локальный порт в один под.

→ [advanced](advanced.ru.md#доступ-с-машины-разработчика)

</details>

<details><summary>8. Что автоматизируют Skaffold и Tilt?</summary>

Слежение за файлами, сборку, доставку и обновление манифестов.

→ [advanced](advanced.ru.md#skaffold-и-tilt)

</details>

<details><summary>9. Когда Kubernetes для разработки избыточен?</summary>

Когда не нужно поведение кластера: проще Compose или локальный запуск.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>10. Что даст хэш исходников в теге?</summary>

Одинаковый код — тот же тег и никакого лишнего обновления.

→ [basics](basics.ru.md#скрипт-цикла)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [20 · GitOps](../../modules/20-gitops/overview.ru.md)
- [Деплой без простоя](../zero-downtime-deploy/overview.ru.md)

## Источники

- [kind: Quick start](https://kind.sigs.k8s.io/docs/user/quick-start/)
- [Kubernetes: Images](https://kubernetes.io/docs/concepts/containers/images/)
