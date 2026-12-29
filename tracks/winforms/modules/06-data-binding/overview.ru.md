---
title: "Привязка данных"
lang: ru
track: winforms
kind: module
doc: overview
slug: 06-data-binding
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, data-binding, bindingsource, bindinglist, inotifypropertychanged]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Привязка данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Привязка данных связывает свойство элемента со свойством объекта, чтобы значения переносились сами. `BindingSource` держит список и «текущую строку», `BindingList<T>` сообщает о добавлении и удалении, `INotifyPropertyChanged` — об изменении свойств.

## Ключевые идеи

- `DataBindings.Add(свойство, источник, член)`.
- Список — `DataSource` и `DisplayMember`.
- Без уведомлений интерфейс не узнаёт об изменениях.
- Все элементы с общим источником видят одну текущую строку.

## Минимальный пример

```csharp
var source = new BindingSource { DataSource = orders };
list.DataSource = source;
box.DataBindings.Add("Text", source, "Customer");
```

## Когда применять, а когда нет

- ✅ Формы редактирования и таблицы.
- ❌ Один раз показать значение: проще присвоить.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `BindingSource`, `BindingList<T>`, `INotifyPropertyChanged` |
| [2. Продвинутая теория](advanced.ru.md) | `Format`/`Parse`, master-detail, что не обновляется |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 06-data-binding level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 06-data-binding level 6` |

## Связанные материалы

- Пререквизиты: [04 · Списки и ввод](../04-lists-and-input/overview.ru.md), [05 · Окна и диалоги](../05-forms-and-dialogs/overview.ru.md)
- Дальше: [07 · DataGridView](../07-datagridview/overview.ru.md)
- [WPF: привязка данных](../../../wpf/modules/05-data-binding/basics.ru.md)
