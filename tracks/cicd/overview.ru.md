---
title: "CI/CD"
lang: ru
track: cicd
kind: track
doc: overview
slug: cicd
tags: [ci-cd, ci, continuous-delivery, github-actions, pipeline, deployment]
versions: "GitHub Actions, GitLab CI/CD, actionlint, act"
default_level: 4
status: draft
updated: 2026-12-28
---

# CI/CD

🌐 **Русский** · [English](overview.en.md)

## Коротко

CI/CD — практика, при которой каждое изменение кода автоматически собирается, проверяется и доставляется до окружения. **Непрерывная интеграция** (continuous integration, CI) запускает сборку и тесты на каждый коммит и pull request. **Непрерывная доставка** (continuous delivery) держит каждую сборку готовой к выпуску, а **непрерывное развёртывание** (continuous deployment) выкатывает её без ручного шага. Всё это описывается как **конвейер** (pipeline) в файле рядом с кодом и выполняется на **раннерах**. Основной инструмент трека — GitHub Actions; GitLab CI/CD разобран для сравнения.

**Пререквизиты:** Git, основы [Linux](../linux/overview.ru.md) (shell, bash-скрипты) и [Docker](../docker/overview.ru.md) (образы, Dockerfile).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Где запускать | репозиторий на GitHub (бесплатные раннеры для публичных репозиториев) |
| CLI | `git`, `gh` (GitHub CLI) |
| Проверка workflow | actionlint — статический анализ файлов `.github/workflows/*.yml` |
| Локальный запуск | act — выполняет workflow локально в контейнерах Docker |
| Код модуля | `code/` — `examples/NN-name/.github/workflows/*.yml` с исходниками проекта, `solutions/`, `tests/*.bats` |
| Запустить все тесты модуля | `bats tests` в папке `code/`: actionlint для всех workflow; запуск через act помечен как интеграционный и пропускается без Docker |

> ⚠️ Workflow с публикацией, развёртыванием и секретами запускайте только в своём тестовом репозитории. Не храните секреты в YAML — только в Secrets репозитория или окружения.

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Что такое CI/CD](modules/01-what-is-cicd/overview.ru.md) — CI, delivery и deployment, конвейер, артефакты, обратная связь, trunk-based development
- [02 · Git для CI/CD](modules/02-git-workflows/overview.ru.md) — стратегии ветвления, pull request, защищённые ветки, обязательные проверки, теги
- [03 · Основы GitHub Actions](modules/03-github-actions-basics/overview.ru.md) — workflow, события, jobs и steps, раннеры, готовые actions, логи
- [04 · Сборка и тесты в CI](modules/04-build-and-test/overview.ru.md) — матрица версий, кэш зависимостей, отчёты тестов, артефакты
- [05 · Синтаксис workflow](modules/05-workflow-syntax/overview.ru.md) — выражения и контексты, условия, выходы jobs, `needs`, `concurrency`, фильтры путей
- [06 · Секреты и окружения](modules/06-secrets-and-environments/overview.ru.md) — secrets и variables, environments, ручное подтверждение, права `GITHUB_TOKEN`

### Часть 2. Продвинутые темы

- [07 · Переиспользование](modules/07-reusable-workflows-and-actions/overview.ru.md) — reusable workflows, composite actions, собственные actions на JavaScript и Docker
- [08 · Контейнеры в CI](modules/08-containers-in-ci/overview.ru.md) — сборка образов, кэш buildx, публикация в GHCR, service containers для тестов
- [09 · Контроль качества](modules/09-quality-gates/overview.ru.md) — линтеры, покрытие, SAST, сканирование зависимостей, Dependabot и Renovate
- [10 · Релизы и версии](modules/10-releases-and-versioning/overview.ru.md) — semver, Conventional Commits, changelog, автоматизация релизов, публикация пакетов
- [11 · Стратегии развёртывания](modules/11-deployment-strategies/overview.ru.md) — rolling, blue-green, canary, feature flags, откат, миграции БД
- [12 · GitLab CI/CD](modules/12-gitlab-ci/overview.ru.md) — `.gitlab-ci.yml`, stages, rules, раннеры, сравнение с GitHub Actions

