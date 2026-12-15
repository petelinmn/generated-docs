---
title: "Grafana: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Grafana: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Grafana 13.4.0 (официальный образ) и Prometheus 3.17.0 в Docker-сети. Пароль администратора в примерах учебный; в реальной системе его задают секретом.

## Запуск

```console
$ docker run -d --name learn-gf --network learn-obs -p 3000:3000 \
    -e GF_SECURITY_ADMIN_PASSWORD=learnpass -e GF_USERS_ALLOW_SIGN_UP=false \
    -v ./prov:/etc/grafana/provisioning:ro -v ./dash:/var/lib/grafana/dashboards:ro \
    grafana/grafana:latest
$ curl -s localhost:3000/api/health
{
  "database": "ok",
  "version": "13.4.0",
  "commit": "e360c799eda31299e1a21c9c4054af28750ded35"
}
```

- `GF_SECURITY_ADMIN_PASSWORD` задаёт пароль администратора (логин `admin`).
- Каталог provisioning содержит YAML-файлы источников и дашбордов, каталог `dash` — JSON дашбордов.
- `/api/health` возвращает состояние и версию.

## Источник данных

```yaml
# prov/datasources/ds.yaml
apiVersion: 1
datasources:
  - name: Prometheus
    uid: prom                      # a stable id that dashboards refer to
    type: prometheus
    access: proxy                  # Grafana's server queries the data source, not the browser
    url: http://learn-prom:9090
    isDefault: true
```

- `type: prometheus` — тип источника; `url` — адрес Prometheus внутри сети контейнеров.
- `access: proxy` — запросы к Prometheus делает сервер Grafana, а не браузер; браузеру не нужен доступ к Prometheus.
- `uid` — стабильный идентификатор: дашборды ссылаются именно на него, а не на имя.

Состояние источника:

```console
$ curl -s -u admin:learnpass localhost:3000/api/datasources | jq -c '.[] | {name,type,uid,url,isDefault,access}'
{"name":"Prometheus","type":"prometheus","uid":"prom","url":"http://learn-prom:9090","isDefault":true,"access":"proxy"}
$ curl -s -u admin:learnpass 'localhost:3000/api/search?query=RED' | jq -c '.[] | {uid,title,type,folderTitle}'
{"uid":"app-red","title":"App RED","type":"dash-db","folderTitle":"Demo"}
$ curl -s -u admin:learnpass localhost:3000/api/dashboards/uid/app-red | jq -c '[.meta.provisioned, [.dashboard.panels[].title], .dashboard.templating.list[0].name]'
[true,["Request rate","Error share"],"service"]
$ curl -s -u admin:learnpass localhost:3000/api/datasources/uid/prom/health
{"details":{"application":"Prometheus","features":{"rulerApiEnabled":false}},"message":"Successfully queried the Prometheus API.","status":"OK"}
```

## Дашборд и панели

```json
{
  "uid": "app-red",
  "title": "App RED",
  "schemaVersion": 39,
  "version": 1,
  "refresh": "5s",
  "time": {"from": "now-5m", "to": "now"},
  "templating": {"list": [
    {"name": "service", "type": "query", "datasource": {"type": "prometheus", "uid": "prom"},
     "query": "label_values(http_requests_total, service)", "refresh": 1, "includeAll": false}
  ]},
  "panels": [
    {"id": 1, "type": "timeseries", "title": "Request rate", "gridPos": {"h": 8, "w": 12, "x": 0, "y": 0},
     "datasource": {"type": "prometheus", "uid": "prom"},
     "targets": [{"refId": "A", "expr": "sum(rate(http_requests_total{service=\"$service\"}[10s]))", "legendFormat": "req/s"}]},
    {"id": 2, "type": "stat", "title": "Error share", "gridPos": {"h": 8, "w": 6, "x": 12, "y": 0},
     "datasource": {"type": "prometheus", "uid": "prom"},
     "fieldConfig": {"defaults": {"unit": "percentunit"}},
     "targets": [{"refId": "A", "expr": "sum(rate(http_requests_total{service=\"$service\",code=\"500\"}[10s])) / sum(rate(http_requests_total{service=\"$service\"}[10s]))"}]}
  ]
}
```

- `panels` — список панелей; у каждой `type` (`timeseries` — график, `stat` — одно число), `gridPos` (положение) и `targets` (запросы).
- `targets[].expr` — выражение PromQL; `legendFormat` задаёт подпись ряда.
- `fieldConfig.defaults.unit: percentunit` отображает 0,1 как 10%.
- `refresh` — автообновление, `time` — окно по умолчанию.

Что запрос панели возвращает для сервиса `api`:

```console
$ # a panel's query goes through Grafana to the data source; here with $service = api
$ curl -s -u admin:learnpass -X POST localhost:3000/api/ds/query -H 'Content-Type: application/json' \
    -d '{"queries":[{"refId":"A","datasource":{"type":"prometheus","uid":"prom"},"expr":"sum(rate(http_requests_total{service=\"api\"}[10s]))","instant":true}],"from":"now-5m","to":"now"}' \
  | jq -c '.results.A.frames[0].data.values[1]'
[50]
$ # the same with the error share
... "expr":"sum(rate(http_requests_total{service=\"api\",code=\"500\"}[10s])) / sum(rate(http_requests_total{service=\"api\"}[10s]))" ...
[0.1]
```

50 запросов в секунду и доля ошибок 0,1 (10%) — то же, что мы считали в [03 · PromQL](../03-promql/basics.ru.md).

## Ошибки новичка

- ❌ Привязывать дашборд к имени источника → ✅ ссылайтесь на `uid`.
- ❌ Создавать дашборды вручную в UI и терять их → ✅ храните JSON в Git и подключайте через provisioning.
- ❌ Выносить на дашборд десятки панелей без системы → ✅ начните с RED, остальное — по ссылкам на детали.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · PromQL](../03-promql/basics.ru.md)

## Источники

- [Grafana: Data sources](https://grafana.com/docs/grafana/latest/datasources/)
- [Grafana: Dashboards](https://grafana.com/docs/grafana/latest/dashboards/)
- [Grafana: Provision Grafana](https://grafana.com/docs/grafana/latest/administration/provisioning/)
- [Grafana: Run with Docker](https://grafana.com/docs/grafana/latest/setup-grafana/installation/docker/)
