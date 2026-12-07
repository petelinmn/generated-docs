---
title: "OpenSearch Dashboards"
lang: ru
track: opensearch
kind: library
doc: overview
slug: opensearch-dashboards
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# OpenSearch Dashboards

🌐 **Русский** · [English](overview.en.md)

> Веб-интерфейс OpenSearch: консоль запросов, просмотр документов, визуализации и дашборды.

## Коротко

Dashboards — отдельный сервер на Node.js (порт 5601), который ходит в OpenSearch и хранит свои настройки в индексе `.kibana`. В нём пишут запросы (Dev Tools), смотрят документы (Discover) и строят визуализации. HTTP API и перенос объектов проверены на версии 3.10.0; **действия в интерфейсе здесь не выполнялись** и описаны по документации.

## Ключевые идеи

- Версии Dashboards и OpenSearch держите согласованными.
- Index pattern связывает интерфейс с индексами.
- Дашборды — это сохранённые объекты, их можно хранить в git.
- Запросы на изменение требуют заголовок `osd-xsrf`.
- Интерфейс не должен быть открыт без аутентификации.

## Минимальный пример

```bash
docker network create learn-os-net
docker run -d --name learn-os --network learn-os-net -p 127.0.0.1:9200:9200 -e discovery.type=single-node -e DISABLE_SECURITY_PLUGIN=true opensearchproject/opensearch:3.10.1
docker run -d --name learn-os-dash --network learn-os-net -p 127.0.0.1:5601:5601 -e 'OPENSEARCH_HOSTS=["http://learn-os:9200"]' -e DISABLE_SECURITY_DASHBOARDS_PLUGIN=true opensearchproject/opensearch-dashboards:3.10.0
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Исследовать данные, отлаживать запросы | Dashboards |
| Метрики и алерты инфраструктуры из многих источников | часто Grafana |
| Интерфейс поиска для пользователей продукта | своё приложение, не Dashboards |
| Автоматизация и CI | REST API OpenSearch напрямую |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск, Dev Tools, index pattern и Discover |
| [2. Продвинутая теория](advanced.ru.md) | сохранённые объекты и их перенос, API, настройки и доступ |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn opensearch opensearch-dashboards level 5` |
| 6. Тесты | пока не создан — `/learn opensearch opensearch-dashboards level 6` |

## Связанные материалы

- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [04 · Агрегации](../../modules/04-aggregations/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [Аналитика логов](../../recipes/log-analytics/overview.ru.md)
