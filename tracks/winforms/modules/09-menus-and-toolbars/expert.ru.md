---
title: "Меню и панели инструментов: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 09-menus-and-toolbars
part: 2
tags: [winforms, menustrip, toolstrip, shortcuts, icommand]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Меню и панели инструментов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как это устроено

`ToolStrip` — элемент управления, который сам рисует свои пункты через `ToolStripRenderer`. `ToolStripItem` наследует `Component`, а не `Control`: у него нет дескриптора окна и фокуса. Сочетания клавиш обрабатываются на этапе предварительной обработки сообщения, раньше событий клавиатуры элемента с фокусом.

## Справочник

| Пункт | Для чего |
|---|---|
| `ToolStripMenuItem` | команда меню, подменю, отметка |
| `ToolStripButton` | кнопка панели |
| `ToolStripDropDownButton`, `ToolStripSplitButton` | кнопка с меню |
| `ToolStripComboBox`, `ToolStripTextBox` | ввод на полосе |
| `ToolStripStatusLabel`, `ToolStripProgressBar` | строка состояния |
| `ToolStripSeparator` | разделитель |
| `ToolStripControlHost` | любой элемент на полосе |

| Свойство | Смысл |
|---|---|
| `DisplayStyle` | `Image`, `Text`, `ImageAndText` |
| `CheckOnClick`, `Checked` | переключатель |
| `Command`, `CommandParameter` | привязка к `ICommand` |
| `Spring` | надпись строки состояния занимает свободное место |
| `ShowShortcutKeys` | показывать сочетание рядом с пунктом |

## Подвохи

1. Пункты не забирают фокус, проверка ввода не запускается.
2. Убранные пункты не освобождаются сами.
3. Порядок `Controls.Add` определяет, перекроет ли `Fill` полосу.
4. `Command` отражает `CanExecute` только после `CanExecuteChanged`.
5. Сочетание, занятое полем ввода (Ctrl+A, Ctrl+C), лучше не назначать пункту меню: меню его перехватит.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| обработчики `Click` | просто | доступность синхронизируют вручную |
| `ICommand` | одна точка правды, тесты | лишний тип и вызовы обновления |

## Чек-лист code review

- Одно действие — одна реализация.
- Доступность всех входов синхронна.
- Нет конфликтующих сочетаний.
- Динамические пункты освобождаются.
- Перед действием проверяется ввод.

## Вопросы с собеседований

**1. Является ли `ToolStripButton` элементом `Control`?**

<details><summary>Ответ</summary>

Нет, это `Component` на полосе.

</details>

**2. Как назначить Ctrl+S?**

<details><summary>Ответ</summary>

`ShortcutKeys = Keys.Control | Keys.S`.

</details>

**3. Зачем `ProcessCmdKey`?**

<details><summary>Ответ</summary>

Перехватить клавиши формы раньше элементов.

</details>

**4. Что делает `MainMenuStrip`?**

<details><summary>Ответ</summary>

Указывает главное меню формы для Alt.

</details>

**5. Как синхронно отключить кнопку и пункт?**

<details><summary>Ответ</summary>

Общая команда `ICommand`.

</details>

**6. Подвох: изменили состояние, а кнопка с командой не включилась. Почему?**

<details><summary>Ответ</summary>

Не поднято `CanExecuteChanged`.

</details>

**7. Где готовить контекстное меню?**

<details><summary>Ответ</summary>

В событии `Opening`.

</details>

**8. Подвох: сохранение из панели записало старое значение поля. Почему?**

<details><summary>Ответ</summary>

Фокус не уходил, привязка `OnValidation` не записала значение.

</details>

**9. Как перерисовать вид меню?**

<details><summary>Ответ</summary>

`ToolStripRenderer`.

</details>

**10. Что делает `CheckOnClick`?**

<details><summary>Ответ</summary>

Переключает `Checked` при щелчке.

</details>

## Шпаргалка

```text
new ToolStripMenuItem("&New", image, onClick) { ShortcutKeys = Keys.Control | Keys.N }
Controls: Fill first, then ToolStrip, MenuStrip, StatusStrip
item.Command = command; command raises CanExecuteChanged
```

## Связанные материалы

- [02 · Элементы и события](../02-controls-and-events/expert.ru.md)

## Источники

- [ToolStrip overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/toolstrip-control-overview-windows-forms)
- [ToolStripItem.Command](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.toolstripitem.command)
