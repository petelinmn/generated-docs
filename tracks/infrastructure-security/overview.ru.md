---
title: "Безопасность инфраструктуры"
lang: ru
track: infrastructure-security
kind: track
doc: overview
slug: infrastructure-security
tags: [infrastructure-security, hardening, secrets, container-security, kubernetes-security]
versions: ""
default_level: 4
status: draft
updated: 2026-12-15
---

# Безопасность инфраструктуры

🌐 **Русский** · [English](overview.en.md)

## Коротко

Безопасность инфраструктуры защищает среду, в которой работают приложения: серверы, сети, контейнеры, кластеры, облачные аккаунты и конвейеры поставки. Трек собирает общие принципы (защита в глубину, минимальные привилегии) и применяет их к хостам, контейнерам, Kubernetes и облаку, а затем переходит к обнаружению атак и реагированию на инциденты.

**Пререквизиты:** [Linux](../linux/overview.ru.md), [Docker](../docker/overview.ru.md), [Сети](../networks/overview.ru.md); для модулей 06–07 — [Kubernetes](../kubernetes/overview.ru.md) и [Облака](../cloud/overview.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Где практиковаться | одноразовые контейнеры, виртуальные машины, кластер kind |
| Инструменты | Trivy, Falco, Vault, cert-manager, kube-bench |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы безопасности инфраструктуры](modules/01-fundamentals/overview.ru.md) — поверхность атаки, защита в глубину, минимальные привилегии, общая ответственность
- [02 · Укрепление хостов Linux](modules/02-host-hardening/overview.ru.md) — обновления, SSH, пользователи, `auditd`, бенчмарки CIS
- [03 · Сетевая безопасность](modules/03-network-security/overview.ru.md) — сегментация, брандмауэры, VPN и WireGuard, сети с нулевым доверием
- [04 · Управление секретами](modules/04-secrets-management/overview.ru.md) — Vault, облачные хранилища, ротация, динамические секреты
- [05 · Безопасность контейнеров](modules/05-container-security/overview.ru.md) — образы, привилегии, seccomp, capabilities, rootless, сканирование

### Часть 2. Продвинутые темы

- [06 · Безопасность Kubernetes](modules/06-kubernetes-security/overview.ru.md) — RBAC, Pod Security, NetworkPolicy, admission-контроль, секреты
- [07 · Безопасность облака](modules/07-cloud-security/overview.ru.md) — IAM, сети, шифрование, CSPM, журналы
- [08 · Безопасность IaC и конфигураций](modules/08-iac-security/overview.ru.md) — сканеры, policy as code, дрейф конфигурации
- [09 · Цепочка поставок и артефакты](modules/09-supply-chain-and-artifacts/overview.ru.md) — SBOM, подписи (cosign), SLSA, реестры образов
- [10 · Управление уязвимостями](modules/10-vulnerability-management/overview.ru.md) — сканирование, приоритизация, патчи, CVE, CVSS, EPSS

### Часть 3. Темы для опытных

- [11 · Обнаружение и мониторинг](modules/11-detection-and-monitoring/overview.ru.md) — журналы безопасности, SIEM, Falco, EDR
- [12 · Реагирование на инциденты](modules/12-incident-response/overview.ru.md) — подготовка, сдерживание, форензика, постмортем
- [13 · PKI и сертификаты в эксплуатации](modules/13-pki-operations/overview.ru.md) — внутренний CA, cert-manager, mTLS, ротация
- [14 · Соответствие требованиям](modules/14-compliance/overview.ru.md) — SOC 2, ISO 27001, CIS, аудит и доказательства

## Связанные треки

- [Linux](../linux/overview.ru.md) — права, `auditd`, SSH
- [Docker](../docker/overview.ru.md) — образы и изоляция контейнеров
- [Kubernetes](../kubernetes/overview.ru.md) — RBAC, политики, секреты
- [Облака](../cloud/overview.ru.md) — IAM и сети Azure
- [CI/CD](../cicd/overview.ru.md) — безопасность конвейеров
- [Криптография](../cryptography/overview.ru.md) — TLS, PKI, управление ключами
- [Идентичность](../identity/overview.ru.md) — доступ людей и сервисов
- [Observability](../observability/overview.ru.md) — журналы и метрики для обнаружения
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)

## Источники

- [NIST SP 800-190: Application Container Security Guide](https://csrc.nist.gov/pubs/sp/800/190/final)
- [Kubernetes: Security](https://kubernetes.io/docs/concepts/security/)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
