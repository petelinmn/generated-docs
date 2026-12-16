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

## Scrape

<!-- match: scrape, сбор метрик -->

Один опрос цели: Prometheus запрашивает `/metrics` и сохраняет значения. [Подробнее](modules/02-prometheus/basics.ru.md)

## Экспортер

<!-- match: экспортер, экспортеры, exporter, exporters -->

Процесс, переводящий данные системы в формат метрик Prometheus (например, node_exporter). [Подробнее](modules/02-prometheus/basics.ru.md)

## Relabeling

<!-- match: relabeling, relabel_configs, metric_relabel_configs -->

Преобразование меток цели до сбора или метрик после сбора (выбор, переименование, удаление). [Подробнее](modules/02-prometheus/advanced.ru.md)

## Recording rule

<!-- match: recording rule, recording rules, записывающее правило, правила записи -->

Правило, которое заранее вычисляет запрос и сохраняет результат как новый ряд. [Подробнее](modules/02-prometheus/advanced.ru.md)

## Гистограмма

<!-- match: гистограмма, гистограммы, histogram, histograms -->

Тип метрики: накопленные счётчики по корзинам значений, сумма и количество; по ним считают квантили. [Подробнее](modules/02-prometheus/advanced.ru.md)

## Pushgateway

<!-- match: pushgateway -->

Промежуточный сервис для метрик коротких заданий: хранит последнее отправленное значение для Prometheus. [Подробнее](modules/02-prometheus/advanced.ru.md)

## TSDB

<!-- match: TSDB -->

База временных рядов Prometheus: свежие данные в памяти с WAL, затем блоки на диске. [Подробнее](modules/02-prometheus/expert.ru.md)

## PromQL

<!-- match: PromQL -->

Язык запросов Prometheus для временных рядов: селекторы, rate, агрегации. [Подробнее](modules/03-promql/basics.ru.md)

## Вектор (мгновенный и диапазонный)

<!-- match: instant vector, range vector, мгновенный вектор, диапазонный вектор -->

Мгновенный вектор — по одному значению на ряд; диапазонный — все значения за окно. [Подробнее](modules/03-promql/basics.ru.md)

## Квантиль и процентиль

<!-- match: квантиль, процентиль, percentile, quantile, histogram_quantile -->

Значение, ниже которого лежит заданная доля наблюдений (95-й процентиль — 95%). [Подробнее](modules/03-promql/advanced.ru.md)

## Staleness

<!-- match: staleness, устаревание -->

Пометка ряда как исчезнувшего: мгновенный запрос больше не возвращает его старое значение. [Подробнее](modules/03-promql/expert.ru.md)

## Источник данных

<!-- match: источник данных, источники данных, data source, datasource -->

Подключение Grafana к хранилищу (Prometheus, Loki, Tempo, база данных), из которого панели берут данные. [Подробнее](modules/04-grafana/basics.ru.md)

## Дашборд

<!-- match: дашборд, дашборды, дашборда, dashboard, dashboards -->

Страница из панелей с запросами и переменными, описанная JSON. [Подробнее](modules/04-grafana/basics.ru.md)

## Provisioning

<!-- match: provisioning -->

Описание источников данных и дашбордов файлами, которые Grafana читает сама (конфигурация как код). [Подробнее](modules/04-grafana/advanced.ru.md)

## Сервисный аккаунт

<!-- match: сервисный аккаунт, service account -->

Неинтерактивная учётная запись с ролью и токеном для автоматизации через API. [Подробнее](modules/04-grafana/advanced.ru.md)

## Loki

<!-- match: loki -->

Система хранения логов Grafana: индексирует только метки потоков, содержимое хранит сжатыми кусками. [Подробнее](modules/05-logging/basics.ru.md)

## LogQL

<!-- match: LogQL -->

Язык запросов Loki: селектор потока, конвейер фильтров и разборщиков, метрики из логов. [Подробнее](modules/05-logging/advanced.ru.md)

## Поток (stream)

<!-- match: поток логов, stream, streams -->

Последовательность записей с одинаковым набором меток. [Подробнее](modules/05-logging/basics.ru.md)

## Структурированный лог

<!-- match: структурированные логи, структурированный лог, structured logs -->

Запись лога с полями (обычно JSON), по которым можно фильтровать и агрегировать. [Подробнее](modules/05-logging/basics.ru.md)

## Alertmanager

<!-- match: Alertmanager -->

Служба, которая группирует, подавляет и рассылает алерты Prometheus. [Подробнее](modules/06-alerting/basics.ru.md)

## Span

<!-- match: span, spans -->

Одна операция в трассе: имя, начало, конец, атрибуты и родитель. [Подробнее](modules/07-distributed-tracing/basics.ru.md)

## Сэмплирование

<!-- match: сэмплирование, сэмплирования, сэмплированием, sampling -->

Решение, какие трассы сохранять, а какие отбросить. [Подробнее](modules/07-distributed-tracing/advanced.ru.md)

## OpenTelemetry

<!-- match: OpenTelemetry -->

Открытый стандарт и библиотеки для трасс, метрик и логов. [Подробнее](modules/08-opentelemetry/basics.ru.md)

## OTLP

<!-- match: =OTLP -->

Протокол передачи телеметрии OpenTelemetry поверх gRPC или HTTP. [Подробнее](modules/08-opentelemetry/expert.ru.md)

## SLI, SLO и SLA

<!-- match: =SLI, =SLO, =SLA -->

Измеряемый показатель, его цель и договор о нём. [Подробнее](modules/10-slo/basics.ru.md)

## Бюджет ошибок

<!-- match: бюджет ошибок, бюджета ошибок, бюджетом ошибок, error budget -->

Объём неудач, который допускает цель надёжности. [Подробнее](modules/10-slo/basics.ru.md)

## Collector

<!-- match: =Collector -->

Служба OpenTelemetry, которая принимает, обрабатывает и отправляет телеметрию. [Подробнее](modules/11-collector/basics.ru.md)

## Flame graph

<!-- match: flame graph, flame graphs -->

Диаграмма профиля: ширина блока показывает долю сэмплов с этой функцией в стеке. [Подробнее](modules/14-profiling/expert.ru.md)

## Постмортем

<!-- match: постмортем, постмортема, постмортемы, постмортеме, postmortem -->

Письменный разбор инцидента: влияние, хронология, причины и действия. [Подробнее](modules/15-incident-response/expert.ru.md)
