---
title: "Привязка данных: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 06-data-binding
part: 1
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Привязка данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как это устроено

У формы есть `BindingContext`: для каждого источника он держит `CurrencyManager` (для списка — позиция) или `PropertyManager` (для одного объекта). Поэтому элементы одной формы, привязанные к одному источнику, синхронны, а две формы — каждая со своей позицией.

## Справочник

| Интерфейс или тип | Что даёт |
|---|---|
| `INotifyPropertyChanged` | обновление свойства |
| `IBindingList`, `BindingList<T>` | добавление, удаление, изменения элементов |
| `IEditableObject` | отмена правки строки (`BeginEdit`, `CancelEdit`) |
| `IDataErrorInfo`, `INotifyDataErrorInfo` | ошибки модели для `ErrorProvider` и таблицы |
| `DataSourceUpdateMode` | `OnValidation` (по умолчанию), `OnPropertyChanged`, `Never` |
| `ControlUpdateMode` | `OnPropertyChanged` (по умолчанию), `Never` |

## Подвохи

1. `List<T>` как источник не сообщает о добавлении.
2. Значение из поля попадает в объект только после проверки.
3. Ошибка разбора держит фокус и не даёт закрыть форму.
4. `BindingList<T>` не сортируется и не фильтруется.
5. Строковое имя члена ломается при переименовании.
6. Изменение источника из фонового потока приводит к обращению к элементам не из того потока.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| привязка | мало кода, синхронность | ошибки видны только при запуске |
| копирование в коде | всё явно и под отладчиком | легко забыть поле |

## Чек-лист code review

- Изменяемые списки — `BindingList<T>`.
- Модели сообщают об изменениях.
- `nameof` вместо строк.
- Перед сохранением вызван `EndEdit`.
- Данные не меняются из фонового потока.

## Вопросы с собеседований

**1. Зачем `BindingSource`, если можно привязаться к списку напрямую?**

<details><summary>Ответ</summary>

Единая позиция, `AddNew`, события, замена данных без перепривязки элементов.

</details>

**2. Чем `BindingList<T>` отличается от `ObservableCollection<T>`?**

<details><summary>Ответ</summary>

WinForms понимает `IBindingList`; `ObservableCollection<T>` — это `INotifyCollectionChanged`, на который привязка WinForms не подписывается.

</details>

**3. Когда значение поля попадает в объект по умолчанию?**

<details><summary>Ответ</summary>

После проверки, при уходе фокуса.

</details>

**4. Что делает `INotifyPropertyChanged`?**

<details><summary>Ответ</summary>

Сообщает привязке, что свойство изменилось.

</details>

**5. Как сделать master-detail?**

<details><summary>Ответ</summary>

`new BindingSource(master, nameof(Parent.Children))`.

</details>

**6. Подвох: добавили в `List<T>`, а таблица не изменилась. Почему?**

<details><summary>Ответ</summary>

`List<T>` не уведомляет.

</details>

**7. Что такое `CurrencyManager`?**

<details><summary>Ответ</summary>

Объект, хранящий текущую позицию в привязанном списке.

</details>

**8. Как дать пользователю отменить правку строки?**

<details><summary>Ответ</summary>

Реализовать `IEditableObject`.

</details>

**9. Как показать в поле «25.50 RUB», а хранить число?**

<details><summary>Ответ</summary>

События `Format` и `Parse`.

</details>

**10. Подвох: форма не закрывается, а обработчиков `FormClosing` нет. Что проверить?**

<details><summary>Ответ</summary>

Ошибку проверки или разбора в поле с фокусом.

</details>

## Шпаргалка

```text
source = new BindingSource { DataSource = new BindingList<T>() };
box.DataBindings.Add(nameof(box.Text), source, nameof(T.Name), true, DataSourceUpdateMode.OnPropertyChanged);
list.DataSource = source; list.DisplayMember = nameof(T.Name);
```

## Связанные материалы

- [C#: события](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)

## Источники

- [BindingContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.bindingcontext)
- [BindingList](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.bindinglist-1)
