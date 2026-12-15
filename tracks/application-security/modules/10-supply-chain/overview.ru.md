---
title: "Зависимости и цепочка поставок"
lang: ru
track: application-security
kind: module
doc: overview
slug: 10-supply-chain
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Зависимости и цепочка поставок

🌐 **Русский** · [English](overview.en.md)

## Коротко

Большая часть кода приложения написана не тобой. Уязвимость или вредоносный код в пакете, образе или шаге сборки становится твоей проблемой. В OWASP Top 10:2025 это отдельная категория A03 Software Supply Chain Failures.

## Ключевые идеи

- Знай, что входит в приложение, включая транзитивные зависимости.
- Фиксируй версии и проверяй хеши.
- Проверяй зависимости на известные уязвимости автоматически и обновляй их.
- Новый пакет — это доверие его автору и всем его зависимостям.
- Защищай сборку: у неё есть секреты и право публиковать.

## Минимальный пример

```bash
dotnet package list --vulnerable
```

```text
Project `app` has the following vulnerable packages
   [net11.0]: 
   Top-level Package      Requested   Resolved   Severity   Advisory URL                                     
   > Newtonsoft.Json      12.0.1      12.0.1     High       https://github.com/advisories/GHSA-5crp-9r3c-p9vr
```

## Когда применять, а когда нет

- ✅ В любом проекте с внешними пакетами, начиная с первого.
- ❌ Не добавляй зависимость ради нескольких строк, которые можно написать самому.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | чужой код в проекте, CVE, проверка уязвимых пакетов |
| [2. Продвинутая теория](advanced.ru.md) | lock-файлы, атаки на реестры, SBOM и подписи |
| [3. Экспертная теория](expert.ru.md) | происхождение артефактов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 10-supply-chain level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 10-supply-chain level 6` |

## Связанные материалы

- Пререквизиты: [09 · Секреты и конфигурация](../09-secrets-and-configuration/overview.ru.md)
- В сборке: [цепочка поставок в CI/CD](../../../cicd/modules/15-supply-chain/overview.ru.md), [SBOM и происхождение образов](../../../docker/modules/15-multi-platform-and-supply-chain/overview.ru.md), [Trivy](../../../kubernetes/tools/trivy/overview.ru.md)
- Подписи: [цифровые подписи](../../../cryptography/modules/06-digital-signatures/overview.ru.md)
- Следующий шаг: [11 · Безопасность API](../11-api-security/overview.ru.md)
- [Безопасность инфраструктуры: цепочка поставок и артефакты](../../../infrastructure-security/modules/09-supply-chain-and-artifacts/overview.ru.md)