### Часть 3. Темы для опытных

- [13 · GitOps](modules/13-gitops/overview.ru.md) — pull-модель развёртывания, Argo CD и Flux, продвижение между окружениями
- [14 · Безопасность конвейера](modules/14-pipeline-security/overview.ru.md) — OIDC вместо долгоживущих ключей, закрепление actions по SHA, инъекции в скриптах, `pull_request_target`
- [15 · Цепочка поставок](modules/15-supply-chain/overview.ru.md) — SLSA, provenance и attestations, подпись артефактов, SBOM
- [16 · Self-hosted раннеры](modules/16-self-hosted-runners/overview.ru.md) — свои раннеры, эфемерные раннеры, Actions Runner Controller в Kubernetes, стоимость
- [17 · Скорость и монорепозитории](modules/17-performance-and-monorepos/overview.ru.md) — кэширование, сборка только изменённого, разбиение тестов, нестабильные тесты
- [18 · Метрики и диагностика](modules/18-metrics-and-troubleshooting/overview.ru.md) — метрики DORA, наблюдаемость конвейера, разбор упавших запусков

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Инструменты

- [actionlint](tools/actionlint/overview.ru.md) — статическая проверка workflow GitHub Actions
- [act](tools/act/overview.ru.md) — локальный запуск workflow
- [GitHub CLI](tools/gh/overview.ru.md) — запуск и просмотр workflow из терминала
- [pre-commit](tools/pre-commit/overview.ru.md) — проверки до коммита, те же, что в CI

## Рецепты

- [CI для .NET-приложения](recipes/ci-for-dotnet-app/overview.ru.md) — сборка, тесты, покрытие, кэш NuGet
- [CI для Python-проекта](recipes/ci-for-python-app/overview.ru.md) — uv, матрица версий Python, pytest, линтеры
- [Образ Docker в GHCR](recipes/docker-image-to-ghcr/overview.ru.md) — сборка, теги, кэш и публикация по тегу релиза
- [Развёртывание в Kubernetes](recipes/deploy-to-kubernetes/overview.ru.md) — выкатка образа в кластер с окружениями и откатом
- [Автоматические релизы](recipes/automated-releases/overview.ru.md) — версия и changelog из Conventional Commits
- [Preview-окружение для pull request](recipes/preview-environments/overview.ru.md) — временное окружение на каждый PR

## Проекты

- [Конвейер от коммита до продакшена](projects/commit-to-production/overview.ru.md) — CI, образ, staging и production с подтверждением, откат
- [Укрепить конвейер](projects/harden-a-pipeline/overview.ru.md) — найти и исправить проблемы безопасности и скорости в готовом workflow

## Связанные треки

- [Микросервисы](../microservices/modules/12-deployment/overview.ru.md) — независимые конвейеры, безопасные выпуски, GitOps
- [Docker](../docker/overview.ru.md) — образы, которые собирает конвейер; см. [Docker: реестры и CI](../docker/modules/11-registries-and-ci/overview.ru.md)
- [Kubernetes](../kubernetes/overview.ru.md) — куда выкатывают; см. [Kubernetes: GitOps и Argo CD](../kubernetes/modules/20-gitops/overview.ru.md)
- [Linux](../linux/overview.ru.md) — shell и bash-скрипты в шагах конвейера
- [C# / .NET](../csharp/overview.ru.md), [Python](../python/overview.ru.md) — приложения, которые собирает и тестирует CI
- [Безопасность инфраструктуры: безопасность IaC и цепочка поставок](../infrastructure-security/modules/09-supply-chain-and-artifacts/overview.ru.md)
- [Тестирование](../testing/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)
- [Unity](../unity/overview.ru.md)
- [11 · Распространение (Rust CLI)](../rust-cli/modules/11-distribution/overview.ru.md)

## Источники

- [Документация GitHub Actions](https://docs.github.com/en/actions)
- [Синтаксис workflow GitHub Actions](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [Документация GitLab CI/CD](https://docs.gitlab.com/ci/)
- [actionlint](https://github.com/rhysd/actionlint)
- [act](https://github.com/nektos/act)
