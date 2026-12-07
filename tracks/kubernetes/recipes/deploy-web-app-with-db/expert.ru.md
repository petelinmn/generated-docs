---
title: "Веб-приложение с БД: экспертная теория"
lang: ru
track: kubernetes
kind: recipe
doc: expert
slug: deploy-web-app-with-db
part: 2
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Веб-приложение с БД: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник решений

| Элемент | Назначение | Проверено |
|---|---|---|
| `Secret` + `envFrom` | параметры подключения | да |
| headless `Service` (`clusterIP: None`) | стабильное DNS-имя пода | да |
| `StatefulSet` + `volumeClaimTemplates` | том для каждой реплики | да |
| `readinessProbe` с `pg_isready` | готовность PostgreSQL | да |
| `readinessProbe` приложения на `/readyz` | не слать трафик без БД | да |
| `livenessProbe` на `/healthz` | перезапуск зависшего процесса | задана |
| `initContainers` для ожидания БД | порядок запуска | не использовались |
| миграции схемы отдельным `Job` | изменения схемы | не использовались |
| `PodDisruptionBudget` | защита при обслуживании узлов | не использовался |
| репликация PostgreSQL | высокая доступность | не настраивалась |

## Внутреннее устройство

StatefulSet создаёт поды с постоянными именами (`db-0`) и для каждого — PVC `data-db-0` из шаблона. Новый под с тем же именем получает тот же PVC, поэтому данные сохраняются. Headless Service не даёт виртуального IP: DNS-имя `db` разрешается сразу в адреса готовых подов. Service `web` балансирует только по подам, прошедшим readiness.

## Подвохи

- **Одна реплика PostgreSQL — это не высокая доступность:** при пересоздании пода будет простой.
- **`replicas: 3` у StatefulSet не создаёт репликацию:** получатся три независимые базы.
- **Переменные `POSTGRES_*` действуют только при первой инициализации** пустого тома: изменение пароля в Secret не меняет пароль в уже созданной базе.
- **Удаление StatefulSet оставляет PVC,** а удаление пространства имён удаляет и его.
- **Обновление Secret не перезапускает поды:** переменные окружения читаются при старте.

> ⚠️ Проверить: неизменность пароля после первой инициализации — по документации образа PostgreSQL; здесь не проверялась.

## Компромиссы и альтернативы

- **Управляемая база:** меньше эксплуатации, дороже, вне кластера.
- **Оператор (CloudNativePG, Zalando):** репликация и бэкапы, но сложнее.
- **Helm-чарт:** быстро, но нужно понимать, что внутри.

> ⚠️ Проверить: возможности операторов и чартов — по их документации; не запускались.

## Вопросы с собеседований

<details><summary>1. Почему базу запускают как StatefulSet, а не Deployment?</summary>

Нужны стабильное имя и свой постоянный том на каждую реплику.

→ [basics](basics.ru.md#манифесты)

</details>

<details><summary>2. Зачем headless Service?</summary>

Даёт DNS-имя, разрешающееся в сами поды, без виртуального IP.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>3. Почему liveness не должен проверять БД?</summary>

Сбой базы вызвал бы массовые перезапуски приложения.

→ [advanced](advanced.ru.md#что-происходит-без-базы)

</details>

<details><summary>4. Что будет с подами приложения при недоступной БД?</summary>

Они станут не готовы и уйдут из Service, но не перезапустятся.

→ [advanced](advanced.ru.md#что-происходит-без-базы)

</details>

<details><summary>5. Сохранятся ли данные после удаления пода базы?</summary>

Да: новый под получит тот же PVC.

→ [advanced](advanced.ru.md#данные-переживают-пересоздание-пода)

</details>

<details><summary>6. Secret — это шифрование?</summary>

Нет, base64-кодирование; защищают RBAC и шифрование etcd.

→ [advanced](advanced.ru.md#секреты)

</details>

<details><summary>7. Что даст `replicas: 3` для PostgreSQL без оператора?</summary>

Три независимые базы, а не репликацию.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>8. Поменяли пароль в Secret — изменился ли он в базе?</summary>

Нет: переменные `POSTGRES_*` действуют только при инициализации пустого тома.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>9. Гарантирует ли Kubernetes порядок запуска БД и приложения?</summary>

Нет; приложение должно переживать недоступность базы.

→ [advanced](advanced.ru.md#порядок-запуска)

</details>

<details><summary>10. Что произойдёт с PVC после удаления StatefulSet?</summary>

Останется (по умолчанию), его удаляют явно.

→ [advanced](advanced.ru.md#тома)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [12 · StatefulSet, Job и другие](../../modules/12-workloads/overview.ru.md)
- [19 · CRD и операторы](../../modules/19-crd-and-operators/overview.ru.md)

## Источники

- [Kubernetes: StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/)
- [Kubernetes: Headless Services](https://kubernetes.io/docs/concepts/services-networking/service/#headless-services)
- [PostgreSQL: образ Docker](https://hub.docker.com/_/postgres)
