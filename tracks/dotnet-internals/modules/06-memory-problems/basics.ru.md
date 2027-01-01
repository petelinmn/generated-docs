---
title: "06 · Проблемы с памятью: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 06 · Проблемы с памятью: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сборщик мусора](../05-gc/overview.ru.md), [события в C#](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Сервис заказов раз в двое суток перезапускают: память доходит до предела. Сборщик работает, `new` никто не забыл «освободить». Что же копится? После модуля читатель умеет:

- назвать обычные причины утечек и исправить их;
- отличить утечку от нормальной работы;
- снять снимок кучи и найти, кто держит объекты.

## Модель: гардероб с номерками

Гардеробщик отдаёт место, когда номерок сдан. Если посетитель ушёл домой с номерком в кармане, пальто висит. Гардеробщик не виноват: номерок есть — значит, пальто нужно. Искать надо не пальто, а карман с номерком.

Номерок — это ссылка. Самые забывчивые карманы живут долго: статические поля, службы на всё время работы, события.

```mermaid
flowchart LR
  R["статическое поле<br/>или служба"] --> E["событие Changed"]
  E --> D["список делегатов"]
  D --> P["закрытая страница"]
  P --> B["картинка 50 КБ"]
```

## Причина первая: события

Разберём [пример из обзора](overview.ru.md). `prices.Changed += Refresh` записывает в список события делегат, а в делегате — ссылка на страницу. Направление неожиданное: **издатель держит подписчика**. Живёт издатель долго — живут и все подписчики.

Исправление — отписка в `Dispose`. Лямбду отписать нельзя, если не сохранить её в поле: `-= () => …` создаёт новый делегат.

Если издатель и подписчик умирают вместе (кнопка и её окно), отписка не нужна.

## Причина вторая: кэш без предела

Это сервис, у которого ключ кэша никогда не повторяется:

`app.cs`:

```csharp
#:property PublishAot=false
var cache = new Dictionary<string, Order>();
for (var i = 0; i < 200_000; i++)
    cache[$"order-{i}-{DateTime.UtcNow.Ticks}"] = new Order(i, new byte[100]);      // the key never repeats
Console.WriteLine($"ready {Environment.ProcessId}");
Thread.Sleep(TimeSpan.FromSeconds(60));
GC.KeepAlive(cache);

record Order(int Number, byte[] Data);
```

Такой словарь — не кэш, а склад. Ограничение ставят по числу, размеру или времени: `MemoryCache` с `SizeLimit` и сроком жизни.

## Причина третья: забытая регистрация

Отмена запроса, таймер, подписка на поток событий — всё это регистрации у того, кто живёт дольше.

`app.cs`:

```csharp
using var stop = new CancellationTokenSource();
Console.WriteLine($"before: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) Handle(stop.Token, dispose: false);
Console.WriteLine($"without Dispose: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) Handle(stop.Token, dispose: true);
Console.WriteLine($"with Dispose: {Megabytes()} MB");

static void Handle(CancellationToken stop, bool dispose)
{
    var buffer = new byte[50_000];
    CancellationTokenRegistration registration = stop.Register(() => buffer[0] = 0);
    if (dispose) registration.Dispose();
}
static long Megabytes() => GC.GetTotalMemory(true) / 1024 / 1024;
```

```text
before: 0 MB
without Dispose: 47 MB
with Dispose: 47 MB
```

`using` для `CancellationTokenRegistration`, `Timer`, `IDisposable` от `Subscribe` решает вопрос.

## Ищем виновника

Запустим программу с плохим кэшем. Она печатает номер процесса и ждёт.

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll > log.txt 2>&1 & echo $! > job.txt
sleep 4 && cat log.txt
```

```text
ready 7216
```

**Шаг 1. Снимок кучи.** `dotnet-gcdump` просит среду сделать полную сборку и записать, каких объектов сколько. Инструменты ставятся командой `dotnet tool install -g dotnet-gcdump` (и `dotnet-dump`).

```bash
pid=$(grep -oE '[0-9]+' log.txt)
dotnet-gcdump collect -p $pid -o heap.gcdump > gcdump.txt
dotnet-gcdump report heap.gcdump | head -7
```

```text
     57,123,244  GC Heap bytes
        603,626  GC Heap objects

   Object Bytes     Count  Type
      7,786,800         1  Entry<System.String,Order>[] (Bytes > 1M)  [System.Private.CoreLib.dll]
      1,297,820         1  System.Int32[] (Bytes > 1M)  [System.Private.CoreLib.dll]
         22,088         1  Entry<System.Int32,System.Diagnostics.Tracing.EventSource+EventMetadata>[] (Bytes > 10K)  [System.Private.CoreLib.dll]
