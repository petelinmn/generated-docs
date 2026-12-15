---
title: "Grafana: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Grafana: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Grafana — сервер на Go с собственной базой (по умолчанию SQLite) для пользователей, организаций, прав и (если не используется provisioning) дашбордов. Для запроса браузер отправляет серверу описание запроса, а сервер вызывает плагин источника данных: при `access: proxy` соединение с Prometheus устанавливает сервер. Результат приходит в виде «фреймов данных» (data frames), которые панель отображает. Поэтому `/api/ds/query` возвращает одинаковую структуру для любого источника.

Дашборды хранятся как JSON-модель с версией схемы (`schemaVersion`); старые версии Grafana обновляет при открытии. Provisioning читается при старте и по таймеру; такие дашборды помечены и защищены от удаления через API.

Конфигурация — файл `grafana.ini` и переменные окружения `GF_<РАЗДЕЛ>_<КЛЮЧ>` (например, `GF_SECURITY_ADMIN_PASSWORD`); переменные имеют приоритет.

## Справочник

### Сущности

| Сущность | Что это |
|---|---|
| Организация | изолированное пространство пользователей и данных |
| Папка | группировка дашбордов с общими правами |
| Источник данных | подключение к хранилищу (`uid`, `type`, `url`) |
| Дашборд | JSON с панелями, переменными, временем |
| Сервисный аккаунт | неинтерактивная учётка для API с токеном |

### HTTP API (основное)

| Метод и путь | Назначение |
|---|---|
| `GET /api/health` | состояние и версия (без аутентификации) |
| `GET /api/datasources` | список источников |
| `GET /api/datasources/uid/<uid>/health` | проверка соединения |
| `GET /api/search` | поиск дашбордов |
| `GET /api/dashboards/uid/<uid>` | дашборд и метаданные |
| `POST /api/ds/query` | запрос к источнику |
| `POST /api/serviceaccounts` | создать сервисный аккаунт |

### Роли

| Роль | Права |
|---|---|
| Viewer | просмотр |
| Editor | правка дашбордов |
| Admin | управление организацией, источниками, пользователями |

## Подвохи

### Provisioned — только для чтения

```console
$ curl -s -o /dev/null -w '%{http_code}\n' localhost:3000/api/dashboards/uid/app-red     # no credentials
401
$ curl -s -u admin:learnpass -X DELETE localhost:3000/api/dashboards/uid/app-red
{"message":"provisioned dashboard cannot be deleted"}
$ curl -s -u admin:learnpass -X POST localhost:3000/api/serviceaccounts -H 'Content-Type: application/json' -d '{"name":"ci","role":"Viewer"}' | jq -r '[.name,.role] | join(" ")'
ci Viewer
```

Удаление и правка provisioned-дашборда через API отклоняются; нужно менять файл.

### Ссылка на источник по имени

Дашборд, привязанный к имени источника, ломается при переименовании. `uid` из provisioning остаётся стабильным.

### Доступ без аутентификации

```console
$ curl -s -o /dev/null -w '%{http_code}\n' localhost:3000/api/dashboards/uid/app-red     # no credentials
401
$ curl -s -u admin:learnpass -X DELETE localhost:3000/api/dashboards/uid/app-red
{"message":"provisioned dashboard cannot be deleted"}
$ curl -s -u admin:learnpass -X POST localhost:3000/api/serviceaccounts -H 'Content-Type: application/json' -d '{"name":"ci","role":"Viewer"}' | jq -r '[.name,.role] | join(" ")'
ci Viewer
```

Без учётных данных API возвращает `401`. Анонимный доступ включается отдельно (`GF_AUTH_ANONYMOUS_ENABLED`) — без необходимости его не включайте.

### Пароль в переменной окружения

Учебный пароль в команде запуска виден в списке процессов и в `docker inspect`. В реальной системе используйте секреты (Docker secrets, переменные из хранилища).

### Тяжёлые запросы на каждый дашборд

