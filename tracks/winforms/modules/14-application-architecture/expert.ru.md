---
title: "Архитектура приложения: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 14-application-architecture
part: 3
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Архитектура приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Варианты MVP

В **Passive View** форма не знает о модели, всё перекладывает презентер. В **Supervising Controller** простое отображение делает привязка, а презентер берёт только сложную логику — обычно это практичнее в WinForms.

```mermaid
flowchart TD
    subgraph Passive
      V1["View"] <--> P1["Presenter"] --> M1["Model"]
    end
    subgraph Supervising
      V2["View"] <--> P2["Presenter"] --> M2["Model"]
      V2 -. binding .-> M2
    end
```

## Справочник

| Задача | Решение |
|---|---|
| открыть диалог из презентера | интерфейс `IDialogService` |
| связь между формами | события или общий сервис |
| настройки | `IOptions<T>` из хоста |
| необработанные ошибки | `Application.ThreadException`, `AppDomain.UnhandledException` |
| один экземпляр приложения | именованный `Mutex` |

## Подвохи

1. Подписка службы-синглтона на событие держит форму в памяти.
2. Transient-объекты с `IDisposable` из корневого контейнера накапливаются.
3. Scoped-сервис из корня превращается в синглтон.
4. Интерфейс View, повторяющий элементы, не даёт настоящей независимости.
5. `async void` в презентере теряет исключения для вызывающего.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| MVP | явный поток, легко вводить по частям | много интерфейсного кода |
| MVVM | мало кода в форме | привязки ошибаются молча или в рантайме |
| DI-контейнер | замена зависимостей, общий подход | косвенность, ошибки разрешения при запуске |

## Чек-лист code review

- В презентере и моделях нет типов `System.Windows.Forms`.
- Обработчики форм в одну-две строки.
- Зависимости в конструкторе.
- Формы из контейнера освобождаются.
- Подписки на синглтоны снимаются.

## Вопросы с собеседований

**1. Зачем разделять форму и логику?**

<details><summary>Ответ</summary>

Тестируемость, повторное использование, изменяемость.

</details>

**2. MVP против MVVM?**

<details><summary>Ответ</summary>

Презентер вызывает методы View; модель представления о View не знает и связана привязками.

</details>

**3. Что такое Passive View?**

<details><summary>Ответ</summary>

View без логики и без знания модели.

</details>

**4. Как открыть диалог, не завися от WinForms?**

<details><summary>Ответ</summary>

Через интерфейс службы диалогов.

</details>

**5. Подвох: синглтон с событием и форма — что пойдёт не так?**

<details><summary>Ответ</summary>

Форма не соберётся сборщиком, пока подписана.

</details>

**6. Какие времена жизни есть в DI?**

<details><summary>Ответ</summary>

`Singleton`, `Scoped`, `Transient`.

</details>

**7. Где создавать главную форму?**

<details><summary>Ответ</summary>

В корне композиции — `Program.Main`.

</details>

**8. Подвох: есть ли в WinForms области (scope) запроса?**

<details><summary>Ответ</summary>

Нет, их создают вручную, например на диалог.

</details>

**9. Как вводить MVP в старое приложение?**

<details><summary>Ответ</summary>

По одной форме, начиная с самой изменяемой.

</details>

**10. Что проверяет компилятор в привязках?**

<details><summary>Ответ</summary>

Только имена через `nameof`; типы — нет.

</details>

## Шпаргалка

```text
MVP: IView { values; events; Show...() }  +  Presenter(view, services)
MVVM: ViewModel(INPC, ICommand) <- DataBindings / Command
DI: Host.CreateApplicationBuilder(); Services.Add...; GetRequiredService<MainForm>()
```

## Связанные материалы

- [06 · Привязка данных](../06-data-binding/expert.ru.md)

## Источники

- [Dependency injection guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
- [GUI Architectures (Martin Fowler)](https://martinfowler.com/eaaDev/uiArchs.html)
