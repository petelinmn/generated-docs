---
title: "Первое приложение: базовая теория"
lang: ru
track: winforms
kind: module
doc: basics
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Первое приложение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [C#: классы](../../../csharp/modules/04-oop-basics/overview.ru.md), [события и лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Оператору интернет-магазина нужна программа **OrderDesk**: окно со списком заказов, которое открывается двойным щелчком, ждёт действий и закрывается крестиком. Консольная программа так не умеет: она выполняет команды по порядку и завершается. Оконная программа, наоборот, большую часть времени ничего не делает и реагирует на то, что происходит: щелчки, нажатия клавиш, изменение размера.

В этом модуле создаётся проект, разбирается код запуска, строится первая форма и прослеживается её жизнь от конструктора до уничтожения. После него понятно, где писать код инициализации, где — код при закрытии и почему окно может «зависнуть».

## Подготовка

Нужны Windows 10 или 11 и .NET 10 SDK. Проект создаётся двумя командами:

```powershell
dotnet new winforms -n OrderDesk
cd OrderDesk
```

Шаблон создаёт `OrderDesk.csproj`, `Program.cs`, `Form1.cs` и `Form1.Designer.cs`. Для примеров трека `Form1.cs` и `Form1.Designer.cs` удаляются, вместо них — один файл `MainForm.cs`. В `OrderDesk.csproj` строка `OutputType` меняется с `WinExe` на `Exe`: тогда вместе с окном открывается консоль и видно то, что программа печатает через `Console.WriteLine`.

`OrderDesk.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>

</Project>
```

`Program.cs`:

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
```

Пример запускается командой `dotnet run`. Окно остаётся открытым, пока его не закроют; весь вывод виден в консоли.

## Общая картина

**Форма** (`Form`) — это окно. **Элемент управления** (control) — всё, что лежит на окне: надпись, кнопка, поле ввода. И форма, и элементы наследуют класс `Control`, поэтому у них общие свойства: `Text`, `Size`, `Location`, `Visible`.

Windows общается с окном **сообщениями**: «щёлкнули мышью», «перерисуйся», «закройся». Сообщения складываются в очередь, а программа крутит **цикл сообщений** (message loop): взять очередное, передать нужному элементу, дождаться конца обработки, взять следующее. Это похоже на оператора колл-центра с одной телефонной линией: пока идёт один разговор, остальные ждут.

```mermaid
flowchart LR
    U["user: mouse, keyboard"] --> Q["message queue"]
    OS["Windows: repaint, close"] --> Q
    Q --> L["message loop<br>Application.Run"] --> F["form and controls"] --> H["your event handlers"]
    H --> L
```

Поток, который крутит этот цикл и создал окна, называют **потоком интерфейса** (UI-поток).

## Разбор Program.cs

- `[STAThread]` переводит главный поток в режим **STA** (single-threaded apartment). Это режим технологии COM, на которой держатся буфер обмена, перетаскивание и системные диалоги; без атрибута они не работают.
- `ApplicationConfiguration.Initialize()` — метод, который генерируется при сборке. Он включает современный вид элементов (visual styles), задаёт способ отрисовки текста и режим масштабирования для экранов с высокой плотностью (DPI). Настройки берутся из свойств проекта.
- `Application.Run(new MainForm())` показывает форму и запускает цикл сообщений. Метод **не возвращается**, пока главная форма открыта.

## Первая форма

Форма — обычный класс. В конструкторе задают свойства окна и добавляют элементы в коллекцию `Controls`: пока элемент не добавлен, его на окне нет.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(420, 160);

        var label = new Label { Text = "No orders yet", AutoSize = true, Location = new Point(12, 12) };
        Controls.Add(label);

        Shown += (_, _) =>
        {
            Console.WriteLine($"title:    {Text}");
            Console.WriteLine($"controls: {Controls.Count} ({Controls[0].GetType().Name})");
            Console.WriteLine($"thread:   {Thread.CurrentThread.GetApartmentState()}, message loop: {Application.MessageLoop}");
        };
    }
}
```

```text
title:    Order desk
controls: 1 (Label)
thread:   STA, message loop: True
```

- `ClientSize` — размер рабочей области без рамки и заголовка; `Size` включал бы и их.
- `AutoSize = true` у надписи подгоняет её под текст, `Location` задаёт левый верхний угол относительно формы.
- Событие `Shown` наступает, когда окно впервые показано. В этот момент поток в режиме STA и внутри цикла сообщений: `Application.MessageLoop` равно `True`.

## Жизненный цикл формы

От создания до исчезновения форма проходит несколько этапов, и на каждый есть событие. Пример подписывается на них и сам закрывает окно, чтобы показать весь путь.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        Console.WriteLine($"constructor    visible={Visible}, handle={IsHandleCreated}");
        HandleCreated += (_, _) => Console.WriteLine("HandleCreated");
        Load += (_, _) => Console.WriteLine($"Load           visible={Visible}, handle={IsHandleCreated}");
        Activated += (_, _) => Console.WriteLine("Activated");
        Shown += (_, _) =>
        {
            Console.WriteLine("Shown");
            Close();
        };
        FormClosing += (_, e) => Console.WriteLine($"FormClosing    reason={e.CloseReason}");
        FormClosed += (_, _) => Console.WriteLine("FormClosed");
        Disposed += (_, _) => Console.WriteLine("Disposed");
    }
}
```

`Program.cs` здесь отличается двумя строками: форма сохраняется в переменную, а после `Run` печатается её состояние.

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var form = new MainForm();
        Application.Run(form);
        Console.WriteLine($"after Run      disposed={form.IsDisposed}");
    }
}
```