Каждое обновление панели — запрос к Prometheus. Дашборд с 30 панелями и автообновлением в 5 секунд создаёт нагрузку, которую умножают на число зрителей. Используйте записывающие правила и разумный `refresh`.

## Компромиссы и альтернативы

| Решение | Плюс | Минус |
|---|---|---|
| Grafana + provisioning | дашборды как код | правка только через файлы |
| Дашборды в UI | быстро | теряются, нет ревью |
| Встроенный UI Prometheus | ничего не ставить | нет дашбордов, нет логов и трасс |
| Облачные SaaS (Grafana Cloud и др.) | не нужно эксплуатировать | цена, данные у поставщика |
| Kibana, Datadog | свои экосистемы | другая модель данных |

## Вопросы с собеседований

**1. Что хранит Grafana, а что нет?**

<details><summary>Ответ</summary>

Хранит пользователей, права, дашборды и настройки. Данные метрик, логов и трасс остаются в источниках.

</details>

**2. Зачем `uid` у источника данных?**

<details><summary>Ответ</summary>

Дашборды ссылаются на него, а не на имя: переименование не ломает панели, а provisioning даёт стабильный идентификатор.

</details>

**3. Что значит `access: proxy`?**

<details><summary>Ответ</summary>

Запросы к источнику выполняет сервер Grafana, браузеру прямой доступ не нужен.

</details>

**4. Что такое provisioning?**

<details><summary>Ответ</summary>

Описание источников и дашбордов файлами YAML/JSON, которые Grafana читает сама: «конфигурация как код».

</details>

**5. Как работают переменные дашборда?**

<details><summary>Ответ</summary>

Значения берутся запросом (или списком), подставляются в запросы панелей как `$name`.

</details>

**6. Как автоматизировать работу с Grafana безопасно?**

<details><summary>Ответ</summary>

Сервисный аккаунт с минимальной ролью и токеном, а не пароль администратора.

</details>

**7. Подвох: дашборд из provisioning не удаляется через API. Почему?**

<details><summary>Ответ</summary>

Он помечен `provisioned`: источник истины — файл. Нужно изменить или удалить файл.

</details>

**8. Чем `stat` отличается от `timeseries`?**

<details><summary>Ответ</summary>

`stat` показывает одно значение (например, текущую долю ошибок), `timeseries` — ход значения во времени.

</details>

**9. Как ограничить нагрузку дашборда на Prometheus?**

<details><summary>Ответ</summary>

Записывающие правила, меньше панелей, больший `refresh`, ограничение окон времени.

</details>

**10. Как проверить, что источник работает?**

<details><summary>Ответ</summary>

`GET /api/datasources/uid/<uid>/health` или кнопка Save & test в UI.

</details>

**11. Где хранится конфигурация Grafana?**

<details><summary>Ответ</summary>

В `grafana.ini` и переменных окружения `GF_*` (приоритетнее).

</details>

**12. Зачем нужна версия схемы дашборда?**

<details><summary>Ответ</summary>

Чтобы Grafana могла мигрировать JSON старых дашбордов при открытии в новой версии.

</details>

## Шпаргалка

```bash
curl localhost:3000/api/health
curl -u admin:PASS localhost:3000/api/datasources
curl -u admin:PASS 'localhost:3000/api/search?query=RED'
curl -u admin:PASS localhost:3000/api/dashboards/uid/UID
curl -u admin:PASS localhost:3000/api/datasources/uid/UID/health
# provisioning: /etc/grafana/provisioning/{datasources,dashboards}/*.yaml
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · PromQL](../03-promql/expert.ru.md)

## Источники

- [Grafana: Configuration](https://grafana.com/docs/grafana/latest/setup-grafana/configure-grafana/)
- [Grafana: Dashboard JSON model](https://grafana.com/docs/grafana/latest/dashboards/build-dashboards/view-dashboard-json-model/)
- [Grafana: Roles and permissions](https://grafana.com/docs/grafana/latest/administration/roles-and-permissions/)
- [Grafana: Data source HTTP API](https://grafana.com/docs/grafana/latest/developers/http_api/data_source/)
