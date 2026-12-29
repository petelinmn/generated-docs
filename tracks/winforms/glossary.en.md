---
title: "Glossary: Windows Forms"
lang: en
track: winforms
kind: track
doc: glossary
slug: winforms
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-29
---

# Glossary: Windows Forms

🌐 [Русский](glossary.ru.md) · **English**

## Form

<!-- match: =Form, forms -->

A WinForms application window: an object of a class derived from `Form`. [More](modules/01-first-app/basics.en.md)

## Control

<!-- match: control, controls, =Control -->

An object on a form: a button, a box, a list; all derive from `Control`. [More](modules/01-first-app/basics.en.md)

## Message loop

<!-- match: message loop -->

The UI thread loop that receives input and repaint messages from Windows and passes them to windows. [More](modules/01-first-app/basics.en.md)

## UI thread

<!-- match: UI thread -->

The thread that created the controls; only it should change them. [More](modules/01-first-app/basics.en.md)

## STA

<!-- match: =STA, STAThread -->

Single-threaded apartment, the COM thread mode the Windows UI requires. [More](modules/01-first-app/basics.en.md)

## HWND

<!-- match: HWND, window handle -->

A Windows window handle; a form and each control have one. [More](modules/01-first-app/basics.en.md)

## ApplicationContext

<!-- match: ApplicationContext -->

An object that decides when the application message loop ends. [More](modules/01-first-app/basics.en.md)

## Event

<!-- match: event, events -->

A notification from a control about an action or change that a handler subscribes to. [More](modules/02-controls-and-events/basics.en.md)

## Form designer

<!-- match: designer, form designer -->

The Visual Studio visual editor that writes the control layout into `Designer.cs` code. [More](modules/02-controls-and-events/basics.en.md)

## Designer.cs

<!-- match: Designer.cs, InitializeComponent -->

The second `partial` part of a form class, created and rewritten by the designer. [More](modules/02-controls-and-events/basics.en.md)

## Anchor

<!-- match: =Anchor -->

Ties control edges to container edges: the distances are kept on resize. [More](modules/03-layout/basics.en.md)

## Dock

<!-- match: =Dock, DockStyle -->

Sticks a control to a container edge or fills the remainder. [More](modules/03-layout/basics.en.md)

## AutoScaleMode

<!-- match: AutoScaleMode, AutoScaleDimensions -->

The way form sizes are recomputed for the screen scale or font. [More](modules/03-layout/basics.en.md)

## ListView

<!-- match: =ListView -->

A list of rows with columns and icons; a row is a ListViewItem. [Read more](modules/04-lists-and-input/basics.en.md)

## Mnemonic

<!-- match: mnemonic, mnemonics -->

An Alt letter marked with & in a caption that moves focus or activates a control. [Read more](modules/04-lists-and-input/basics.en.md)

## Modal window

<!-- match: modal window, modal dialog, modal form -->

A window that blocks the others until it is closed. [Read more](modules/05-forms-and-dialogs/basics.en.md)

## DialogResult

<!-- match: =DialogResult -->

The value a dialog closed with: OK, Cancel and others. [Read more](modules/05-forms-and-dialogs/basics.en.md)

## Data binding

<!-- match: data binding, binding, bindings -->

A link between a control property and an object property that moves values automatically. [Read more](modules/06-data-binding/basics.en.md)

## BindingSource

<!-- match: BindingSource -->

A mediator between controls and a list that keeps the current position. [Read more](modules/06-data-binding/basics.en.md)

## INotifyPropertyChanged

<!-- match: INotifyPropertyChanged -->

The interface that reports a property change. [Read more](modules/06-data-binding/basics.en.md)

## Virtual mode

<!-- match: virtual mode -->

A list or grid keeps only the row count and requests visible rows through an event. [Read more](modules/07-datagridview/basics.en.md)

## ErrorProvider

<!-- match: ErrorProvider -->

A component showing an error icon with a message next to a field. [Read more](modules/08-validation/basics.en.md)

## Command

<!-- match: ICommand -->

An object joining an action with whether it can run now. [Read more](modules/09-menus-and-toolbars/basics.en.md)

## Deadlock

<!-- match: deadlock -->

Two parties wait for each other and never proceed. [Read more](modules/10-threading-and-async/basics.en.md)

## UserControl

<!-- match: UserControl -->

A composite of several controls used as one. [Read more](modules/11-custom-controls/basics.en.md)

## GDI+

<!-- match: GDI+ -->

The Windows drawing library exposed in .NET as Graphics, Pen, Brush. [Read more](modules/12-drawing/basics.en.md)

## Double buffering

<!-- match: double buffering -->

Drawing a frame in memory and copying it to the screen, without flicker. [Read more](modules/12-drawing/basics.en.md)

## DPI

<!-- match: =DPI -->

Dots per inch; 96 corresponds to 100% scaling. [Read more](modules/13-dpi-and-theming/basics.en.md)

## MVP

<!-- match: =MVP -->

Model–View–Presenter: the form shows, the presenter decides, the model holds data and rules. [Read more](modules/14-application-architecture/basics.en.md)

## Dependency injection

<!-- match: dependency injection, =DI -->

An object receives the services it needs from outside instead of creating them. [Read more](modules/14-application-architecture/basics.en.md)

## UI Automation

<!-- match: UI Automation -->

A Windows interface through which programs read and drive window elements. [Read more](modules/15-testing/basics.en.md)

## USER and GDI objects

<!-- match: USER objects, GDI objects -->

System window and graphics resources with a per-process limit. [Read more](modules/16-performance-and-resources/basics.en.md)

## Satellite assembly

<!-- match: satellite assembly, satellite assemblies -->

An assembly holding only the resources of one language. [Read more](modules/17-settings-and-deployment/basics.en.md)

## P/Invoke

<!-- match: P/Invoke -->

Calling a native library function from .NET through a C# declaration. [Read more](modules/18-migration-and-interop/basics.en.md)

## WndProc

<!-- match: WndProc -->

The method every window message passes through. [Read more](modules/18-migration-and-interop/basics.en.md)
