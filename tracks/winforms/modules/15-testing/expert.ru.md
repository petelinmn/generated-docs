---
title: "Тестирование: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Почему нужны STA и цикл сообщений

Буфер обмена, перетаскивание, файловые диалоги и ряд элементов используют COM и OLE, которым нужен однопоточный апартамент. `WindowsFormsSynchronizationContext` доставляет продолжения сообщениями окна; без `Application.Run` их никто не читает.

## Справочник

| Что проверить | Как |
|---|---|
| логика щелчка | `PerformClick` на показанной форме |
| клавиатура | `OnKeyPress` через тестовый наследник |
| рисование | `DrawToBitmap` |
| проверка ввода | `ValidateChildren` |
| привязка | `Show`, затем сравнить значения |
| найти элемент | `Controls.Find(name, true)` |

## Подвохи

1. `PerformClick` на невидимой форме молча ничего не делает.
2. Без контекста привязки значения не переносятся.
3. Асинхронный тест без цикла сообщений зависает или продолжается в чужом потоке.
4. Исключение в обработчике при `Application.Run` уходит в `ThreadException`, а не в тест.
5. Параллельные тесты с окнами мешают друг другу фокусом.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| свой помощник STA | нет зависимостей | поддерживать самим |
| готовый пакет атрибутов STA | короче тесты | зависимость от чужого пакета |

## Чек-лист code review

- Логика покрыта тестами без окон.
- Тесты окон идут в STA и освобождают формы.
- Нет `Sleep` и реальных диалогов.
- Есть таймаут против зависания.
- Проверка не может пройти впустую.

## Вопросы с собеседований

**1. Что тестировать в WinForms в первую очередь?**

<details><summary>Ответ</summary>

Логику презентера или модели представления.

</details>

**2. Зачем тесту STA?**

<details><summary>Ответ</summary>

Окна и OLE требуют однопоточного апартамента.

</details>

**3. Подвох: щелчок в тесте не сработал. Почему?**

<details><summary>Ответ</summary>

Форма не показана.

</details>

**4. Как ждать `async void` обработчик?**

<details><summary>Ответ</summary>

Никак напрямую: сохраняют задачу или ждут событие.

</details>

**5. Как избежать `Thread.Sleep`?**

<details><summary>Ответ</summary>

`TaskCompletionSource`.

</details>

**6. Что такое UI Automation?**

<details><summary>Ответ</summary>

Интерфейс Windows для доступа программ к элементам окон.

</details>

**7. Как проверить рисование?**

<details><summary>Ответ</summary>

`DrawToBitmap`.

</details>

**8. Что мешает тестировать `MessageBox`?**

<details><summary>Ответ</summary>

Он блокирует поток; прячут за интерфейсом.

</details>

**9. Почему сквозных тестов мало?**

<details><summary>Ответ</summary>

Медленные, хрупкие, плохо локализуют ошибку.

</details>

**10. Подвох: тест прошёл, хотя обработчик не выполнялся. Как защититься?**

<details><summary>Ответ</summary>

Проверять наблюдаемый эффект, а не отсутствие ошибки.

</details>

## Шпаргалка

```text
thread.SetApartmentState(ApartmentState.STA)
using var form = new Form { ShowInTaskbar = false }; form.Show();
dotnet run   (xunit.v3 test project)
```

## Связанные материалы

- [14 · Архитектура приложения](../14-application-architecture/expert.ru.md)

## Источники

- [xUnit v3](https://xunit.net/docs/getting-started/v3/getting-started)
- [STAThreadAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.stathreadattribute)
