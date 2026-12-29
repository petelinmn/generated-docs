---
title: "Словарь: Windows Forms"
lang: ru
track: winforms
kind: track
doc: glossary
slug: winforms
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-29
---

# Словарь: Windows Forms

🌐 **Русский** · [English](glossary.en.md)

## Форма

<!-- match: форма, формы, форме, форму, формой, =Form -->

Окно приложения WinForms: объект класса-наследника `Form`. [Подробнее](modules/01-first-app/basics.ru.md)

## Элемент управления

<!-- match: элемент управления, элементы управления, элементов управления, =Control -->

Объект на форме: кнопка, поле, список; все наследуют `Control`. [Подробнее](modules/01-first-app/basics.ru.md)

## Цикл сообщений

<!-- match: цикл сообщений, цикла сообщений, message loop -->

Цикл UI-потока, получающий от Windows сообщения о вводе и перерисовке и передающий их окнам. [Подробнее](modules/01-first-app/basics.ru.md)

## Поток интерфейса

<!-- match: поток интерфейса, потока интерфейса, UI-поток, UI-потока, UI-потоке -->

Поток, создавший элементы; только он должен их менять. [Подробнее](modules/01-first-app/basics.ru.md)

## STA

<!-- match: =STA, STAThread -->

Однопоточный апартамент COM — режим потока, который требуется интерфейсу Windows. [Подробнее](modules/01-first-app/basics.ru.md)

## HWND

<!-- match: HWND, дескриптор окна -->

Дескриптор окна Windows; есть у формы и у каждого элемента управления. [Подробнее](modules/01-first-app/basics.ru.md)

## ApplicationContext

<!-- match: ApplicationContext -->

Объект, определяющий, когда заканчивается цикл сообщений приложения. [Подробнее](modules/01-first-app/basics.ru.md)

## Событие

<!-- match: событие, события, событий, событием -->

Уведомление элемента о действии или изменении, на которое подписывают обработчик. [Подробнее](modules/02-controls-and-events/basics.ru.md)

## Дизайнер форм

<!-- match: дизайнер, дизайнера, дизайнере -->

Визуальный редактор Visual Studio, записывающий расположение элементов в код `Designer.cs`. [Подробнее](modules/02-controls-and-events/basics.ru.md)

## Designer.cs

<!-- match: Designer.cs, InitializeComponent -->

Вторая `partial`-часть класса формы, которую создаёт и переписывает дизайнер. [Подробнее](modules/02-controls-and-events/basics.ru.md)

## Anchor

<!-- match: =Anchor -->

Привязка краёв элемента к краям контейнера: расстояния сохраняются при изменении размера. [Подробнее](modules/03-layout/basics.ru.md)

## Dock

<!-- match: =Dock, DockStyle -->

Прилипание элемента к краю контейнера или заполнение остатка. [Подробнее](modules/03-layout/basics.ru.md)

## AutoScaleMode

<!-- match: AutoScaleMode, AutoScaleDimensions -->

Способ пересчёта размеров формы под масштаб экрана или шрифт. [Подробнее](modules/03-layout/basics.ru.md)

## ListView

<!-- match: =ListView -->

Список строк с колонками и значками; строка — объект ListViewItem. [Подробнее](modules/04-lists-and-input/basics.ru.md)

## Мнемоника

<!-- match: мнемоника, мнемоники, мнемонику -->

Буква с Alt, отмеченная знаком & в тексте, переводящая фокус или нажимающая элемент. [Подробнее](modules/04-lists-and-input/basics.ru.md)

## Модальное окно

<!-- match: модальное окно, модальный диалог, модальную форму, модальной формы -->

Окно, не дающее работать с остальными, пока его не закроют. [Подробнее](modules/05-forms-and-dialogs/basics.ru.md)

## DialogResult

<!-- match: =DialogResult -->

Значение, с которым закрылся диалог: OK, Cancel и другие. [Подробнее](modules/05-forms-and-dialogs/basics.ru.md)

## Привязка данных

<!-- match: привязка данных, привязки данных, привязку данных, привязка, привязки -->

Связь свойства элемента со свойством объекта, переносящая значения автоматически. [Подробнее](modules/06-data-binding/basics.ru.md)

## BindingSource

<!-- match: BindingSource -->

Посредник между элементами и списком, хранящий текущую позицию. [Подробнее](modules/06-data-binding/basics.ru.md)

## INotifyPropertyChanged

<!-- match: INotifyPropertyChanged -->

Интерфейс, сообщающий об изменении свойства. [Подробнее](modules/06-data-binding/basics.ru.md)

## Виртуальный режим

<!-- match: виртуальный режим, виртуальном режиме, виртуального режима -->

Список или таблица хранит только число строк и запрашивает видимые по событию. [Подробнее](modules/07-datagridview/basics.ru.md)

## ErrorProvider

<!-- match: ErrorProvider -->

Компонент, показывающий значок с сообщением об ошибке рядом с полем. [Подробнее](modules/08-validation/basics.ru.md)

## Команда

<!-- match: ICommand -->

Объект, объединяющий действие и ответ, можно ли его сейчас выполнить. [Подробнее](modules/09-menus-and-toolbars/basics.ru.md)

## Взаимная блокировка

<!-- match: взаимная блокировка, взаимную блокировку, взаимной блокировки -->

Два участника ждут друг друга и не продолжаются никогда. [Подробнее](modules/10-threading-and-async/basics.ru.md)

## UserControl

<!-- match: UserControl -->

Составной элемент из нескольких элементов, используемый как один. [Подробнее](modules/11-custom-controls/basics.ru.md)

## GDI+

<!-- match: GDI+ -->

Библиотека Windows для рисования, доступная в .NET через Graphics, Pen, Brush. [Подробнее](modules/12-drawing/basics.ru.md)

## Двойная буферизация

<!-- match: двойная буферизация, двойной буферизации -->

Рисование кадра в памяти и перенос готового на экран, без мерцания. [Подробнее](modules/12-drawing/basics.ru.md)

## DPI

<!-- match: =DPI -->

Число точек на дюйм; 96 соответствует масштабу 100 %. [Подробнее](modules/13-dpi-and-theming/basics.ru.md)

## MVP

<!-- match: =MVP -->

Model–View–Presenter: форма показывает, презентер решает, модель хранит данные и правила. [Подробнее](modules/14-application-architecture/basics.ru.md)

## Внедрение зависимостей

<!-- match: внедрение зависимостей, внедрения зависимостей, =DI -->

Объект получает нужные службы извне, а не создаёт их сам. [Подробнее](modules/14-application-architecture/basics.ru.md)

## UI Automation

<!-- match: UI Automation -->

Интерфейс Windows, через который программы читают элементы окон и управляют ими. [Подробнее](modules/15-testing/basics.ru.md)

## Объекты USER и GDI

<!-- match: объекты USER, объектов USER, объекты GDI, объектов GDI -->

Системные ресурсы окон и графики с ограниченным числом на процесс. [Подробнее](modules/16-performance-and-resources/basics.ru.md)

## Сателлитная сборка

<!-- match: сателлитная сборка, сателлитные сборки -->

Сборка только с ресурсами одного языка. [Подробнее](modules/17-settings-and-deployment/basics.ru.md)

## P/Invoke

<!-- match: P/Invoke -->

Вызов функции нативной библиотеки из .NET по объявлению в C#. [Подробнее](modules/18-migration-and-interop/basics.ru.md)

## WndProc

<!-- match: WndProc -->

Метод, через который проходят все сообщения окна. [Подробнее](modules/18-migration-and-interop/basics.ru.md)
