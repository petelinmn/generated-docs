---
title: "Trivy: продвинутая теория"
lang: ru
track: kubernetes
kind: library
doc: advanced
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Trivy: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Опирается на [базовую теорию](basics.ru.md).

> ⚠️ Проверить: Trivy в этой сессии не запускался. Команды и флаги сверены с официальной документацией (ветка main репозитория), вывод не приводится.

## Фильтрация

```bash
trivy image --severity HIGH,CRITICAL --ignore-unfixed IMAGE
```

`--ignore-unfixed` убирает уязвимости, для которых нет исправленной версии: действовать по ним нечем, но риск остаётся.

## Исключения

Файл `.trivyignore` — по идентификатору на строку; комментарий объясняет, почему риск принят:

```text
# not exploitable: the vulnerable function is not called
CVE-2022-0000
```

Расширенный вариант `.trivyignore.yaml` (экспериментальный) задаётся флагом `--ignorefile` и позволяет ограничить исключение путями и сроком действия. `--show-suppressed` показывает скрытые находки.

## Сборка в CI

Чтобы сборка падала при находках, задают код возврата:

```bash
trivy image --severity CRITICAL --ignore-unfixed --exit-code 1 IMAGE
```

По умолчанию находки не меняют код возврата.

## Сканирование кластера

```bash
trivy k8s --report summary
trivy k8s --report summary --skip-images
trivy k8s --kubeconfig ./learn.kubeconfig --report all
```

`--include-namespaces` и `--include-kinds` сужают область. Для проверки узлов Trivy запускает в кластере задание `node-collector`; `--disable-node-collector` отключает его.

## Проверка образа как конфигурации

`--scanners misconfig` ищет конфигурационные файлы внутри образа, а `--image-config-scanners misconfig,secret` проверяет конфигурацию самого образа (инструкции сборки, переменные окружения).

## Частые ошибки

- **Нет `--exit-code`:** конвейер зелёный при критических уязвимостях.
- **Игнорировать без объяснения и срока.**
- **Сканировать только при сборке:** новые уязвимости появляются и в старых образах.
- **Сканировать тег вместо digest:** тег мог переехать.
- **Полагаться на сканер как на единственную защиту.**

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [CI/CD: контроль качества](../../../cicd/modules/09-quality-gates/overview.ru.md)

## Источники

- [Trivy: Filtering](https://trivy.dev/docs/latest/guide/configuration/filtering/)
- [Trivy: Kubernetes](https://trivy.dev/docs/latest/guide/target/kubernetes/)
- [Trivy: Container image](https://trivy.dev/docs/latest/guide/target/container_image/)
