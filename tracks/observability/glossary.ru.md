---
title: "Словарь терминов: Observability"
lang: ru
track: observability
kind: track
doc: glossary
slug: observability
tags: [observability, glossary]
versions: "Prometheus 3.17, Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Словарь терминов: Observability

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Метрика

<!-- match: метрика, метрики, метрик, метрике -->

Число с метками, меняющееся во времени (например, запросов в секунду). [Подробнее](modules/01-fundamentals/basics.ru.md)

## Трассировка

<!-- match: трассировка, трассировки, трасса, трассы, trace, traces -->

Путь одного запроса через сервисы в виде дерева операций (span). [Подробнее](modules/01-fundamentals/basics.ru.md)

## Кардинальность

<!-- match: кардинальность, кардинальности, cardinality -->

Число уникальных комбинаций меток; каждая создаёт отдельный временной ряд. [Подробнее](modules/01-fundamentals/advanced.ru.md)

## Pull и push

<!-- match: pull, push -->

Pull — сервер сам опрашивает цель; push — приложение отправляет данные. [Подробнее](modules/01-fundamentals/advanced.ru.md)

## RED и USE

<!-- match: RED, USE -->

RED (Rate, Errors, Duration) — метрики сервиса; USE (Utilization, Saturation, Errors) — метрики ресурса. [Подробнее](modules/01-fundamentals/advanced.ru.md)
