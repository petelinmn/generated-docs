---
title: "Словарь терминов: CI/CD"
lang: ru
track: cicd
kind: track
doc: glossary
slug: cicd
tags: [cicd, glossary]
versions: "GitHub Actions, GitLab CI/CD, actionlint, act"
status: draft
updated: 2026-12-09
---

# Словарь терминов: CI/CD

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## CI/CD

<!-- match: =CI/CD, =CI, =CD -->

Непрерывная интеграция (сборка и тесты на каждое изменение) и непрерывная доставка или развёртывание. [Подробнее](modules/01-what-is-cicd/basics.ru.md)

## Конвейер

<!-- match: конвейер, конвейера, конвейеры, конвейеров, конвейеру, конвейером, конвейере, pipeline, pipelines -->

Последовательность этапов от коммита до развёртывания. [Подробнее](modules/01-what-is-cicd/basics.ru.md)

## Workflow

<!-- match: workflow, workflows -->

YAML-файл в `.github/workflows`, описывающий автоматизированный процесс GitHub Actions. [Подробнее](modules/03-github-actions-basics/basics.ru.md)

## Job

<!-- match: =Job, =Jobs, `job`, `jobs` -->

Набор шагов, выполняемых на одном раннере; задания по умолчанию идут параллельно. [Подробнее](modules/05-workflow-syntax/basics.ru.md)

## Шаг

<!-- match: ~шаг, ~шага, ~шаги, ~шагов, ~шагу, ~шагом, ~step, ~steps -->

Одна команда (`run`) или действие (`uses`) внутри задания. [Подробнее](modules/05-workflow-syntax/basics.ru.md)

## Раннер

<!-- match: раннер, раннера, раннеры, раннеров, раннеру, раннером, runner, runners -->

Машина, которая выполняет задания workflow. [Подробнее](modules/03-github-actions-basics/basics.ru.md)

## Action

<!-- match: =Action, =Actions, `uses` -->

Готовый переиспользуемый шаг, подключаемый через `uses:`. [Подробнее](modules/07-reusable-workflows-and-actions/basics.ru.md)

## Триггер

<!-- match: триггер, триггера, триггеры, триггеров, триггеру, триггером, ~trigger, ~triggers, `on:` -->

Событие, которое запускает workflow: push, pull request, расписание, ручной запуск. [Подробнее](modules/05-workflow-syntax/basics.ru.md)

## Матрица сборки

<!-- match: матрица сборки, матрицы сборки, `matrix`, build matrix -->

Запуск одного задания с набором параметров (версии, ОС) параллельными копиями. [Подробнее](modules/05-workflow-syntax/basics.ru.md)

## Артефакт

<!-- match: артефакт, артефакта, артефакты, артефактов, артефакту, артефактом, artifact, artifacts -->

Файл — результат сборки или тестов, сохраняемый между заданиями. [Подробнее](modules/04-build-and-test/basics.ru.md)

## Кеш

<!-- match: ~кеш, ~кеша, ~кеши, ~кешу, ~кешем, ~кэш, ~кэша, ~cache, ~caching -->

Сохранение зависимостей и промежуточных результатов между запусками, чтобы ускорить сборку. [Подробнее](modules/17-performance-and-monorepos/basics.ru.md)

## Секрет

<!-- match: секрет, секрета, секреты, секретов, секрету, секретом, секретах, secret, secrets -->

Конфиденциальное значение (токен, пароль), хранимое в зашифрованном виде и скрываемое в логах. [Подробнее](modules/06-secrets-and-environments/basics.ru.md)

## Окружение

<!-- match: =Environment, =Environments, `environment` -->

Именованная цель развёртывания (staging, production) со своими секретами и правилами одобрения. [Подробнее](modules/06-secrets-and-environments/basics.ru.md)

## OIDC

<!-- match: =OIDC -->

Вход в облако по короткоживущему токену workflow вместо долгоживущего секрета. [Подробнее](modules/06-secrets-and-environments/basics.ru.md)

## Переиспользуемый workflow

<!-- match: переиспользуемый workflow, переиспользуемые workflow, reusable workflow, reusable workflows, `workflow_call` -->

Workflow, который можно вызвать из другого через `workflow_call`. [Подробнее](modules/07-reusable-workflows-and-actions/basics.ru.md)

## Образ контейнера

<!-- match: образ контейнера, образа контейнера, container image, container images, docker image -->

Неизменяемый шаблон для запуска контейнера; собирается и публикуется в реестр на этапе CI. [Подробнее](modules/08-containers-in-ci/basics.ru.md)

## Реестр

<!-- match: реестр, реестра, реестры, реестров, реестру, реестром, реестре, registry, registries -->

Хранилище образов контейнеров (GHCR, Docker Hub). [Подробнее](modules/08-containers-in-ci/basics.ru.md)

