---
title: "Операторы Kubernetes на Go"
lang: ru
track: kubernetes-operators
kind: track
doc: overview
slug: kubernetes-operators
tags: [golang, kubernetes, operator, controller-runtime, crd]
versions: "Go 1.27, controller-runtime 0.25, client-go 0.38, Kubebuilder 4.16"
default_level: 4
status: draft
updated: 2026-12-30
---

# Операторы Kubernetes на Go

🌐 **Русский** · [English](overview.en.md)

## Коротко

Оператор расширяет [Kubernetes](../kubernetes/overview.ru.md) своими типами ресурсов (CRD) и контроллером, который приводит кластер к описанному состоянию. Основной инструмент — [Go](../golang/overview.ru.md): библиотеки client-go и controller-runtime, генератор проектов Kubebuilder. Трек нужен тем, кто автоматизирует эксплуатацию приложений на кластере.

**Пререквизиты:** Go: модули 01–10; Kubernetes: объекты, Deployment, RBAC.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — оператор, который разворачивает интернет-магазин «Лавка чая».

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | Go 1.27 |
| Инструменты | Kubebuilder 4.16, controller-gen, kubectl |
| Кластер | kind |
| Тесты | `testing`, envtest |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · API и цикл согласования](modules/01-api-and-controllers/overview.ru.md) — объекты, `spec` и `status`, уровневая модель управления
- [02 · client-go](modules/02-client-go/overview.ru.md) — клиенты, watch, informer, очередь задач
- [03 · Свои ресурсы](modules/03-custom-resources/overview.ru.md) — CRD, схема, проверки, версии
- [04 · Первый оператор](modules/04-first-operator/overview.ru.md) — Kubebuilder, структура проекта, `Reconcile`

### Часть 2. Продвинутые темы

- [05 · Шаблоны согласования](modules/05-reconcile-patterns/overview.ru.md) — идемпотентность, повторы, server-side apply
- [06 · Владение и финализаторы](modules/06-ownership-and-finalizers/overview.ru.md) — owner references, удаление, внешние ресурсы
- [07 · Статус и события](modules/07-status-and-events/overview.ru.md) — conditions, события, понятные ошибки
- [08 · RBAC и безопасность](modules/08-rbac-and-security/overview.ru.md) — минимальные права, запуск без root
- [09 · Тестирование](modules/09-testing/overview.ru.md) — envtest, fake-клиент, проверки в kind

### Часть 3. Темы для опытных

- [10 · Webhooks](modules/10-webhooks/overview.ru.md) — проверка и изменение объектов, преобразование версий
- [11 · Производительность и отказоустойчивость](modules/11-performance-and-ha/overview.ru.md) — кэш и индексы, параллельность, выбор лидера
- [12 · Поставка и обновления](modules/12-delivery/overview.ru.md) — образ, манифесты, Helm, обновление CRD

## Связанные треки

- [Go](../golang/overview.ru.md)
- [Kubernetes](../kubernetes/overview.ru.md)
- [CI/CD](../cicd/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)

## Источники

- [Kubernetes: Operator pattern](https://kubernetes.io/docs/concepts/extend-kubernetes/operator/)
- [Kubebuilder book](https://book.kubebuilder.io/)
- [controller-runtime](https://pkg.go.dev/sigs.k8s.io/controller-runtime)
