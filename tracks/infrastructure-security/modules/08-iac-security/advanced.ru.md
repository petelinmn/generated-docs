---
title: "Безопасность инфраструктуры как кода: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 08-iac-security
part: 2
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
versions: "Python 3.14 (модель / model); Terraform, Checkov, tfsec/Trivy, OPA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Безопасность инфраструктуры как кода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Конвейер

1. IDE и pre-commit: быстрые проверки, секреты.
2. Запрос на слияние: статический анализ кода, проверки политик, `plan` с разбором результата.
3. Применение: только из конвейера с минимальными правами, ревью обязательно.
4. После применения: сверка с реальным состоянием, поиск дрейфа.

## Политики как код

Правила организации («все хранилища шифруются», «порты управления закрыты») записывают на языке политик (например, Rego в OPA) и применяют и к коду, и к плану, и к кластеру ([допуск в Kubernetes](../06-kubernetes-security/overview.ru.md)). Одна политика — единое поведение везде.

## Состояние и секреты

Файл состояния инструмента (например, Terraform) может содержать секреты в открытом виде: храните его в зашифрованном удалённом хранилище с блокировкой и ограниченным доступом. Не записывайте секреты в код: передавайте ссылки на хранилище секретов ([секреты](../04-secrets-management/overview.ru.md)).

## Модули и зависимости

Используйте проверенные модули с закреплёнными версиями; провайдеры и модули — часть [цепочки поставок](../09-supply-chain-and-artifacts/overview.ru.md).

## Защита самого конвейера

Учётная запись конвейера часто имеет широкие права: используйте краткоживущие учётные данные (OIDC), отдельные роли для плана и применения, защиту веток и обязательное ревью.

## Ограничения сканеров

Сканер видит код, но не поведение: он не знает, что публичный бакет — намеренный сайт, и не находит логических ошибок. Ложные срабатывания разбирают, а не отключают правило целиком.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [Terraform: Sensitive data in state](https://developer.hashicorp.com/terraform/language/state/sensitive-data)
- [Checkov documentation](https://www.checkov.io/1.Welcome/What%20is%20Checkov.html)
- [Trivy: Misconfiguration scanning](https://trivy.dev/latest/docs/scanner/misconfiguration/)
- [Open Policy Agent: Policy Language](https://www.openpolicyagent.org/docs/latest/policy-language/)
- [OWASP: Infrastructure as Code Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Infrastructure_as_Code_Security_Cheat_Sheet.html)
