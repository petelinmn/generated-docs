---
title: "Зависимости и цепочка поставок: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Зависимости и цепочка поставок: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Фиксация версий

Lock-файл записывает точные версии всего дерева и их хеши.

| Экосистема | Файл | Строгая установка |
|---|---|---|
| NuGet | `packages.lock.json` (`RestorePackagesWithLockFile`) | `dotnet restore --locked-mode` |
| npm | `package-lock.json` | `npm ci` |
| uv | `uv.lock` | `uv sync --locked` |
| pip | `requirements.txt` с `--hash` | `pip install --require-hashes` |

## Атаки на реестры

| Атака | Суть | Защита |
|---|---|---|
| typosquatting | имя, похожее на популярное | проверка имени и ревью новых пакетов |
| dependency confusion | публичный пакет с именем внутреннего | сопоставление пакетов источникам, резерв имени |
| захват учётной записи | вредоносная версия законного пакета | lock-файл, задержка перед обновлением, MFA у авторов |
| вредоносные сценарии установки | код выполняется при установке | отключать сценарии, изолировать сборку |

## Проверка целостности

```python
import hashlib

expected = hashlib.sha256(b"package contents").hexdigest()
for data in [b"package contents", b"package contents + backdoor"]:
    print(hashlib.sha256(data).hexdigest() == expected)
```

```text
True
False
```

Хеш подтверждает, что получен тот же файл, что и раньше, но не то, что он безвреден.

## SBOM, подписи, происхождение

- **SBOM** — перечень компонентов сборки (форматы SPDX, CycloneDX). Когда объявляют уязвимость, по нему находят затронутые приложения.
- **Подпись** подтверждает, кто выпустил артефакт.
- **Provenance** описывает, из какого кода и каким конвейером он собран (фреймворк SLSA).

## Защита конвейера

- Фиксируй сторонние действия CI по хешу коммита.
- Давай токенам сборки минимальные права.
- Не передавай секреты сборкам из чужих форков.
- Защищай основную ветку и требуй ревью.

## Лучшие практики

- Автоматические PR с обновлениями и тесты, которые им доверяют.
- Сканирование при каждой сборке и по расписанию: новые CVE появляются для старого кода.
- Минимальные базовые образы.

## Частые ошибки

- ❌ `npm install` в CI вместо `npm ci`.
- ❌ Тег `latest` для образа → ✅ дайджест.
- ❌ Сканировать только прямые зависимости.

## Связанные материалы

- [Цепочка поставок в CI/CD](../../../cicd/modules/15-supply-chain/overview.ru.md)

## Источники

- [NuGet: lock file](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files#locking-dependencies)
- [pip: secure installs](https://pip.pypa.io/en/stable/topics/secure-installs/)
- [SLSA](https://slsa.dev/spec/)
- [CycloneDX](https://cyclonedx.org/specification/overview/)
