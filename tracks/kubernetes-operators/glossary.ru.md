---
title: "Словарь терминов: Операторы Kubernetes"
lang: ru
track: kubernetes-operators
kind: track
doc: glossary
slug: kubernetes-operators
tags: [kubernetes-operators, glossary]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Словарь терминов: Операторы Kubernetes

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Оператор

<!-- match: оператор, оператора, операторы, оператором -->

Контроллер со своими типами ресурсов, автоматизирующий эксплуатацию приложения. [Подробнее](modules/01-api-and-controllers/basics.ru.md)

## Согласование

<!-- match: согласование, согласования, согласованием -->

Приведение действительного состояния к желаемому. [Подробнее](modules/01-api-and-controllers/basics.ru.md)

## Финализатор

<!-- match: финализатор, финализатора, финализаторы -->

Метка, откладывающая удаление объекта до выполнения уборки. [Подробнее](modules/01-api-and-controllers/advanced.ru.md)

## envtest

<!-- match: envtest -->

Локальные API-сервер и etcd для тестов без кластера. [Подробнее](modules/01-api-and-controllers/basics.ru.md)

## client-go

<!-- match: client-go -->

Официальная библиотека Go для работы с API Kubernetes. [Подробнее](modules/02-client-go/basics.ru.md)

## Informer

<!-- match: informer -->

Локальный кэш объектов API с подпиской на изменения. [Подробнее](modules/02-client-go/basics.ru.md)

## Очередь задач

<!-- match: очередь задач, очереди задач, `workqueue` -->

Очередь ключей с объединением повторов и задержками. [Подробнее](modules/02-client-go/basics.ru.md)

## CRD

<!-- match: CRD, `CustomResourceDefinition` -->

Объект, добавляющий в API Kubernetes новый тип ресурса. [Подробнее](modules/03-custom-resources/basics.ru.md)

## CEL

<!-- match: CEL -->

Язык выражений, которым задают проверки объектов на API-сервере. [Подробнее](modules/03-custom-resources/advanced.ru.md)

## Маркер

<!-- match: ~маркер, ~маркеры, ~маркеров, ~маркера, ~маркерами, ~маркерам -->

Комментарий `+kubebuilder:...`, по которому генератор строит CRD и права. [Подробнее](modules/04-first-operator/basics.ru.md)

## Менеджер контроллеров

<!-- match: менеджер, менеджера, менеджером -->

Объект controller-runtime с общими кэшем, клиентом и контроллерами. [Подробнее](modules/04-first-operator/advanced.ru.md)

## Kubebuilder

<!-- match: Kubebuilder -->

Инструмент, создающий заготовку проекта оператора на Go. [Подробнее](modules/04-first-operator/basics.ru.md)

## Идемпотентность

<!-- match: идемпотентность, идемпотентности, идемпотентным, идемпотентный -->

Свойство: повторное выполнение даёт тот же результат. [Подробнее](modules/05-reconcile-patterns/basics.ru.md)

## Оптимистичная блокировка

<!-- match: оптимистичная блокировка, оптимистичной блокировки -->

Запись принимается, только если объект не изменился с момента чтения. [Подробнее](modules/05-reconcile-patterns/basics.ru.md)

## Server-side apply

<!-- match: server-side apply, SSA -->

Способ записи, при котором сервер хранит владельцев полей. [Подробнее](modules/05-reconcile-patterns/advanced.ru.md)

## Предикат

<!-- match: предикат, предикаты, предикатов -->

Фильтр событий перед постановкой в очередь. [Подробнее](modules/05-reconcile-patterns/advanced.ru.md)

## Ссылка на владельца

<!-- match: ссылка на владельца, ссылки на владельца, ссылку на владельца, ссылкой на владельца, `ownerReferences` -->

Запись в метаданных объекта о том, кому он принадлежит. [Подробнее](modules/06-ownership-and-finalizers/basics.ru.md)

