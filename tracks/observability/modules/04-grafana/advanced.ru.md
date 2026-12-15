---
title: "Grafana: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Grafana: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Переменные

Переменная превращает дашборд в шаблон: один дашборд для всех сервисов.

```console
$ # what the variable "service" shows: label_values(http_requests_total, service)
$ curl -s -u admin:learnpass localhost:3000/api/datasources/proxy/uid/prom/api/v1/label/service/values
{"status":"success","data":["api","web"]}
```

В примере переменная `service` типа `query` берёт значения из `label_values(http_requests_total, service)`; в запросах панелей её подставляют как `$service`. Значения `api` и `web` пришли из Prometheus. Переменные бывают `query`, `custom` (фиксированный список), `interval`, `datasource` и другие; `includeAll` добавляет значение «All», `multi` разрешает выбор нескольких.

## Provisioning

```yaml
# prov/dashboards/db.yaml
apiVersion: 1
providers:
  - name: demo
    folder: Demo
    type: file
    options:
      path: /var/lib/grafana/dashboards     # JSON files are read from here
```

- Источники и дашборды описываются файлами, которые Grafana читает при старте; изменения в файлах подхватываются.
- Дашборд из provisioning помечен `provisioned: true`, и удалить его через API нельзя (см. ниже): правка идёт через файл.
- Папки в UI соответствуют `folder` в конфигурации.

## HTTP API и доступ

```console
$ curl -s -o /dev/null -w '%{http_code}\n' localhost:3000/api/dashboards/uid/app-red     # no credentials
401
$ curl -s -u admin:learnpass -X DELETE localhost:3000/api/dashboards/uid/app-red
{"message":"provisioned dashboard cannot be deleted"}
$ curl -s -u admin:learnpass -X POST localhost:3000/api/serviceaccounts -H 'Content-Type: application/json' -d '{"name":"ci","role":"Viewer"}' | jq -r '[.name,.role] | join(" ")'
ci Viewer
```

- Без учётных данных API отвечает `401`.
- Для автоматизации создают **сервисный аккаунт** с ролью (`Viewer`, `Editor`, `Admin`) и выпускают ему токен; пароль администратора не используют.
- Роли ограничивают действия: просмотр, правка, администрирование.

## Типы панелей

| Панель | Для чего |
|---|---|
| `timeseries` | значения во времени |
| `stat` | одно число (например, доля ошибок) |
| `gauge`, `bargauge` | значение относительно порога |
| `table` | список рядов |
| `heatmap` | распределение (гистограммы) |
| `logs` | записи логов (источник Loki) |

## Лучшие практики

- Дашборды и источники — код: JSON и YAML в Git, `uid` стабильные.
- Дашборд сервиса: сверху RED, ниже ресурсы (USE) и ссылки на логи и трассы.
- Ограничивайте переменные и окна времени, чтобы тяжёлые запросы не ложили Prometheus.
- Единицы измерения и пороги задавайте явно (`percentunit`, `s`, `bytes`).
- Не публикуйте Grafana без аутентификации.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · PromQL](../03-promql/advanced.ru.md)

## Источники

- [Grafana: Variables](https://grafana.com/docs/grafana/latest/dashboards/variables/)
- [Grafana: HTTP API](https://grafana.com/docs/grafana/latest/developers/http_api/)
- [Grafana: Service accounts](https://grafana.com/docs/grafana/latest/administration/service-accounts/)
- [Grafana: Panels and visualizations](https://grafana.com/docs/grafana/latest/panels-visualizations/)
