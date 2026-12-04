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

1. Т
2. е
3. с
4. т
5. о
6. в
7. о
8. е
9.  
10. п
11. р
12. и
13. л
14. о
15. ж
16. е
17. н
18. и
19. е
20.  
21. (
22. п
23. о
24. д
25. о
26. й
27. д
28. ё
29. т
30.  
31. л
32. ю
33. б
34. о
35. е
36.  
37. и
38. з
39.  
40. в
41. а
42. ш
43. и
44. х
45.  
46. п
47. р
48. о
49. е
50. к
51. т
52. о
53. в
54. )
55.  
56. и
57.  
58. D
59. o
60. c
61. k
62. e
63. r
64. f
65. i
66. l
67. e
68. .

## Критерии готовности

- `
- m
- a
- i
- n
- `
-  
- н
- е
- л
- ь
- з
- я
-  
- и
- з
- м
- е
- н
- и
- т
- ь
-  
- б
- е
- з
-  
- п
- р
- о
- ш
- е
- д
- ш
- и
- х
-  
- п
- р
- о
- в
- е
- р
- о
- к
- .

## Подсказки

<details><summary>Застрял на подтверждении</summary>

Ручное подтверждение задаётся не в workflow, а в настройках окружения репозитория (Required reviewers); в job достаточно указать `environment: production` ([06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
