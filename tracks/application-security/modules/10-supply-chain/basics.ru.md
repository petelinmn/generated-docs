---
title: "Зависимости и цепочка поставок: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Зависимости и цепочка поставок: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** менеджер пакетов (NuGet, pip, npm) · **Время:** ~1,5 ч

## Зачем это нужно

Один добавленный пакет тянет за собой другие. Ошибка в любом из них выполняется внутри твоего процесса с его правами.

## Термины

| Термин | Что это |
|---|---|
| CVE | идентификатор конкретной уязвимости |
| advisory | описание: затронутые и исправленные версии |
| CVSS | оценка серьёзности |
| прямая зависимость | указана в проекте |
| транзитивная | пришла через другой пакет |

## Проверка при восстановлении

NuGet по умолчанию проверяет пакеты при `restore` и предупреждает:

```text
NU1903: Package 'Newtonsoft.Json' 12.0.1 has a known high severity vulnerability, https://github.com/advisories/GHSA-5crp-9r3c-p9vr
```

| Код | Серьёзность |
|---|---|
| NU1901 | low |
| NU1902 | moderate |
| NU1903 | high |
| NU1904 | critical |

Для проектов на `net10.0` и новее проверяются и транзитивные пакеты. Для других экосистем есть `npm audit` и `pip-audit`.

## Что делать с находкой

1. Обновить пакет до исправленной версии.
2. Если исправления нет — проверить, используется ли уязвимая часть, ограничить ввод или заменить пакет.
3. Зафиксировать решение и срок пересмотра.

## Ошибки новичка

- ❌ Игнорировать предупреждения, «всё же работает» → ✅ исправлять или обоснованно принимать.
- ❌ Копировать имя пакета из случайной статьи → ✅ проверить автора и репозиторий.
- ❌ Не обновляться годами → ✅ небольшие регулярные обновления.

## Связанные материалы

- [Quality gates и сканирование зависимостей](../../../cicd/modules/09-quality-gates/overview.ru.md)

## Источники

- [Microsoft: Auditing package dependencies](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages)
- [OWASP Top 10:2025, A03](https://top10.owasp.org/2025/A03_2025-Software_Supply_Chain_Failures)
