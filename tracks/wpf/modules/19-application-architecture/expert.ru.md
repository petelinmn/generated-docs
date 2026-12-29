---
title: "Архитектура приложения: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 19-application-architecture
part: 3
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Архитектура приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Слои

```mermaid
flowchart TD
    V["Views (WPF project)"] --> VM["ViewModels"] --> S["Services, domain"]
    I["Infrastructure: DB, HTTP, dialogs"] --> S
    V -. composition root .-> I
```

Зависимости направлены внутрь: домен не знает о WPF. Корень композиции — `App`: единственное место, знающее все конкретные типы.

## Справочник Toolkit

| Тип или атрибут | Что даёт |
|---|---|
| `ObservableObject` | `SetProperty`, `OnPropertyChanged` |
| `ObservableValidator` | `INotifyDataErrorInfo` with data annotations |
| `ObservableRecipient` | messenger activation |
| `[ObservableProperty]` | generated property |
| `[NotifyPropertyChangedFor]` | notify a dependent property |
| `[NotifyCanExecuteChangedFor]` | re-query a command |
| `[RelayCommand]` | `RelayCommand` or `AsyncRelayCommand` |
| `WeakReferenceMessenger`, `StrongReferenceMessenger` | messaging |

`AsyncRelayCommand` по умолчанию не запускается повторно, пока идёт, даёт `IsRunning`, а с параметром `CancellationToken` в методе умеет отмену (`IncludeCancelCommand`).

> ⚠️ Проверить: это поведение `AsyncRelayCommand` взято из документации Toolkit и в примере не запускалось.

## Подвохи

1. `StartupUri` и создание окна из контейнера несовместимы.
2. Singleton view model копит состояние между открытиями.
3. Transient с `IDisposable` из корневого провайдера удерживается до конца приложения.
4. Без `IsActive = true` получатель не подписан.
5. Мессенджер не хранит сообщения для опоздавших.
6. Исключение в `async void OnStartup` роняет приложение без окна.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| view model first | testable navigation | implicit templates to maintain |
| view first | simple | views own the flow |
| messenger | loose coupling | hidden control flow |
| Generic Host | standard logging, config | startup cost, more packages |

## Чек-лист code review

- Нет ссылок на WPF во view model.
- Зависимости в конструкторах, без service locator.
- Время жизни выбрано осознанно.
- Ошибки запуска и фоновых задач записываются.
- Сообщения не заменяют прямые связи.
- Ресурсы освобождаются при выходе.

## Вопросы с собеседований

**1. Что такое корень композиции?**

<details><summary>Ответ</summary>

Единственное место сборки графа объектов.

</details>

**2. Почему service locator плох?**

<details><summary>Ответ</summary>

Зависимости скрыты, тесты сложнее.

</details>

**3. Как подключить DI в WPF?**

<details><summary>Ответ</summary>

Убрать `StartupUri`, построить хост в `Startup`, получить окно.

</details>

**4. Что генерирует `[ObservableProperty]`?**

<details><summary>Ответ</summary>

Свойство с уведомлениями.

</details>

**5. `RelayCommand` и `AsyncRelayCommand`?**

<details><summary>Ответ</summary>

Второй ожидает задачу и отслеживает выполнение.

</details>

**6. Зачем мессенджер?**

<details><summary>Ответ</summary>

Связь view model без ссылок.

</details>

**7. View first или view model first?**

<details><summary>Ответ</summary>

Что создаётся первым; второе удобнее тестировать.

</details>

**8. Какие глобальные обработчики ошибок есть?**

<details><summary>Ответ</summary>

Диспетчера, задач и домена приложения.

</details>

**9. Подвох: почему сервис не освободился?**

<details><summary>Ответ</summary>

Transient из корневого провайдера живёт до его `Dispose`.

</details>

**10. Подвох: сообщение отправлено, получатель молчит.**

<details><summary>Ответ</summary>

Не активирован, создан позже или уже собран сборщиком.

</details>

## Шпаргалка

```text
no StartupUri → Host → GetRequiredService<MainWindow>().Show()
[ObservableProperty] [RelayCommand] WeakReferenceMessenger
```

## Связанные материалы

- [18 · Тестирование](../18-testing/advanced.ru.md)

## Источники

- [AsyncRelayCommand](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/asyncrelaycommand)
- [ObservableProperty](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/observableproperty)
