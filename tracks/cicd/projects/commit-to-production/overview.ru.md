---
title: "Проект: конвейер от коммита до продакшена"
lang: ru
track: cicd
kind: project
doc: overview
slug: commit-to-production
part: 2
tags: [github-actions, ci, cd, deployment, rollback]
status: draft
updated: 2026-12-04
---

# Проект: конвейер от коммита до продакшена

🌐 **Русский** · [English](overview.en.md)

> Собираем полный конвейер для небольшого приложения: проверки на pull request, сборка образа, выкладка в staging, ручное подтверждение и выкладка в production, откат. Закрепляет workflow, окружения, контейнеры и стратегии выкладки.

**Закрепляет модули:** [03 · Основы GitHub Actions](../../modules/03-github-actions-basics/overview.ru.md), [04 · Сборка и тесты](../../modules/04-build-and-test/overview.ru.md), [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md), [08 · Контейнеры в CI](../../modules/08-containers-in-ci/overview.ru.md), [11 · Стратегии выкладки](../../modules/11-deployment-strategies/overview.ru.md)  
**Время:** ~6–8 ч

## Требования

### Обязательные

- Workflow `ci.yml`: на каждый pull request — линтер, тесты и сборка; результат — обязательная проверка ветки `main`.
- Workflow `release.yml`: на push в `main` — сборка образа и публикация в реестр с тегом по коммиту.
- Окружения `staging` и `production` (GitHub Environments): staging — автоматически, production — после ручного подтверждения.
- Секреты — только в Environments и только в шаге, где они нужны; права `GITHUB_TOKEN` минимальные (`permissions:`).
- Откат: workflow с ручным запуском, принимающий тег образа и выкладывающий предыдущую версию.

### Дополнительные

- Кэш зависимостей и матрица версий платформы.
- Проверка образа сканером уязвимостей до публикации.
- Автоматическая проверка работоспособности (smoke test) после выкладки.

## Архитектура

```mermaid
flowchart LR
    PR[Pull request] --> CI[ci.yml: lint, test, build]
    CI --> M[Merge to main]
    M --> R[release.yml: build and push image]
    R --> S[Deploy to staging]
    S --> A{Manual approval}
    A --> P[Deploy to production]
    P --> RB[Rollback workflow]
```

Образ собирается один раз и в production попадает тот же образ, что был проверен в staging.

## Этапы

1. Тестовое приложение (подойдёт любое из ваших проектов) и Dockerfile.
2. `ci.yml` и обязательные проверки ветки.
3. Публикация образа с тегом по коммиту.
4. Окружения и ручное подтверждение.
5. Шаг выкладки (для учебных целей — в локальный кластер или на тестовую VM).
6. Workflow отката.
7. Дополнительно: сканер, smoke test, кэш.
8. Описание конвейера в README.

## Критерии готовности

- `main` нельзя изменить без прошедших проверок.
- Production-выкладка не стартует без подтверждения.
- Откат возвращает предыдущий тег образа за одну операцию.
- В логах workflow нет значений секретов; `permissions:` заданы явно.

## Подсказки

<details><summary>Застрял на подтверждении</summary>

Ручное подтверждение задаётся не в workflow, а в настройках окружения репозитория (Required reviewers); в job достаточно указать `environment: production` ([06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
