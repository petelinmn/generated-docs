---
title: "Секреты и окружения"
lang: ru
track: cicd
kind: module
doc: overview
slug: 06-secrets-and-environments
part: 1
levels: [1, 2, 3, 4]
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Секреты и окружения

🌐 **Русский** · [English](overview.en.md)

> Как дать конвейеру доступ к паролям и токенам, не показав их в логах, и как не дать недопроверенному коду выкатиться в production.

## Коротко

**Секреты** — зашифрованные значения (токены, пароли), которые GitHub подставляет в job и маскирует в логах. **Переменные** (`vars`) — открытая конфигурация. **Окружения** (environments) — `staging`, `production`: у них свои секреты и правила защиты — ручное одобрение, задержка, разрешённые ветки. **`GITHUB_TOKEN`** — автоматический токен job, его права задаются ключом `permissions`.

## Ключевые идеи

- Секрет передают в шаг через `env`, а не подставляют в текст скрипта.
- Маскирование ловит только точную строку: преобразованный секрет утекает.
- Несуществующий секрет — пустая строка, без ошибки.
- `secrets` недоступен в `if` — проверка через `env`.
- `permissions`: указали одно право — остальные `none`; минимум прав на каждый job.
- Секреты окружения доступны только после прохождения его правил защиты.
- PR из форков не получают секретов, а `GITHUB_TOKEN` у них только для чтения.

## Минимальный пример

```yaml
name: Secrets
on: workflow_dispatch
permissions:
  contents: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: staging
    env:
      HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}
    steps:
      - run: echo "region=${{ vars.REGION }}"
      - name: Use the secret
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          echo "token: $API_TOKEN"
          echo "length: ${#API_TOKEN}"
          echo "base64: $(printf %s "$API_TOKEN" | base64)"
      - if: env.HAS_TOKEN == 'true'
        run: echo "token is configured"
      - run: echo "missing secret is '${{ secrets.NOT_SET }}'"
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Значение | Где хранить |
|---|---|
| Токен, пароль, ключ | секрет (репозиторий или окружение) |
| Регион, URL, имя кластера | переменная `vars` |
| Разные значения для staging и production | секреты и переменные окружений |
| Доступ к облаку | OIDC без долгоживущих ключей ([14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md)) |
| Значение нужно в `if` | переменная или производный флаг в `env`, не секрет |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | секреты, переменные `vars`, окружения, права `GITHUB_TOKEN` |
| [2. Продвинутая теория](advanced.ru.md) | маскирование и его пределы, секреты в условиях, `permissions`, защита окружений, форки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 06-secrets-and-environments level 5` |
| 6. Тесты | пока не создан — `/learn cicd 06-secrets-and-environments level 6` |

## Связанные материалы

- Раньше: [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md)
- Дальше: [07 · Переиспользование](../07-reusable-workflows-and-actions/overview.ru.md)
- Секреты в кластере: [Kubernetes: ConfigMap и Secret](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)
- Конфигурация контейнеров: [Docker: конфигурация во время запуска](../../../docker/modules/10-runtime-configuration/overview.ru.md)
- Атаки на конвейер и OIDC: [14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md)
- [act](../../tools/act/overview.ru.md)
- [GitHub CLI (gh)](../../tools/gh/overview.ru.md)
- [CI для Python-проекта](../../recipes/ci-for-python-app/overview.ru.md)
- [Развёртывание в Kubernetes](../../recipes/deploy-to-kubernetes/overview.ru.md)
- [Облака: идентичность и доступ](../../../cloud/modules/02-identity-and-access/overview.ru.md)
- [Облака: секреты и конфигурация](../../../cloud/modules/11-secrets-and-configuration/overview.ru.md)
- Безопасность приложений: [Секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
