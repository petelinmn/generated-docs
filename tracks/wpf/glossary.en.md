---
title: "Glossary: WPF"
lang: en
track: wpf
kind: track
doc: glossary
slug: wpf
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-29
---

# Glossary: WPF

🌐 [Русский](glossary.ru.md) · **English**

## XAML

<!-- match: XAML -->

An XML-based markup language that describes a tree of .NET objects: elements become objects, attributes become properties and event handlers. [More](modules/02-xaml/basics.en.md)

## BAML

<!-- match: BAML -->

The binary form of XAML produced by the markup compiler and embedded in the assembly; `InitializeComponent` reads it. [More](modules/02-xaml/expert.en.md)

## Code-behind

<!-- match: code-behind -->

The C# file holding the other `partial` part of the XAML class: the constructor and event handlers. [More](modules/01-first-app/basics.en.md)

## Dispatcher

<!-- match: =Dispatcher, dispatcher -->

The work queue of a UI thread: it runs items one at a time in priority order. [More](modules/01-first-app/basics.en.md)

## UI thread

<!-- match: UI thread, UI threads -->

The thread that created the window's elements; only it may read and change their properties. [More](modules/01-first-app/basics.en.md)

## STA

<!-- match: =STA, STAThread -->

Single-threaded apartment, a COM mode: the required mode of a thread that creates WPF windows. [More](modules/01-first-app/advanced.en.md)

## ShutdownMode

<!-- match: ShutdownMode -->

The application property that says when it ends: after the last window, after the main window, or only on `Shutdown`. [More](modules/01-first-app/basics.en.md)

## Freezable

<!-- match: Freezable, Freeze, frozen object, frozen objects -->

An object (brush, geometry) that can be frozen: it becomes immutable and usable from any thread. [More](modules/01-first-app/expert.en.md)

## Markup extension

<!-- match: markup extension, markup extensions -->

A construct in curly braces, such as `{StaticResource Accent}`, that computes a property value instead of parsing a string. [More](modules/02-xaml/basics.en.md)

## Type converter

<!-- match: type converter, type converters -->

A class that turns an attribute string into a value of the required type: `"16,8"` into `Thickness`. [More](modules/02-xaml/basics.en.md)

## Attached property

<!-- match: attached property, attached properties -->

A property declared by one class and stored on another object: `Grid.Row` on a button. [More](modules/02-xaml/basics.en.md)

## Logical tree

<!-- match: logical tree -->

The tree of elements and content as the markup describes it. [More](modules/02-xaml/advanced.en.md)

## Resource

<!-- match: resource dictionary, resource dictionaries, ResourceDictionary, StaticResource, DynamicResource -->

A keyed object in an element's resource dictionary; markup finds it by key, searching up the tree. [More](modules/02-xaml/basics.en.md)

## Panel

<!-- match: =Panel, layout panel, layout panels -->

An element that positions child elements: `Grid`, `StackPanel`, `DockPanel` and others. [More](modules/03-layout/basics.en.md)

## Measure and Arrange

<!-- match: Measure, Arrange, MeasureOverride, ArrangeOverride, DesiredSize -->

The two layout passes: first elements report their desired size, then the parent gives each one a rectangle. [More](modules/03-layout/basics.en.md)

## Device-independent unit

<!-- match: device-independent unit, device-independent units, DIP -->

The WPF unit of size, 1/96 of an inch; at 100% scale it equals a pixel. [More](modules/03-layout/basics.en.md)

## Virtualization

<!-- match: virtualization, VirtualizingStackPanel -->

A list creates elements only for visible rows. [More](modules/03-layout/advanced.en.md)

## Data binding

<!-- match: data binding, =Binding, bindings -->

A link between a control property and an object property that carries values without manual copying. [More](modules/05-data-binding/basics.en.md)

## DataContext

<!-- match: DataContext -->

The object binding paths of an element start from by default; inherited down the tree. [More](modules/05-data-binding/basics.en.md)

## MVVM

<!-- match: MVVM -->

A split into a model, a view (markup) and a view model holding state and commands. [More](modules/06-mvvm-and-commands/basics.en.md)

## View model

<!-- match: view model, view models -->

A class with the data and commands of a screen that knows nothing about controls. [More](modules/06-mvvm-and-commands/basics.en.md)

## Command (ICommand)

<!-- match: ICommand, RelayCommand -->

An action object with "execute" and "can execute" that a button binds to. [More](modules/06-mvvm-and-commands/basics.en.md)

## Dependency property

<!-- match: dependency property, dependency properties, DependencyProperty -->

A property stored in the WPF property system: supports binding, styles, animation and inheritance. [More](modules/07-dependency-properties/basics.en.md)

## Routed event

<!-- match: routed event, routed events -->

An event that travels the element tree: down (tunnel), up (bubble) or stays at the source. [More](modules/08-routed-events-and-input/basics.en.md)

## Trigger

<!-- match: =Trigger, triggers, DataTrigger -->

A set of setters active while a condition holds. [More](modules/09-resources-styles-triggers/basics.en.md)

## ControlTemplate

<!-- match: ControlTemplate -->

A template defining what a control consists of on screen. [More](modules/10-templates/basics.en.md)

## DataTemplate

<!-- match: DataTemplate -->

A template defining how to show a data object. [More](modules/10-templates/basics.en.md)

## Collection view

<!-- match: collection view, ICollectionView -->

A layer over a collection holding order, filter, groups and the current item. [More](modules/11-items-and-collections/basics.en.md)

## INotifyDataErrorInfo

<!-- match: INotifyDataErrorInfo -->

The interface a view model uses to report errors of its properties. [More](modules/12-validation/basics.en.md)

## Custom control

<!-- match: custom control, custom controls -->

A control subclass with a replaceable default template. [More](modules/15-custom-controls/basics.en.md)

## AutomationPeer

<!-- match: AutomationPeer, automation peer -->

The object through which screen readers and tests see and drive a control. [More](modules/15-custom-controls/basics.en.md)

## Geometry

<!-- match: geometry, geometries, =Geometry -->

A description of a shape outline without brush or pen. [More](modules/16-graphics-and-animation/basics.en.md)

## Weak event

<!-- match: weak event, weak events, WeakEventManager -->

A subscription that does not keep the subscriber from being collected. [More](modules/17-performance/basics.en.md)

## HWND

<!-- match: HWND -->

A Windows window handle used to call Win32 functions. [More](modules/20-deployment-and-interop/basics.en.md)