```text
constructor    visible=False, handle=False
HandleCreated
Load           visible=True, handle=True
Activated
Shown
FormClosing    reason=UserClosing
FormClosed
Disposed
after Run      disposed=True
```

- В конструкторе окна ещё не существует: `visible=False`, дескриптора (`handle`) нет. **Дескриптор** (`HWND`) — номер окна в Windows; он создаётся позже, перед показом.
- `Load` — дескриптор уже есть, окно вот-вот появится. Здесь обычно загружают данные и подгоняют размеры.
- `Shown` — окно показано впервые; в отличие от `Load`, наступает один раз и после отрисовки.
- `Close()` вызывает `FormClosing` (ещё можно отменить) и затем `FormClosed`. Причина `UserClosing` означает, что закрытие запросил пользователь или код через `Close`.
- Закрытая главная форма уничтожается (`Disposed`), цикл сообщений заканчивается, и `Run` возвращается. Пользоваться такой формой больше нельзя.

## Почему окно «зависает»

Цикл сообщений берёт следующее сообщение только после того, как обработчик вернул управление. Долгий обработчик останавливает всё: окно не перерисовывается, не двигается, таймеры молчат.

`MainForm.cs`:

```csharp
using System.Diagnostics;

namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        Shown += (_, _) =>
        {
            var ticks = 0;
            var timer = new System.Windows.Forms.Timer { Interval = 50 };
            timer.Tick += (_, _) => ticks++;
            timer.Start();

            Thread.Sleep(500);
            Console.WriteLine($"after blocking the UI thread: ticks={ticks}");

            BeginInvoke(() => Console.WriteLine("queued action runs after the handler"));
            Console.WriteLine("handler finished");
        };
    }
}
```

```text
after blocking the UI thread: ticks=0
handler finished
queued action runs after the handler
```

- Таймер должен был сработать около десяти раз за 500 мс, но не сработал ни разу: его сообщения стояли в очереди.
- `BeginInvoke` кладёт действие в ту же очередь, поэтому оно выполнилось только после конца обработчика.
Долгую работу выносят из UI-потока через `async`/`await` — этому посвящён модуль [10 · Потоки и асинхронность](../10-threading-and-async/basics.ru.md).

## Когда использовать

✅ WinForms подходит для внутренних инструментов и программ учёта под Windows: формы ввода, таблицы, работа с устройствами; для поддержки большого существующего кода; когда важна скорость разработки, а не необычный дизайн.

❌ Не подходит для Linux и macOS (там берут Avalonia или веб), для интерфейсов со сложным оформлением и анимацией (лучше [WPF](../../../wpf/overview.ru.md) или веб) и для приложения, которое должно открываться в браузере ([Blazor](../../../blazor/overview.ru.md)).

| Критерий | WinForms | [WPF](../../../wpf/overview.ru.md) | Веб-приложение |
|---|---|---|---|
| как описывается окно | код и дизайнер | разметка XAML | HTML и CSS |
| изменение внешнего вида | ограничено | шаблоны меняют всё | полное |
| порог входа | низкий | средний | средний |
| где работает | Windows | Windows | любой браузер |

## Попробуйте сами

<details><summary>Добавить в пример с жизненным циклом подписку на <code>Shown</code> ещё раз. Сколько раз напечатается строка?</summary>

Дважды: у события два обработчика, они вызываются по порядку подписки. Но второй вызовется уже после `Close()` из первого.

</details>

<details><summary>Убрать строку <code>Controls.Add(label)</code>. Что выведет первый пример?</summary>

Исключение `ArgumentOutOfRangeException` в `Controls[0]`: коллекция пуста. Его покажет обработчик необработанных исключений WinForms. Надпись как объект существует, но на окне её нет.

</details>

<details><summary>Заменить <code>Thread.Sleep(500)</code> на <code>await Task.Delay(500)</code> в асинхронном обработчике. Сколько тиков?</summary>

Около десяти (в контрольном прогоне — 8): `await` освобождает поток, цикл сообщений работает, таймер тикает. Обработчик объявляется как `Shown += async (_, _) => …`.

</details>

## Ошибки новичка

- ❌ Долгая работа в обработчике → ✅ `async`/`await`, чтобы цикл сообщений не стоял.
- ❌ Ожидать, что код после `Application.Run` выполнится, пока окно открыто → ✅ инициализацию писать в конструкторе или `Load`.
- ❌ Создать элемент и не добавить в `Controls` → ✅ всегда добавлять.
- ❌ Показывать повторно закрытую форму → ✅ создавать новый объект.

## Итоги

- Форма — класс; элементы добавляются в её коллекцию `Controls`.
- `Application.Run` показывает главную форму и крутит цикл сообщений до её закрытия.
- Обработчики выполняются по одному в UI-потоке; долгий обработчик замораживает окно.
- Порядок жизни: конструктор → `Load` → `Shown` → `FormClosing` → `FormClosed` → `Disposed`.

**Дальше:** окно есть, но оно ничего не делает. Какие бывают элементы и как реагировать на действия пользователя — [02 · Элементы и события](../02-controls-and-events/basics.ru.md).

## Связанные материалы

- [WPF: первое приложение](../../../wpf/modules/01-first-app/basics.ru.md) — тот же цикл сообщений под другим названием
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Windows Forms overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/)
- [ApplicationConfiguration](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net60)
- [Order of events in Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/order-of-events-in-windows-forms)
