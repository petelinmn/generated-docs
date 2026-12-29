---
title: "Архитектура приложения: продвинутая теория"
lang: ru
track: wpf
kind: module
doc: advanced
slug: 19-application-architecture
part: 3
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Архитектура приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сообщения

`WeakReferenceMessenger` хранит подписчиков слабыми ссылками, поэтому забытая отписка не даёт утечки. `ObservableRecipient` подписывает реализованные `IRecipient<T>` при `IsActive = true`. Сообщения бывают и с ответом (`RequestMessage<T>`). Отправка синхронна: получатели выполняются в потоке отправителя.

## Навигация

Оболочка держит «текущую view model», вид выбирает неявный [`DataTemplate`](../10-templates/basics.ru.md), а переходы делает сервис.

```csharp
public partial class ShellViewModel(IServiceProvider services) : ObservableObject
{
    [ObservableProperty]
    public partial ObservableObject? Current { get; set; }

    public void Open<T>() where T : ObservableObject => Current = services.GetRequiredService<T>();
}
```

Здесь провайдер служит фабрикой в одном инфраструктурном классе — это не service locator по всему коду.

## Время жизни

Окна и view model диалогов — `Transient` (закрытое окно нельзя показать снова), главное окно и сервисы — `Singleton`. Областей (scope), как у веб-запроса, само собой нет: для «сеанса редактирования» с `DbContext` область создают явно или берут фабрику.

## Ошибки и логи

Глобальные обработчики: `DispatcherUnhandledException`, `TaskScheduler.UnobservedTaskException`, `AppDomain.CurrentDomain.UnhandledException`. Они нужны, чтобы записать ошибку, а не чтобы молча продолжать. Команды Toolkit ожидают задачу, и исключение из них попадает в обработчик диспетчера.

## Лучшие практики

- View model и сервисы — в отдельном проекте без ссылок на WPF.
- Конфигурацию читать через `IOptions`.
- Показывать окно сразу, данные грузить после.

## Частые ошибки

- ❌ `async void OnStartup` без `try/catch`: сбой запуска останется без сообщения.
- ❌ Один `DbContext` на всё приложение.
- ❌ View model со ссылкой на окно.

## Сравнение с другими треками

Контейнер тот же, что в [ASP.NET Core](../../../aspnet-core/overview.ru.md), но там область создаётся на запрос; мессенджер играет роль шины событий из [микросервисов](../../../microservices/overview.ru.md) в пределах процесса.

## Связанные материалы

- [14 · Диалоги и MVVM](../14-windows-navigation-dialogs/advanced.ru.md)

## Источники

- [Messenger](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/messenger)
- [Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
