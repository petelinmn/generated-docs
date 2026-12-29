---
title: "Первое приложение: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Первое приложение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## От Windows до обработчика

Каждый элемент WinForms — объект с собственным окном Windows. Сообщение приходит в метод `WndProc`, тот превращает его в вызов `OnXxx`, а `OnXxx` поднимает событие.

```mermaid
flowchart LR
    M["WM_LBUTTONUP"] --> W["WndProc"] --> O["OnClick (virtual)"] --> E["Click event"] --> H["handlers"]
```

## Дескриптор создаётся лениво

Окно Windows не создаётся, пока оно не понадобится. Чтение свойства `Handle` создаёт его немедленно.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private const int WmClose = 0x0010;

    public MainForm()
    {
        Text = "Order desk";
        Console.WriteLine($"constructor: handle created = {IsHandleCreated}");
        var handle = Handle;
        Console.WriteLine($"after reading Handle: created = {IsHandleCreated}");
        Shown += (_, _) => Close();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmClose)
            Console.WriteLine("WndProc: WM_CLOSE");
        base.WndProc(ref m);
    }
}
```

```text
constructor: handle created = False
after reading Handle: created = True
WndProc: WM_CLOSE
```

`WndProc` переопределяют, чтобы обработать то, для чего нет события; вызов `base.WndProc` обязателен, иначе окно перестаёт работать. Изменение некоторых свойств (например, `ShowInTaskbar`) пересоздаёт дескриптор: `HandleCreated` приходит снова.

## Обращение из чужого потока

Элементы принадлежат UI-потоку, но проверка этого по умолчанию включена **только под отладчиком**.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private readonly Label _status = new() { Text = "idle", AutoSize = true };

    public MainForm()
    {
        Text = "Order desk";
        Controls.Add(_status);
        Shown += async (_, _) =>
        {
            Console.WriteLine($"checks enabled: {CheckForIllegalCrossThreadCalls}");
            await Task.Run(() =>
            {
                Console.WriteLine($"InvokeRequired in the pool: {_status.InvokeRequired}");
                try
                {
                    _status.Text = "from the pool";
                    Console.WriteLine("assignment succeeded");
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine(e.GetType().Name);
                }
            });
            CheckForIllegalCrossThreadCalls = true;
            await Task.Run(() =>
            {
                try
                {
                    _status.Text = "again";
                    Console.WriteLine("assignment succeeded");
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine($"with checks on: {e.GetType().Name}");
                }
            });
            await Task.Run(async () => await _status.InvokeAsync(() => _status.Text = "marshaled"));
            Console.WriteLine($"status: {_status.Text}");
        };
    }
}
```

```text
checks enabled: False
InvokeRequired in the pool: True
assignment succeeded
with checks on: InvalidOperationException
status: marshaled
```

Без отладчика присваивание из пула прошло молча. Это не значит, что так можно: результат — случайные сбои, повреждённое состояние или зависание. Правильно — `InvokeAsync` (с .NET 9), `BeginInvoke` или возврат в UI-поток через `await`. Подробнее — [10 · Потоки](../10-threading-and-async/basics.ru.md).

## Справочник

| Член | Назначение |
|---|---|
| `Application.Run(form)` / `Run(context)` / `Run()` | цикл сообщений |
| `Application.Exit()` | закрыть все формы и выйти из циклов |
| `Application.ExitThread()` | выйти из цикла текущего потока |
| `Application.DoEvents()` | обработать сообщения из очереди прямо сейчас |
| `Application.OpenForms` | открытые формы |
| `Application.AddMessageFilter` | видеть сообщения раньше элементов (`IMessageFilter`) |
| `Application.SetHighDpiMode`, `SetColorMode`, `SetDefaultFont` | общий вид, до создания окон |

## Подвохи

1. `DoEvents` внутри обработчика позволяет войти в тот же обработчик повторно.
2. Проверка потоков без отладчика выключена.
3. Исключение в конструкторе главной формы происходит до цикла сообщений: `ThreadException` его не видит.
4. `Load` у дочерней формы с ошибкой под отладчиком 64-разрядной Windows может «проглатываться».
5. `Application.Exit` вызывает `FormClosing` у всех открытых форм, и любая может отменить выход.
6. Элементы, не добавленные в `Controls`, не уничтожаются вместе с формой.

> ⚠️ Проверить: пункт 4 известен по старым описаниям поведения Windows и здесь не воспроизводился.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `Run(form)` | просто | приложение привязано к одному окну |
| `ApplicationContext` | полный контроль | окна нужно считать самому |
| диалог `ThreadException` по умолчанию | ничего не писать | пользователь «продолжает» с испорченным состоянием |

## Чек-лист code review

- `Main` помечен `[STAThread]`.
- Конструктор формы не делает долгой работы.
- Нет `DoEvents` как способа «разморозить» окно.
- Нет обращений к элементам из фоновых потоков.
- Необработанные исключения записываются в журнал.
- Переопределённые `OnXxx` и `WndProc` вызывают базовый метод.

## Вопросы с собеседований

**1. Что делает `Application.Run`?**

<details><summary>Ответ</summary>

Показывает форму и крутит цикл сообщений.

</details>

**2. Зачем `[STAThread]`?**

<details><summary>Ответ</summary>

Требование COM: буфер обмена, перетаскивание, диалоги.

</details>

**3. `Load` и `Shown`?**

<details><summary>Ответ</summary>

`Load` до показа, `Shown` после первого показа, один раз.

</details>

**4. Как отменить закрытие?**

<details><summary>Ответ</summary>

`FormClosing`, `e.Cancel = true`.

</details>

**5. Что такое `WndProc`?**

<details><summary>Ответ</summary>

Обработчик сообщений Windows элемента.

</details>

**6. Подвох: код из фона меняет надпись и «работает». Всё в порядке?**

<details><summary>Ответ</summary>

Нет: проверка просто выключена без отладчика.

</details>

**7. Зачем `ApplicationContext`?**

<details><summary>Ответ</summary>

Своё правило завершения приложения.

</details>

**8. Почему `DoEvents` опасен?**

<details><summary>Ответ</summary>

Повторный вход в обработчики.

</details>

**9. Когда создаётся дескриптор?**

<details><summary>Ответ</summary>

Лениво: при показе или чтении `Handle`.

</details>

**10. Подвох: куда уходит исключение из `async void`-обработчика?**

<details><summary>Ответ</summary>

В контекст синхронизации UI, то есть в `ThreadException`.

</details>

## Шпаргалка

```text
[STAThread] → ApplicationConfiguration.Initialize() → Application.Run(form)
ctor → Load → Shown → FormClosing → FormClosed → Disposed
```

## Связанные материалы

- [WPF: первое приложение, экспертная](../../../wpf/modules/01-first-app/expert.ru.md)

## Источники

- [Control.CheckForIllegalCrossThreadCalls](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.checkforillegalcrossthreadcalls)
- [Control.WndProc](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.wndproc)
