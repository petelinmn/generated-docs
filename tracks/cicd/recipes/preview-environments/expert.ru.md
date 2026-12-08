---
title: "Preview-окружение для pull request: экспертная теория"
lang: ru
track: cicd
kind: recipe
doc: expert
slug: preview-environments
part: 3
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Preview-окружение для pull request: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Конвейер по метке с комментарием

`.github/workflows/preview.yml`:

```yaml
name: preview
on:
  pull_request:
    types: [opened, synchronize, reopened, labeled]
permissions:
  contents: read
concurrency:
  group: preview-${{ github.event.pull_request.number }}
  cancel-in-progress: false
jobs:
  image:
    if: >-
      github.event.pull_request.head.repo.full_name == github.repository &&
      contains(github.event.pull_request.labels.*.name, 'preview')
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
      - uses: docker/build-push-action@v7
        with:
          push: true
          context: .
          tags: ghcr.io/${{ github.repository }}:pr-${{ github.event.pull_request.number }}-${{ github.event.pull_request.head.sha }}
  deploy:
    needs: image
    runs-on: ubuntu-latest
    permissions:
      contents: read
      pull-requests: write
    environment:
      name: preview-${{ github.event.pull_request.number }}
      url: https://pr-${{ github.event.pull_request.number }}.preview.example.com
    env:
      PR: ${{ github.event.pull_request.number }}
      SHA: ${{ github.event.pull_request.head.sha }}
    steps:
      - uses: actions/checkout@v7
      - uses: azure/k8s-set-context@v5
        with:
          method: kubeconfig
          kubeconfig: ${{ secrets.PREVIEW_KUBE_CONFIG }}
      - run: bash preview-up.sh "$PR" "ghcr.io/${GITHUB_REPOSITORY,,}:pr-$PR-$SHA"
      - name: Comment once, then update
        run: |
          body="Preview: https://pr-$PR.preview.example.com (commit ${SHA::7})"
          gh pr comment "$PR" --body "$body" --edit-last --create-if-none
        env:
          GH_TOKEN: ${{ github.token }}
```

- Окружение создаётся только для pull request с меткой `preview` — это экономит ресурсы.
- Тег содержит SHA: новый коммит меняет шаблон pod'а и вызывает выкатку.
- `--edit-last --create-if-none` обновляет один комментарий вместо нового на каждый push.
- `environment.url` показывает кнопку перехода в интерфейсе pull request.
- Удаление при `closed` и по расписанию остаётся в отдельных workflow.

## Модель угроз

| Риск | Защита |
|---|---|
| Код из форка получает секреты | не использовать `pull_request_target` с checkout кода PR; форки исключать |
| Любой автор ветки выполняет код в кластере | отдельный кластер для preview без доступа к production |
| Pod читает API кластера | `automountServiceAccountToken: false` |
| Доступ к другим сервисам | `NetworkPolicy` с запретом по умолчанию |
| Настоящие данные в preview | синтетические данные и отдельные секреты |
| Учётные данные конвейера | права только на namespace с меткой preview, краткоживущие токены |

Право создавать namespace — кластерное: RBAC не умеет ограничить его префиксом имени. Для этого нужны admission-политики или отдельный кластер.

## Граничные случаи и альтернативы

- Namespace может застрять в `Terminating` из-за finalizer'ов: уборка должна это замечать.
- Образы закрытых pull request накапливаются в registry: чистите их тоже.
- Миграции базы для preview выполняйте в отдельной схеме или базе на окружение.
- Событие `closed` приходит и при слиянии, и при закрытии без слияния.
- При конфликте слияния workflow на `pull_request` не запускается.

| Подход | Плюс | Минус |
|---|---|---|
| Namespace на PR | дёшево, быстро | общая плоскость управления |
| Виртуальный кластер на PR | сильнее изоляция | сложнее и дороже |
| Argo CD ApplicationSet | декларативно, уборка встроена | нужен Argo CD |
| PaaS с preview | почти без настройки | привязка к поставщику |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Зачем проверять номер PR?</summary>

Он попадает в имя и команды.

→ [основы](basics.ru.md#поднять-и-убрать)

</details>

<details><summary>2. Почему исключены форки?</summary>

Нет секретов и нет доверия к коду.

→ [основы](basics.ru.md#workflow)

</details>

<details><summary>3. Что делает квота при превышении?</summary>

Отклоняет создание pod'ов.

→ [продвинутая](advanced.ru.md#квоты)

</details>

<details><summary>4. Зачем уборка по расписанию?</summary>

Событие закрытия может не сработать.

→ [продвинутая](advanced.ru.md#уборка-сирот)

</details>

<details><summary>5. Зачем SHA в теге?</summary>

Чтобы вызвать выкатку.

→ [эксперт](expert.ru.md#конвейер-по-метке-с-комментарием)

</details>

<details><summary>6. Может ли RBAC разрешить создавать только `pr-*`?</summary>

Нет.

→ [эксперт](expert.ru.md#модель-угроз)

</details>

<details><summary>7. Когда приходит `closed`?</summary>

При слиянии и при закрытии.

→ [эксперт](expert.ru.md#граничные-случаи-и-альтернативы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [11 · Стратегии развёртывания](../../modules/11-deployment-strategies/overview.ru.md)
- [14 · Безопасность конвейера](../../modules/14-pipeline-security/overview.ru.md)
- [Развёртывание в Kubernetes](../../recipes/deploy-to-kubernetes/overview.ru.md)
- [Образ в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)
- [GitHub CLI](../../tools/gh/overview.ru.md)
- [Пробы и ресурсы](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [Resource quotas](https://kubernetes.io/docs/concepts/policy/resource-quotas/)
- [Events that trigger workflows: pull_request](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#pull_request)
- [Secure use of pull_request_target](https://docs.github.com/en/actions/reference/security/secure-use)
- [Deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [gh pr comment](https://cli.github.com/manual/gh_pr_comment)
- [Pull Request Generator](https://argo-cd.readthedocs.io/en/stable/operator-manual/applicationset/Generators-Pull-Request/)