## Quality gate

<!-- match: quality gate, quality gates, контроль качества, `required status checks` -->

Условие, без которого изменение нельзя слить: тесты, покрытие, линтеры, ревью. [Подробнее](modules/09-quality-gates/basics.ru.md)

## Защита ветки

<!-- match: защита ветки, защиты ветки, защищённая ветка, branch protection, branch protection rules -->

Правила, запрещающие прямой push и требующие проверки и ревью перед слиянием. [Подробнее](modules/09-quality-gates/basics.ru.md)

## Семантическое версионирование

<!-- match: семантическое версионирование, семантического версионирования, semver, semantic versioning -->

Версия `MAJOR.MINOR.PATCH`: несовместимое изменение, новая функция, исправление. [Подробнее](modules/10-releases-and-versioning/basics.ru.md)

## Conventional Commits

<!-- match: conventional commits, conventional commit -->

Формат сообщений коммитов (`feat:`, `fix:`), по которому автоматически считают версию и changelog. [Подробнее](modules/10-releases-and-versioning/basics.ru.md)

## Blue-green

<!-- match: blue-green, blue/green -->

Две идентичные среды: трафик переключается на новую версию целиком и откатывается обратно. [Подробнее](modules/11-deployment-strategies/basics.ru.md)

## Canary

<!-- match: canary, канареечное развёртывание, канареечный релиз -->

Новая версия сначала получает малую долю трафика и расширяется по мере уверенности. [Подробнее](modules/11-deployment-strategies/basics.ru.md)

## Rolling update

<!-- match: rolling update, rolling deployment, плавающее обновление -->

Экземпляры заменяются новыми по несколько штук за раз, без простоя. [Подробнее](modules/11-deployment-strategies/basics.ru.md)

## Feature flag

<!-- match: feature flag, feature flags, feature toggle, флаг функции -->

Переключатель, включающий функцию без нового развёртывания. [Подробнее](modules/11-deployment-strategies/basics.ru.md)

## GitLab CI

<!-- match: gitlab ci, `.gitlab-ci.yml` -->

Встроенная в GitLab система CI/CD, настраиваемая файлом `.gitlab-ci.yml`. [Подробнее](modules/12-gitlab-ci/basics.ru.md)

## GitOps

<!-- match: gitops, argo cd, argocd -->

Желаемое состояние инфраструктуры хранится в Git, а агент в кластере приводит реальность к нему. [Подробнее](modules/13-gitops/basics.ru.md)

## Supply chain

<!-- match: supply chain, цепочка поставок, цепочки поставок, sbom, slsa, provenance -->

Всё, из чего собирается ПО: зависимости, сборочная среда, артефакты; SBOM — их список, SLSA — уровни защиты. [Подробнее](modules/15-supply-chain/basics.ru.md)

## Подпись артефакта

<!-- match: cosign, sigstore, подпись артефакта, подписи артефактов -->

Криптографическая подпись, подтверждающая происхождение и неизменность артефакта. [Подробнее](modules/15-supply-chain/basics.ru.md)

## Self-hosted runner

<!-- match: self-hosted runner, self-hosted runners, self-hosted -->

Собственный раннер на вашей инфраструктуре; даёт контроль, но требует защиты и обслуживания. [Подробнее](modules/16-self-hosted-runners/basics.ru.md)

## Монорепозиторий

<!-- match: монорепозиторий, монорепозитория, монорепозиториев, монорепозиторию, monorepo, monorepos -->

Один репозиторий для многих проектов; CI запускает только затронутые изменением части. [Подробнее](modules/17-performance-and-monorepos/basics.ru.md)

## DORA

<!-- match: =DORA, частота развёртываний, deployment frequency -->

Четыре метрики доставки: частота развёртываний, время изменения, доля неудач и время восстановления. [Подробнее](modules/18-metrics-and-troubleshooting/basics.ru.md)

## Trunk-based development

<!-- match: trunk-based, trunk-based development, gitflow, git flow -->

Работа короткими ветками в основную; Gitflow — модель с долгоживущими ветками. [Подробнее](modules/02-git-workflows/basics.ru.md)

## Pull request

<!-- match: pull request, pull requests, merge request, merge requests, пулл-реквест -->

Запрос на слияние ветки с ревью и автоматическими проверками. [Подробнее](modules/02-git-workflows/basics.ru.md)

## Pinning

<!-- match: закрепление версии, sha pinning -->

Фиксация зависимости или action по неизменяемому идентификатору (SHA), чтобы её нельзя было подменить. [Подробнее](modules/14-pipeline-security/basics.ru.md)

## Права токена

<!-- match: `permissions`, `github_token`, права токена -->

Минимальные права автоматического токена; по принципу наименьших привилегий задаются явно. [Подробнее](modules/14-pipeline-security/basics.ru.md)
