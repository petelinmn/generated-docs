---
title: "09 · Тестирование операторов: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование операторов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~30 мин

## Быстрый envtest

| Приём | Эффект |
|---|---|
| один сервер на пакет (`TestMain`) | старт оплачивается один раз |
| отдельное пространство имён на тест | тесты не мешают друг другу, можно `t.Parallel()` |
| менеджер с `DefaultNamespaces` теста | оператор не трогает объекты соседей |
| `SkipNameValidation` | разрешает несколько контроллеров с одним именем в процессе |

Имя контроллера уникально в пределах процесса: оно входит в метрики. Второй менеджер с контроллером `teashop` в том же тестовом пакете получит ошибку `controller with name teashop already exists`:

```go
ctrl.Options{Controller: config.Controller{SkipNameValidation: ptr.To(true)}}
```

Удалить пространство имён в envtest нельзя: контроллера, который его очищает, нет, и оно навсегда останется в `Terminating`. Вместо удаления создавайте новое с `GenerateName`.

## Права в envtest

По умолчанию клиент envtest — администратор, и нехватку прав тест не заметит. Проверьте её отдельно:

```go
user, err := env.AddUser(envtest.User{Name: "system:serviceaccount:teashop-system:teashop-controller-manager"}, nil)
// apply config/rbac/role.yaml and a binding with the admin client, then
mgr, err := ctrl.NewManager(user.Config(), options)
```

Теперь забытый маркер RBAC ломает тест, а не выпуск.

## Идемпотентность и сбои посередине

Два свойства оператора проверяются почти одинаково для любого типа:

- **повтор безвреден**: после второго `Reconcile` `resourceVersion` дочерних объектов не изменилась;
- **сбой на шаге N не ломает систему**: перехватчик возвращает ошибку на N-м запросе, затем проход без сбоев приводит к тому же состоянию, что и сразу успешный.

## Время

Логику с `RequeueAfter` и сроками проверяют подставными часами: поле `Clock clock.PassiveClock` в структуре (`k8s.io/utils/clock`), в тесте — `clocktesting.NewFakePassiveClock`. Тест сдвигает часы и смотрит на `Result`, не дожидаясь.

## Что запускать когда

| Событие | Набор |
|---|---|
| сохранение файла | функции и подставной клиент |
| pull request | ещё envtest на поддерживаемых версиях Kubernetes |
| выпуск | ещё kind: установка и обновление с прошлой версии |

## Связанные материалы

- [Статус и события](../07-status-and-events/overview.ru.md)
- [Права и безопасность](../08-rbac-and-security/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)

## Источники

- [envtest](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/envtest)
- [interceptor](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/client/interceptor)
- [clock/testing](https://pkg.go.dev/k8s.io/utils/clock/testing)