```

Больше всего места занимает массив записей словаря — первая подсказка.

**Шаг 2. Сколько чего.** Дамп — копия памяти процесса, её можно изучать без самого процесса.

```bash
pid=$(grep -oE '[0-9]+' log.txt)
dotnet-dump collect -p $pid --type Heap -o app.dmp > dump.txt
dotnet-dump analyze app.dmp -c "dumpheap -stat -type Order" -c exit | tail -5
```

```text
          MT   Count TotalSize Class Name
7ffb7092d100       1        80 System.Collections.Generic.Dictionary<System.String, Order>
7ffb7092cf70 200,000 6,400,000 Order
7ffb70954390       1 7,786,800 System.Collections.Generic.Dictionary<System.String, Order>+Entry[]
Total 200,002 objects, 14,186,880 bytes
```

200 000 заказов. Столько же должно быть? Нет: сейчас ни один запрос не выполняется.

**Шаг 3. Кто держит.** Берём адрес любого заказа и спрашиваем путь от корня.

```bash
address=$(dotnet-dump analyze app.dmp -c "dumpheap -type Order -short" -c exit | grep -oE '^[0-9a-f]{12,16}' | sed -n 100p)
dotnet-dump analyze app.dmp -c "gcroot $address" -c exit | tail -9
kill $(cat job.txt)
```

```text
Thread bafc:
    8322f7ddf0 7ffb7077440d Program.<Main>$(System.String[])
        rdi:
          -> 021a54895848     System.Collections.Generic.Dictionary<System.String, Order>
          -> 021a5538fb68     System.Collections.Generic.Dictionary<System.String, Order>+Entry[]
          -> 021a54408150     Order

Found 1 unique roots.
```

Читаем снизу вверх: заказ ← массив записей ← словарь ← переменная в `Main`. Карман с номерком найден.

> ⚠️ Дамп содержит данные из памяти: пароли, заказы, адреса. Храните его как секрет. Снятие дампа останавливает процесс на секунды.

## Утечка или нет

Смотрите на кучу **после полной сборки**: если нижняя точка «пилы» поднимается час за часом, это утечка. Если стоит на месте — норма, сколько бы ни показывал диспетчер задач.

## Когда использовать

| Инструмент | Что даёт | Когда |
|---|---|---|
| `dotnet-counters` | размер кучи во времени | понять, растёт ли |
| `dotnet-gcdump` | типы и количество, файл маленький | первый снимок; сравнить два |
| `dotnet-dump` | всё содержимое, `gcroot` | найти, кто держит |
| Visual Studio, dotMemory | то же с графом | на машине разработчика |

**Не подходит:** дамп в рабочей системе под нагрузкой без предупреждения.

## Попробуйте сами

<details>
<summary>Сделайте `PriceList` локальной переменной, которая после цикла больше не используется. Останутся ли страницы?</summary>


Нет: издатель недостижим, вместе с ним и весь список.


</details>

<details>
<summary>Замените ключ на `$"order-{i % 100}"`. Сколько останется заказов?</summary>


Сто: новые значения вытесняют старые.


</details>

## Ошибки новичка

- ❌ Считать утечкой большую память процесса → ✅ сравнить кучу после полных сборок.
- ❌ Отписывать лямбду `-= x => …` → ✅ метод или поле с делегатом.
- ❌ `static List<T>` «для истории» → ✅ ограниченная очередь.
- ❌ Лечить перезапуском → ✅ снимок до перезапуска: после него улики исчезнут.

## Итоги

- Утечка — лишняя ссылка от того, кто живёт дольше.
- События, кэши и регистрации проверяют первыми.
- Снимок говорит «что», `gcroot` — «кто держит».
- Утечку видно по куче после полной сборки.

**Дальше:** ответы бывают медленными и без нехватки памяти: программе не хватает потоков — [модуль 07](../07-threads-and-thread-pool/overview.ru.md).

## Связанные материалы

- [Сборщик мусора](../05-gc/overview.ru.md)
- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Делегаты и события](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Debug a memory leak](https://learn.microsoft.com/dotnet/core/diagnostics/debug-memory-leak)
- [dotnet-gcdump](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-gcdump)
- [dotnet-dump](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-dump)
