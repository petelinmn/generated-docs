---
title: "Trivy: базовая теория"
lang: ru
track: kubernetes
kind: library
doc: basics
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Trivy: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Для первого знакомства.

> ⚠️ Проверить: Trivy в этой сессии не запускался. Команды и флаги сверены с официальной документацией (ветка main репозитория), вывод не приводится.

## Установка

Релизы на GitHub, `brew install trivy`, пакетные репозитории, образ `aquasec/trivy`.

## Сканирование образа

```bash
trivy image python:3.12-alpine
trivy image --scanners vuln python:3.12-alpine     # vulnerabilities only
```

По умолчанию включены сканеры уязвимостей и секретов. Отчёт содержит библиотеку, идентификатор уязвимости, серьёзность, установленную и исправленную версии.

## Сканирование каталога проекта

```bash
trivy fs .                                          # lock files and secrets
trivy fs --scanners vuln,misconfig,secret .
```

`fs` читает файлы блокировок зависимостей (например `requirements.txt`, `package-lock.json`).

## Ошибки конфигурации

```bash
trivy config ./k8s
```

Проверяются Dockerfile, манифесты Kubernetes, Helm-чарты, Terraform. Пример типичных находок для Deployment: контейнер от root, нет ограничений ресурсов, разрешено повышение привилегий.

## Уровни серьёзности

`UNKNOWN`, `LOW`, `MEDIUM`, `HIGH`, `CRITICAL`:

```bash
trivy image --severity HIGH,CRITICAL nginx:1.29
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [17 · Безопасность](../../modules/17-security/overview.ru.md)

## Источники

- [Trivy: Container image](https://trivy.dev/docs/latest/guide/target/container_image/)
- [Trivy: Filesystem](https://trivy.dev/docs/latest/guide/target/filesystem/)
- [Trivy: Misconfiguration scanning](https://trivy.dev/docs/latest/guide/scanner/misconfiguration/)