## Сборщик мусора кластера

<!-- match: сборщик мусора, сборщика мусора, сборщиком мусора -->

Контроллер Kubernetes, удаляющий объекты без владельца. [Подробнее](modules/06-ownership-and-finalizers/basics.ru.md)

## Условие

<!-- match: условие `Ready`, условия (conditions), `Conditions` -->

Запись в статусе объекта: тип, статус, причина и сообщение. [Подробнее](modules/07-status-and-events/basics.ru.md)

## Событие Kubernetes

<!-- match: события Kubernetes, событие Kubernetes, `Eventf` -->

Кратко хранимый объект с записью о происшествии. [Подробнее](modules/07-status-and-events/basics.ru.md)

## Наблюдаемое поколение

<!-- match: `observedGeneration` -->

Версия `spec`, к которой относится статус. [Подробнее](modules/07-status-and-events/basics.ru.md)

## Служебная учётная запись

<!-- match: `ServiceAccount`, `serviceAccountName` -->

Учётная запись, от имени которой Pod обращается к API. [Подробнее](modules/08-rbac-and-security/basics.ru.md)

## RBAC

<!-- match: RBAC -->

Выдача прав через роли и их привязки к учётным записям. [Подробнее](modules/08-rbac-and-security/basics.ru.md)

## Имперсонация

<!-- match: `Impersonate`, `--as` -->

Запрос к API от имени другой учётной записи для проверки прав. [Подробнее](modules/08-rbac-and-security/basics.ru.md)

## Подставной клиент

<!-- match: подставной клиент, подставного клиента, подставным клиентом, подставному клиенту -->

Клиент Kubernetes для тестов, который хранит объекты в памяти. [Подробнее](modules/09-testing/basics.ru.md)

## Перехватчик клиента

<!-- match: `interceptor.Funcs`, перехватчик клиента -->

Обёртка подставного клиента, подменяющая ответы на запросы. [Подробнее](modules/09-testing/basics.ru.md)

## Вебхук допуска

<!-- match: вебхук, вебхука, вебхуки, вебхуков, вебхуку, вебхуком -->

Адрес, который API-сервер спрашивает перед сохранением объекта. [Подробнее](modules/10-webhooks/basics.ru.md)

## Политика допуска

<!-- match: `ValidatingAdmissionPolicy` -->

Правило на CEL, которое API-сервер выполняет сам. [Подробнее](modules/10-webhooks/basics.ru.md)

## Вебхук преобразования

<!-- match: вебхук преобразования, вебхука преобразования -->

Переводит объект между версиями API. [Подробнее](modules/10-webhooks/basics.ru.md)

## Хранимая версия

<!-- match: хранимая версия, хранимой версии, хранимую версию, `storedVersions` -->

Версия API, в которой объект лежит в etcd. [Подробнее](modules/10-webhooks/basics.ru.md)

## Кэш менеджера

<!-- match: кэш менеджера, кэша менеджера -->

Копия объектов кластера в памяти оператора, обновляемая наблюдением. [Подробнее](modules/11-performance-and-ha/basics.ru.md)

## Индекс кэша

<!-- match: `MatchingFields`, `IndexField` -->

Таблица «значение поля → объекты» в кэше. [Подробнее](modules/11-performance-and-ha/basics.ru.md)

## Выбор лидера

<!-- match: выбор лидера, выбора лидера, `Lease` -->

Способ оставить активным один экземпляр из нескольких. [Подробнее](modules/11-performance-and-ha/basics.ru.md)

## Kustomize

<!-- match: Kustomize, `kustomize` -->

Собирает манифесты из частей и накладывает изменения без шаблонов. [Подробнее](modules/12-delivery/basics.ru.md)

## Чарт Helm

<!-- match: чарт Helm, чарт, чарта, чарте, чартом -->

Пакет шаблонов манифестов с настройками. [Подробнее](modules/12-delivery/basics.ru.md)
