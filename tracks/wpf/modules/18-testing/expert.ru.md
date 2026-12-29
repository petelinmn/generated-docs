---
title: "Тестирование: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 18-testing
part: 3
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Пирамида

| Уровень | Скорость | Что ловит | Хрупкость |
|---|---|---|---|
| view model | ms | logic | low |
| element (STA) | tens of ms | bindings, templates | medium |
| UI Automation | seconds | wiring, startup, focus | high |

## Справочник

| Нужно | Средство |
|---|---|
| STA thread | `Thread.SetApartmentState(ApartmentState.STA)` |
| drain the queue | `Dispatcher.Invoke(() => {}, DispatcherPriority.ApplicationIdle)` |
| run an async body | `Dispatcher.Run` + `InvokeShutdown` on completion |
| force layout | `Measure`, `Arrange`, `UpdateLayout` |
| binding errors | `PresentationTraceSources.DataBindingSource` |
| click without a mouse | `ButtonAutomationPeer` → `IInvokeProvider` |
| app resources | create `Application` once per process |

`Application` можно создать только один раз за процесс: тесты, зависящие от `App.xaml`, должны разделять его или загружать нужные словари сами.

## Подвохи

1. `x:Name` даёт `internal`-поля: из тестового проекта их не видно без `InternalsVisibleTo`.
2. Без очереди диспетчера часть обновлений не происходит.
3. `ContentRendered` и `Loaded` не приходят элементу, не находящемуся в окне.
4. Параллельные тесты и общий `Application` конфликтуют.
5. `IInvokeProvider.Invoke` асинхронен: клик выполнится из очереди.
6. Незавершённый диспетчер тестового потока копит ресурсы: вызывайте `InvokeShutdown`.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| свой STA-помощник | нет зависимостей, понятно | не годится для async без доработки |
| сторонние атрибуты (`Xunit.StaFact`) | коротко | ещё одна зависимость |
| UI-тесты | проверяют всё целиком | медленно и нестабильно |

## Чек-лист code review

- Логика покрыта тестами view model.
- View model не зависит от `MessageBox`, `Dispatcher`, окон.
- Тесты видов идут в STA и проверяют ошибки привязки.
- Нет `Thread.Sleep`.
- UI-тестов мало, они помечены отдельно.
- Тесты не зависят от культуры машины.

## Вопросы с собеседований

**1. Как MVVM помогает тестам?**

<details><summary>Ответ</summary>

Логика не зависит от элементов.

</details>

**2. Почему нужен STA?**

<details><summary>Ответ</summary>

Элементы WPF требуют однопоточного апартамента.

</details>

**3. Как проверить `INotifyPropertyChanged`?**

<details><summary>Ответ</summary>

Подписаться и собрать имена свойств.

</details>

**4. Как поймать ошибки привязки?**

<details><summary>Ответ</summary>

Слушатель `DataBindingSource`.

</details>

**5. Как нажать кнопку в тесте?**

<details><summary>Ответ</summary>

Команда напрямую или automation peer.

</details>

**6. Что такое UI Automation?**

<details><summary>Ответ</summary>

Интерфейс доступа к элементам для дикторов и тестов.

</details>

**7. Подвох: тест вида проходит, а на экране пусто.**

<details><summary>Ответ</summary>

Тест не проверяет компоновку и стили приложения.

</details>

**8. Как тестировать диалоги?**

<details><summary>Ответ</summary>

Подменить сервис диалогов.

</details>

**9. Что мешает параллельному запуску?**

<details><summary>Ответ</summary>

Общий `Application` и статическое состояние.

</details>

**10. Подвох: где тут `Loaded`?**

<details><summary>Ответ</summary>

Без окна он не придёт; поместите элемент в окно.

</details>

## Шпаргалка

```text
VM: plain xUnit · View: Sta.Run + DoEvents + FindName + trace listener · E2E: UI Automation
```

## Связанные материалы

- [19 · Архитектура приложения](../19-application-architecture/expert.ru.md)

## Источники

- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
- [UI Automation of a WPF custom control](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control)
