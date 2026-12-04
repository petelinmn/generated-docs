---
title: "GitOps в конвейере: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# GitOps в конвейере: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Справочник по Argo CD (поля Application, статусы, команды) — в [Kubernetes: GitOps — экспертная теория](../../../kubernetes/modules/20-gitops/expert.ru.md).

## Справочник

### Где хранить «что где запущено»

| Схема | Как | Когда |
|---|---|---|
| Каталоги overlays на одной ветке | `overlays/<env>/kustomization.yaml` | по умолчанию |
| Отдельные values Helm на окружение | `values-<env>.yaml` | чарты Helm |
| Ветки окружений | `staging`, `production` | не рекомендуется: расхождение, конфликты |
| Репозиторий на окружение/кластер | `config-prod`, `config-stage` | жёсткое разделение доступа |
| Монорепозиторий (код + конфигурация) | каталог `deploy/` | маленькие команды; риск цикла CI |

### Как обновляется тег

| Кто | Механизм | Плюсы | Минусы |
|---|---|---|---|
| CI | коммит `newTag` / PR | явно, видно в истории CI | нужен токен на запись |
| Flux | `ImageRepository` + `ImagePolicy` + `ImageUpdateAutomation` | без кода в CI | доступ Flux к реестру и записи в Git |
| Argo CD Image Updater | ресурс `ImageUpdater`; запись `argocd` или `git` | без кода в CI | `argocd` не оставляет следа в Git |

### Flux 2.10 — ресурсы

| Ресурс | API | Ключевые поля |
|---|---|---|
| `GitRepository` | `source.toolkit.fluxcd.io/v1` | `url`, `ref.branch`, `interval`, `secretRef` |
| `Kustomization` | `kustomize.toolkit.fluxcd.io/v1` | `path`, `prune` (обязателен), `sourceRef`, `interval` (не меньше 60 с), `targetNamespace` |
| `ImageRepository` | `image.toolkit.fluxcd.io/v1` | `image`, `interval` |
| `ImagePolicy` | `image.toolkit.fluxcd.io/v1` | `imageRepositoryRef`, `policy.semver.range` |
| `ImageUpdateAutomation` | `image.toolkit.fluxcd.io/v1` | `sourceRef`, `git.checkout`, `git.commit`, `git.push`, `update.path`; стратегия — `Setters` |

### Пропуск CI коммитом

GitHub Actions пропускает workflow на `push` и `pull_request`, если в сообщении коммита есть `[skip ci]`, `[ci skip]`, `[no ci]`, `[skip actions]` или `[actions skip]`, либо трейлер `skip-checks: true`. Проверки таких workflow остаются в статусе Pending и могут заблокировать слияние с обязательными проверками.

## Внутреннее устройство

