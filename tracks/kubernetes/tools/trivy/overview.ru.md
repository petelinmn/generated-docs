---
title: "Trivy: сканер уязвимостей"
lang: ru
track: kubernetes
kind: library
doc: overview
slug: trivy
part: 2
levels: [1, 2, 3, 4]
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-19
---

# Trivy: сканер уязвимостей

🌐 **Русский** · [English](overview.en.md)

> Инструмент: `Trivy` — сканер уязвимостей, секретов и ошибок конфигурации в образах, файлах, репозиториях и кластерах Kubernetes.

> ⚠️ Проверить: Trivy в этой сессии не запускался. Команды и флаги сверены с официальной документацией (ветка main репозитория), вывод не приводится.

## Коротко

Trivy — один бинарный файл от Aqua Security. Он принимает цель (образ, каталог, репозиторий, конфигурацию, кластер) и проверяет её **сканерами**: `vuln` (известные уязвимости пакетов), `misconfig` (ошибки в Dockerfile, манифестах, Terraform), `secret` (секреты в файлах), `license`. Для образов по умолчанию включены `vuln` и `secret`. Его ставят в CI, чтобы не пропускать в продакшен образы с критическими уязвимостями.

## Ключевые идеи

- Цель задаёт подкоманда: `image`, `fs`, `config`, `repo`, `k8s`.
- Набор проверок — флаг `--scanners`.
- `--severity HIGH,CRITICAL` отсекает шум, `--ignore-unfixed` — уязвимости без исправления.
- Исключения записываются в `.trivyignore` с обоснованием.
- Базы уязвимостей скачиваются и обновляются; в CI их кэшируют.
- Сканер находит известное: отсутствие находок не означает безопасность.

## Минимальный пример

```bash
trivy image --severity HIGH,CRITICAL nginx:1.29
trivy config ./k8s
```

## Когда применять и когда нет

| Ситуация | Инструмент |
|---|---|
| Уязвимости образа и зависимостей | `trivy image`, `trivy fs` |
| Ошибки в манифестах | `trivy config` (и [kubeconform](../kubeconform/overview.ru.md) для схемы) |
| Политики в самом кластере | admission-контроллеры (Kyverno, Gatekeeper) |
| Поведение во время выполнения | runtime-защита (Falco), не сканер |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | сканирование образов, каталогов и манифестов, уровни серьёзности |
| [2. Продвинутая теория](advanced.ru.md) | фильтрация, игнорирование, CI, сканирование кластера |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes tools/trivy level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes tools/trivy level 6` |

## Связанные материалы

- [17 · Безопасность](../../modules/17-security/overview.ru.md)
- [kubeconform](../kubeconform/overview.ru.md)
- [Docker: минимальный образ](../../../docker/recipes/minimal-image/overview.ru.md)
- [CI/CD: контроль качества](../../../cicd/modules/09-quality-gates/overview.ru.md)
- Безопасность приложений: [Зависимости и цепочка поставок](../../../application-security/modules/10-supply-chain/overview.ru.md)
