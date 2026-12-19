---
title: "Trivy: экспертная теория"
lang: ru
track: kubernetes
kind: library
doc: expert
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Trivy: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

> ⚠️ Проверить: Trivy в этой сессии не запускался. Команды и флаги сверены с официальной документацией (ветка main репозитория), вывод не приводится.

## Справочник

| Команда или флаг | Назначение |
|---|---|
| `trivy image NAME` | образ из локального движка или реестра |
| `trivy fs PATH` | каталог или файл |
| `trivy repo URL` | git-репозиторий |
| `trivy config PATH` | IaC и манифесты |
| `trivy k8s` | ресурсы кластера |
| `trivy sbom FILE` | готовый SBOM |
| `--scanners vuln,misconfig,secret,license` | какие проверки выполнять |
| `--severity` | уровни `UNKNOWN`…`CRITICAL` |
| `--ignore-unfixed` | только исправимое |
| `--exit-code` | код возврата при находках |
| `--format table\|json\|sarif\|cyclonedx\|spdx-json` | формат отчёта |
| `--output FILE` | записать отчёт в файл |
| `--image-src` | откуда брать образ (docker, containerd, podman, remote) |
| `--cache-dir`, `--skip-db-update` | кэш и база уязвимостей |
| `--ignorefile`, `--show-suppressed` | исключения |
| `--vex` | учесть VEX-документ |

## Внутреннее устройство

Для образа Trivy разбирает слои, находит пакетные базы ОС (apk, dpkg, rpm) и файлы зависимостей языков, строит список компонентов и сопоставляет их с базой уязвимостей. Проверки конфигурации — это правила (на Rego), применяемые к разобранным файлам. Поэтому результат зависит от свежести баз и правил: один и тот же образ сегодня и через месяц может дать разные отчёты.

## Подвохи

- **Дистрибутив без поддержки (EOL):** исправлений не будет, часть уязвимостей может не определяться.
- **Статически собранные бинарники и `scratch`:** пакетной базы нет, видно меньше.
- **Версия из дистрибутива с бэкпортом:** сравнивайте по данным дистрибутива, а не по номеру upstream.
- **Секрет, удалённый в следующем слое, остаётся в предыдущем.**
- **Первый запуск скачивает базу:** без сети и кэша он не выполнится.

## Компромиссы и альтернативы

- **Grype + Syft:** сканер и генератор SBOM от Anchore.
- **Docker Scout:** интеграция с Docker.
- **Сканеры реестров** (Harbor со встроенным Trivy): постоянная проверка хранимых образов.
- **kube-linter, Kyverno:** правила для манифестов и admission-контроль.

## Вопросы с собеседований

<details><summary>1. Что умеет проверять Trivy?</summary>

Уязвимости, ошибки конфигурации, секреты и лицензии в образах, файлах, репозиториях и кластерах.

→ [basics](basics.ru.md#сканирование-образа)

</details>

<details><summary>2. Какие сканеры включены для образа по умолчанию?</summary>

`vuln` и `secret`.

→ [basics](basics.ru.md#сканирование-образа)

</details>

<details><summary>3. Как заставить CI упасть на критических уязвимостях?</summary>

`--severity CRITICAL --exit-code 1`.

→ [advanced](advanced.ru.md#сборка-в-ci)

</details>

<details><summary>4. Что делает `--ignore-unfixed`?</summary>

Скрывает уязвимости без исправленной версии.

→ [advanced](advanced.ru.md#фильтрация)

</details>

<details><summary>5. Как оформить принятый риск?</summary>

Записать идентификатор в `.trivyignore` с обоснованием и пересматривать.

→ [advanced](advanced.ru.md#исключения)

</details>

<details><summary>6. Зачем сканировать уже опубликованные образы?</summary>

Новые уязвимости появляются после сборки.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>

<details><summary>7. Почему отчёт может измениться без изменения образа?</summary>

Обновилась база уязвимостей или правила.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>8. Почему `scratch`-образ даёт мало находок?</summary>

Нет пакетной базы; это не доказывает отсутствие уязвимостей.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>9. Удалили секрет в следующем слое — он исчез?</summary>

Нет, он остаётся в предыдущем слое.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Чем `config` отличается от kubeconform?</summary>

kubeconform проверяет схему, Trivy — небезопасные настройки.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [17 · Безопасность](../../modules/17-security/overview.ru.md)
- [Docker: минимальный образ](../../../docker/recipes/minimal-image/overview.ru.md)

## Источники

- [Trivy: документация](https://trivy.dev/docs/latest/)
- [Trivy: репозиторий](https://github.com/aquasecurity/trivy)
