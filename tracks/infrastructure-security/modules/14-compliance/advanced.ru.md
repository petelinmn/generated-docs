---
title: "Соответствие требованиям: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 14-compliance
part: 3
tags: [compliance, soc2, iso-27001, cis-benchmark, audit-evidence, controls, continuous-compliance, risk-register, policy]
versions: "SOC 2, ISO/IEC 27001:2022, CIS Benchmarks (общее описание / general description), Python 3.14"
status: draft
updated: 2026-12-15
---

# Соответствие требованиям: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Непрерывное соответствие

Вместо сбора доказательств перед аудитом — постоянные автоматические проверки: конфигурации облака и кластера ([облако](../07-cloud-security/overview.ru.md), [Kubernetes](../06-kubernetes-security/overview.ru.md)), политики как код в CI ([IaC](../08-iac-security/overview.ru.md)), отчёты сканеров ([уязвимости](../10-vulnerability-management/overview.ru.md)), журналы доступа ([обнаружение](../11-detection-and-monitoring/overview.ru.md)). Результаты и снимки сохраняются с датой — это доказательства.

## Реестр рисков

Для каждого риска: описание, вероятность, ущерб, владелец, меры, остаточный риск и решение (снизить, принять, передать, избежать). Меры контролей ссылаются на риски; необоснованные меры убирают.

## Политики и процедуры

Политика говорит, что должно быть (кратко, утверждена руководством); процедура — как это делается; контроль и доказательство — что делается на самом деле. Расхождение между документом и практикой — главная находка аудита.

## Аудит

Аудитор выбирает выборку: просит доказательства работы контролей за период. Готовьте: список систем в области, владельцев, свежие доказательства, отчёты об инцидентах и разборы ([реагирование](../12-incident-response/overview.ru.md)). Не скрывайте проблемы: задокументированное исправление лучше обнаруженного нарушения.

## Данные и приватность

Регуляторные требования (персональные данные, платёжные данные) добавляют обязанности: классификация данных, сроки хранения, уведомление об утечках. Юристы определяют применимые требования.

## Подводные камни

- «Бумажная безопасность»: документы есть, практики нет.
- Слишком широкая область аудита — тонете; слишком узкая — клиенты не доверяют.
- Доказательства без даты и владельца.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [AICPA: SOC 2 (Trust Services Criteria)](https://www.aicpa-cima.com/topic/audit-assurance/audit-and-assurance-greater-than-soc-2)
- [ISO/IEC 27001:2022](https://www.iso.org/standard/27001)
- [CIS Controls](https://www.cisecurity.org/controls)
- [NIST Cybersecurity Framework](https://www.nist.gov/cyberframework)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
