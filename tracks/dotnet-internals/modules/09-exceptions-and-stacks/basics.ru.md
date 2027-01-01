---
title: "09 · Исключения и стек: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 09 · Исключения и стек: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md), [JIT-компиляция](../04-jit/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

В журнале сервиса заказов — ошибка «нет чая», а место указано в обработчике, который её записал. Где она случилась, неизвестно. В другой раз сервис исчез без единой записи. После модуля читатель умеет:

- рассказать по шагам, что делает среда после `throw`;
- не терять место ошибки;
- отличить сбой, который можно поймать, от того, который нельзя.

## Модель: пожарная тревога в башне

В башне каждый этаж — вызванный метод. На верхнем случился пожар. Дежурный сначала **звонит** вниз по этажам: «кто умеет тушить такое?» Никто ещё не двигается. Нашли этаж — и тогда люди спускаются к нему, по дороге закрывая окна и двери (`finally`). Если звонок дошёл до земли и никто не ответил, здание закрывают.

```mermaid
flowchart TD
  T["throw"] --> S["проход 1: поиск<br/>catch подходит? when = true?"]
  S -->|нашли| U["проход 2: раскрутка<br/>finally по пути"]
  U --> C["catch"]
  S -->|не нашли| X["процесс завершён"]
```

## Два прохода

Вернёмся к [примеру из обзора](overview.ru.md):

1. `Inner` бросает исключение. Среда идёт по стеку: в `Inner` и `Outer` нет `catch`, в главном методе есть, с фильтром.
2. Фильтр `when` выполнен. Он вернул `true`.
3. Только теперь выполняются `finally` методов `Inner` и `Outer`.
4. Затем тело `catch`.

Поэтому фильтр — лучшее место для журнала: дамп, снятый в нём, покажет переменные места ошибки. И поэтому в фильтре нельзя полагаться, что `finally` уже всё закрыл.

## Не терять место ошибки

`app.cs`:

```csharp
Show("throw;      ", Keep);
Show("throw error;", Lose);

static void Keep() { try { Shop.Reserve(); } catch (Exception) { throw; } }
#pragma warning disable CA2200
static void Lose() { try { Shop.Reserve(); } catch (Exception error) { throw error; } }

static void Show(string title, Action action)
{
    try { action(); }
    catch (Exception error) { Console.WriteLine($"{title} the source is visible: {error.StackTrace!.Contains("Shop.Reserve")}"); }
}

static class Shop { public static void Reserve() => throw new InvalidOperationException("no tea"); }
```

```text
throw;       the source is visible: True
throw error; the source is visible: False
```

`throw;` передаёт исключение дальше с прежней трассой. `throw error;` начинает трассу заново с этой строки; компилятор об этом предупреждает (CA2200).

Хотите добавить смысл — заверните: `throw new OrderException("заказ 1042", error)`. Исходная ошибка останется в `InnerException`.

## Что в трассе

Трасса — список методов от места ошибки вверх. Номера строк берутся из файла `.pdb`: нет его — нет номеров. Некоторых методов в трассе может не быть: JIT [встроил](../04-jit/overview.ru.md) их в вызвавший. Это нормально.

## Что поймать нельзя

| Сбой | `catch` | `finally` |
|---|---|---|
| обычное исключение | да | да |
| переполнение стека | нет | нет |
| `Environment.FailFast` | нет | нет |
| обращение к чужой памяти | нет | нет |
| убийство процесса системой | нет | нет |

`app.cs`:

```csharp
#:property PublishAot=false
try { Console.WriteLine(Depth(1)); }
catch (Exception) { Console.WriteLine("this line is never printed"); }
finally { Console.WriteLine("and this one"); }

static int Depth(int level) => Depth(level + 1) + 1;
```

```bash
dotnet build app.cs -c Debug -o out > build.txt 2>&1
dotnet out/app.dll > log.txt 2>&1 || echo "the process failed"
cut -c1-90 log.txt | head -4
```

```text
the process failed
Stack overflow.
Repeated 24061 times:
--------------------------------
   at Program.<<Main>$>g__Depth|0_0(Int32)
```

Ни `catch`, ни `finally` не сработали. Зато среда напечатала повторяющийся метод — этого достаточно, чтобы найти бесконечную рекурсию.

## Когда использовать

| Способ сообщить о неудаче | Подходит | Не подходит |
|---|---|---|
| исключение | редкий сбой, нужно прервать всю работу | обычный исход |
| `bool TryX(out …)` | разбор, поиск | нужна причина |
| `null` | «не нашлось» | несколько причин |
| объект результата | проверка формы, известные отказы | сбой сети глубоко внутри |

В Go и Rust ошибка — возвращаемое значение ([сравнение](../../../golang/overview.ru.md)); в C# исключения — основной способ для непредвиденного.

## Попробуйте сами

<details>
<summary>Пусть фильтр вернёт `false`. Что напечатает первый пример?</summary>


Строку фильтра, затем сообщение о необработанном исключении. Сработают ли `finally` — не обещано: процесс завершается.


</details>

<details>
<summary>Поставьте `return` в `finally`. Что будет?</summary>


Ошибка компиляции CS0157: из `finally` уходить нельзя.


</details>

<details>
<summary>Бросьте исключение внутри `finally`. Какое увидит `catch`?</summary>


Новое; прежнее потеряно. Поэтому очистка не должна бросать.


</details>

## Ошибки новичка

- ❌ `catch (Exception) { }` → ✅ ловить то, что умеете исправить.
- ❌ `throw error;` → ✅ `throw;`.
- ❌ `int.Parse` в `try` для ввода пользователя → ✅ `TryParse`.
- ❌ Ловить `StackOverflowException` → ✅ ограничить глубину.
- ❌ Журнал на каждом уровне → ✅ один раз, где решают, что делать дальше.

## Итоги

- Сначала поиск и фильтры, потом `finally`, потом `catch`.
- `throw;` сохраняет трассу.
- Часть сбоев завершает процесс сразу.

**Дальше:** какими инструментами смотреть внутрь работающей программы — [модуль 10](../10-diagnostics-tools/overview.ru.md).

## Связанные материалы

- [Инструменты диагностики](../10-diagnostics-tools/overview.ru.md)
- [Устройство async](../08-async-internals/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)

## Источники

- [Exception-handling statements](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements)
- [Best practices for exceptions](https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions)
- [StackOverflowException](https://learn.microsoft.com/dotnet/api/system.stackoverflowexception)