1. CI публикует образ `ghcr.io/example/shop:sha-abc1234` и коммитит тег в `shop-config`.
2. Агент опрашивает репозиторий (или получает webhook), видит новую ревизию.
3. Рендерит манифесты (`kustomize build overlays/staging`), сравнивает с живыми объектами.
4. Применяет разницу; Deployment запускает rolling update ([11 · Стратегии развёртывания](../11-deployment-strategies/basics.ru.md#recreate-и-rolling-update)).
5. Статус синхронизации и здоровья виден в агенте; CI об успехе выкладки не знает, если не спросит агента (CLI Argo CD, уведомления, commit status).

Отсюда главный разрыв GitOps: зелёный пайплайн значит «тег закоммичен», а не «версия работает».

## Подвохи

### Изменяемые теги

`newTag: latest` никогда не меняется в Git. Новый образ под тем же тегом агент не заметит, разные узлы могут держать разные образы, откат через Git невозможен. Теги — версия или SHA, для строгой фиксации — дайджест (`digest:` в `images`).

### Цикл CI

Если конфигурация лежит в том же репозитории, коммит тега из CI запускает CI снова. Коммиты `GITHUB_TOKEN` новых запусков не создают, но токен App или PAT — создают. Защита: фильтр путей (`paths-ignore: [deploy/**]`), `[skip ci]` в сообщении или отдельный config-репозиторий.

### Гонка при push

Два пайплайна, один config-репозиторий — второй push отклонён (`! [rejected] … (fetch first)`). Без повтора выкладка молча теряется. Решение — [повтор со свежего состояния](advanced.ru.md#гонки-пайплайнов).

### Откат — это revert

Ручной `kubectl rollout undo` в кластере с self-heal будет отменён агентом: Git по-прежнему описывает новую версию. Откат — `git revert` коммита с тегом (или PR со старым тегом).

### actionlint и новые входы actions

actionlint 1.7.12 знает старый список входов `create-github-app-token` и ругается на рекомендуемый `client-id`:

```console
$ actionlint .github/workflows/deliver.yml
deliver.yml:35:15: missing input "app-id" which is required by action "actions/create-github-app-token@v3". all required inputs are "app-id", "private-key" [action]
deliver.yml:38:11: input "client-id" is not defined in action "actions/create-github-app-token@v3". available inputs are "app-id", "github-api-url", "owner", … [action]
```

Это ложное срабатывание устаревшего встроенного списка; `app-id` пройдёт линтер, но объявлен устаревшим в самом action.

### Зелёный пайплайн, сломанная выкладка

CI закончил работу после коммита. Если новый под не проходит readiness, пайплайн об этом не узнает. Нужна обратная связь: уведомления агента, ожидание статуса синхронизации в отдельном job или commit status от агента.

## Компромиссы и альтернативы

- **Push из CI** — проще, сразу видно, прошла ли выкладка; цена — учётные данные кластера в CI и дрейф.
- **GitOps с коммитом из CI** — явная история и контроль в CI; цена — токен записи и гонки.
- **GitOps с image automation** — CI ничего не знает о выкладке; цена — меньше контроля, логика в кластере.
- **Kargo и подобные** — отдельный слой продвижения между окружениями поверх Argo CD.

## Вопросы с собеседований

<details><summary>1. Что такое GitOps по OpenGitOps?</summary>

Четыре принципа: желаемое состояние описано декларативно; хранится версионированно и неизменяемо; агенты сами вытягивают его (pull); и непрерывно приводят систему к нему (reconcile).

→ [basics](basics.ru.md#что-такое-gitops)

</details>

<details><summary>2. Чем pull-модель отличается от push?</summary>

В push CI сам применяет изменения в кластер и держит его учётные данные. В pull агент в кластере (Argo CD, Flux) читает Git и применяет; CI только меняет Git, доступа к кластеру у него нет.

→ [basics](basics.ru.md#push-и-pull)

</details>

<details><summary>3. Зачем отдельный репозиторий конфигурации?</summary>

История «что где запущено» отдельно от истории кода, свои права доступа и ревью; коммиты CI с тегами не засоряют код и не запускают сборку.

→ [basics](basics.ru.md#два-репозитория)

</details>

<details><summary>4. Почему окружения — каталоги overlays, а не ветки?</summary>

Ветки окружений расходятся, слияния между ними конфликтуют, разницу между окружениями трудно увидеть. Каталоги на одной ветке видны одним `diff`, продвижение — изменение одной строки.

→ [basics](basics.ru.md#окружения-как-overlays)

</details>

<details><summary>5. Как CI сообщает GitOps о новой версии?</summary>

Коммитит новый тег образа в конфигурацию окружения (`images.newTag` в kustomization, values Helm) или открывает PR; агент замечает коммит и синхронизирует.

→ [basics](basics.ru.md#ci-меняет-тег)

</details>

<details><summary>6. Что будет, если два пайплайна одновременно обновят config-репозиторий?</summary>

Второй push отклонён как non-fast-forward. Скрипт должен начать заново со свежего состояния и повторить push; изменения разных файлов не конфликтуют.

→ [advanced](advanced.ru.md#гонки-пайплайнов)

</details>

<details><summary>7. Как продвигать версию в production в GitOps?</summary>

PR в config-репозиторий, который переносит тег из staging в production; ревью и слияние PR и есть решение о выкладке.

→ [advanced](advanced.ru.md#продвижение-через-pr)

</details>

<details><summary>8. Каким токеном CI пишет в другой репозиторий?</summary>

`GITHUB_TOKEN` действует только на свой репозиторий. Нужен токен GitHub App (`actions/create-github-app-token`) с доступом к конкретному репозиторию или fine-grained PAT; App предпочтительнее.

→ [advanced](advanced.ru.md#токен-для-чужого-репозитория)

</details>

<details><summary>9. Что такое Flux image automation?</summary>

`ImageRepository` сканирует реестр, `ImagePolicy` выбирает тег (например, по semver), `ImageUpdateAutomation` коммитит его в Git по маркерам в YAML — обновление тега без CI.

→ [advanced](advanced.ru.md#flux-image-automation)

</details>

<details><summary>10. Почему тег `latest` ломает GitOps?</summary>

В Git ничего не меняется, когда `latest` указывает на новый образ: агент не видит изменений, откат через Git невозможен, на разных узлах может работать разное.

→ [expert](expert.ru.md#изменяемые-теги)

</details>

<details><summary>11. Как не зациклить CI, который сам коммитит?</summary>

Коммиты `GITHUB_TOKEN` не запускают workflow; при PAT — фильтр путей, `[skip ci]` в сообщении или отдельный config-репозиторий.

→ [expert](expert.ru.md#цикл-ci)

</details>

<details><summary>12. Как откатить выкладку в GitOps?</summary>

`git revert` коммита с тегом в config-репозитории; агент вернёт кластер. Ручной откат в кластере будет отменён self-heal.

→ [expert](expert.ru.md#откат--это-revert)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/expert.ru.md)
- [Kubernetes: Kustomize](../../../kubernetes/modules/14-kustomize/overview.ru.md)

## Источники

- [OpenGitOps: Principles](https://opengitops.dev/)
- [Flux: Automate image updates to Git](https://fluxcd.io/flux/guides/image-update/)
- [Flux: GitRepositories](https://fluxcd.io/flux/components/source/gitrepositories/)
- [Argo CD Image Updater](https://argocd-image-updater.readthedocs.io/)
- [GitHub Docs: Skipping workflow runs](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/skip-workflow-runs)
- [Kustomize: images](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/images/)
