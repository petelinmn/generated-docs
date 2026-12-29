---
title: "Квиз: первое приложение"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 01-first-app
part: 1
tags: [wpf, application-lifecycle, window, dispatcher, ui-thread]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: первое приложение

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вызывает InitializeComponent в окне?

- A) Показывает окно
- B) Создаёт объекты, описанные в XAML
- C) Запускает цикл сообщений
- D) Регистрирует окно в реестре Windows

<details><summary>Ответ</summary>

**B.** Метод загружает разметку окна. Показывает окно `Show`, цикл запускает `Application.Run`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какое событие окна позволяет отменить закрытие?

- A) `Closed`
- B) `Exit`
- C) `Closing`
- D) `Deactivated`

<details><summary>Ответ</summary>

**C.** `e.Cancel = true` в `Closing`. `Closed` и `Exit` наступают, когда отменять поздно. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Когда по умолчанию завершается приложение?

- A) Когда закрыто главное окно
- B) Когда закрыто последнее окно
- C) Только после `Shutdown`
- D) Когда окно свёрнуто

<details><summary>Ответ</summary>

**B.** `ShutdownMode` по умолчанию `OnLastWindowClose`. A — это `OnMainWindowClose`, C — `OnExplicitShutdown`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что произойдёт?

```csharp
await Task.Run(() => StatusText.Text = "3 orders");
```

<details><summary>Ответ</summary>

`InvalidOperationException`: лямбда выполняется в потоке пула, а `StatusText` принадлежит потоку интерфейса. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Выберите все верные утверждения

- [ ] A) XAML и code-behind — части одного класса
- [ ] B) `Loaded` наступает раньше конструктора
- [ ] C) После `await` в обработчике код продолжается в потоке интерфейса
- [ ] D) `ShowDialog` не блокирует другие окна

<details><summary>Ответ</summary>

**A, C.** `Loaded` наступает после конструктора; `ShowDialog` открывает модальное окно.

</details>

## 6. 🟡 Что выведет этот код в обработчике Loaded?

```csharp
Dispatcher.InvokeAsync(() => Console.WriteLine("Background"), DispatcherPriority.Background);
Dispatcher.InvokeAsync(() => Console.WriteLine("Normal"), DispatcherPriority.Normal);
Dispatcher.InvokeAsync(() => Console.WriteLine("Render"), DispatcherPriority.Render);
Console.WriteLine("Loaded handler finished");
```

<details><summary>Ответ</summary>

```text
Loaded handler finished
Normal
Render
Background
```

Операции ждут конца обработчика и выполняются по приоритету. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку

```csharp
Loaded += (_, _) => { int n = CountOrdersAsync().Result; };
```

<details><summary>Ответ</summary>

Взаимная блокировка: продолжение внутри `CountOrdersAsync` ждёт поток интерфейса. Нужны `async` и `await`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Обработчик DispatcherUnhandledException не установил e.Handled. Что будет?

- A) Исключение будет проигнорировано
- B) Приложение завершится
- C) Окно перезапустится
- D) Обработчик вызовут снова

<details><summary>Ответ</summary>

**B.** `Handled` по умолчанию `false`, исключение остаётся необработанным. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Второй экземпляр вызывает Shutdown(1) в OnStartup, но в App.xaml есть StartupUri. Что происходит?

- A) Окно не создаётся
- B) Окно всё равно создаётся перед завершением
- C) Ошибка компиляции
- D) Приложение не завершается никогда

<details><summary>Ответ</summary>

**B.** `Shutdown` ставит завершение в очередь, а переход по `StartupUri` происходит после `Startup`. Окно нужно создавать кодом. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Какой объект можно читать из фонового потока?

- A) Любой `TextBlock`
- B) Замороженную кисть
- C) Любую кисть
- D) Окно после `ConfigureAwait(false)`

<details><summary>Ответ</summary>

**B.** `Freeze()` снимает привязку к потоку. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Процесс жив, хотя главное окно закрыто. Назовите две возможные причины

<details><summary>Ключевые пункты ответа</summary>

- созданное, но не показанное окно при `OnLastWindowClose`;
- `OnExplicitShutdown` без вызова `Shutdown`;
- работающий не фоновый поток.

</details>

## 12. 🔴 Как запустить окно на отдельном потоке интерфейса?

<details><summary>Ключевые пункты ответа</summary>

- новый поток с `ApartmentState.STA`;
- создать окно и вызвать `Show`;
- запустить `Dispatcher.Run`;
- при закрытии вызвать `InvokeShutdown`.

</details>

