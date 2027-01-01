---
title: "12 · Разбор инцидентов: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 12-investigations
part: 3
tags: [dotnet, clr, diagnostics, performance, incident-response]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 12 · Разбор инцидентов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [инструменты диагностики](../10-diagnostics-tools/overview.ru.md), [проблемы с памятью](../06-memory-problems/overview.ru.md), [пул потоков](../07-threads-and-thread-pool/overview.ru.md) · **Время:** ~60 мин

## О чём этот модуль

Пятница, вечер, «магазин не работает». Инструменты из [модуля 10](../10-diagnostics-tools/overview.ru.md) знакомы, но с какого начать? После модуля читатель умеет:

- по трём счётчикам определить вид беды;
- дойти от него до строки кода;
- не уничтожить улики.

## Модель: следователь

Следователь не хватает первого прохожего. Он огораживает место (не перезапускать, пока не собраны улики), осматривает (счётчики), сужает круг (трасса, стеки, снимки), проверяет версию (воспроизвести) и только потом обвиняет строку кода.

```mermaid
flowchart TD
  A["жалоба"] --> B{"процессор занят?"}
  B -->|да| C["трасса: какой метод"]
  B -->|нет| D{"память растёт?"}
  D -->|да| E["два снимка: что прибавилось"]
  D -->|нет| F{"очередь пула растёт?"}
  F -->|да| G["стеки: где стоят потоки"]
  F -->|нет| H["соседи: база, сеть"]
```

Команды ниже работают с [программой из обзора](overview.ru.md).

## Случай 1: процессор занят

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll cpu > cpu.txt 2>&1 & echo $! > job.txt
sleep 2; pid=$(grep -oE '[0-9]+' cpu.txt)
dotnet-counters collect -p $pid --counters System.Runtime --duration 00:00:03 --format csv -o cpu.csv > log.txt
grep -E 'cpu.time.*user|cpu.count' cpu.csv | tail -2 | cut -d, -f3-
dotnet-trace collect -p $pid --duration 00:00:03 -o cpu.nettrace > log.txt
dotnet-trace report cpu.nettrace topN -n 3 | cut -c1-100
kill $(cat job.txt)
```

```text
dotnet.process.cpu.time (s / 1 sec)[cpu.mode=user],Rate,1.03125
dotnet.process.cpu.count ({cpu}),Metric,20
Top 3 Functions (Exclusive)                                                  Inclusive           Exc
1. WaitHandle.WaitForMultipleObjectsIgnoringSyncContext(int*,int32,bool,i    50%                 50%
2. SpanHelpers.NonPackedIndexOfValueType(!!0&,!!0,int32)                     40.06%              40.
3. SpanHelpers.MemmoveNative(unsigned int8&,unsigned int8&,unsigned int)     6.13%               6.1
```

1. **Счётчик.** Один процессор занят полностью, хотя на машине их больше: работает один поток.
2. **Трасса.** Первая строка — ожидание, её пропускаем. Вторая — поиск значения в массиве чисел, внутренний метод среды.
3. **Кто его вызвал?** Поиск по списку — это `List.Contains`. В коде он один: `used.Contains(i)` внутри цикла.
4. **Причина.** Для каждого заказа просматривается весь список: 3000 заказов — миллионы сравнений.
5. **Исправление.** `HashSet<int>`: поиск за одно действие.

Урок: горячим часто оказывается метод библиотеки. Виноват тот, кто его вызывает.

## Случай 2: память растёт

```bash
dotnet out/app.dll memory > memory.txt 2>&1 & echo $! > job.txt
sleep 2; pid=$(grep -oE '[0-9]+' memory.txt)
dotnet-gcdump collect -p $pid -o first.gcdump > log.txt
sleep 4
dotnet-gcdump collect -p $pid -o second.gcdump > log.txt
for n in first second; do echo "$n:"; dotnet-gcdump report $n.gcdump | grep -E 'GC Heap bytes|  Session  '; done
kill $(cat job.txt)
```

```text
first:
     21,135,440  GC Heap bytes
             40    10,050  Session  [app.dll]
second:
     59,759,590  GC Heap bytes
             40    28,700  Session  [app.dll]
```

1. **Два снимка** с нагрузкой между ними. Один ничего не доказывает: большой кэш — не утечка.
2. **Что прибавилось?** Объектов `Session` стало втрое больше, и куча выросла во столько же.
3. **Кто держит?** Дамп и `gcroot` ([модуль 06](../06-memory-problems/overview.ru.md)) покажут статический список `Sessions`.
4. **Причина.** В список добавляют при входе и никогда не удаляют.
5. **Исправление.** Кэш со сроком жизни и пределом размера.

## Случай 3: не отвечает

```bash
dotnet out/app.dll hang > hang.txt 2>&1 & echo $! > job.txt
sleep 5; pid=$(grep -oE '[0-9]+' hang.txt)
dotnet-counters collect -p $pid --counters System.Runtime --duration 00:00:03 --format csv -o hang.csv > log.txt
grep -E 'thread_pool' hang.csv | tail -3 | cut -d, -f3-
dotnet-stack report -p $pid > stacks.txt
echo "threads in Hang.Rate: $(grep -c 'Hang.Rate' stacks.txt)"
grep -m1 -B6 'Hang.Rate' stacks.txt | sed 's/^ *//' | cut -c1-90
kill $(cat job.txt)
```

```text
dotnet.thread_pool.queue.length ({work_item}),Metric,78
dotnet.thread_pool.work_item.count ({work_item} / 1 sec),Rate,23
dotnet.thread_pool.thread.count ({thread}),Metric,118
threads in Hang.Rate: 24
Thread (0x35B8):
[Native Frames]
System.Private.CoreLib!System.Threading.Condition.Wait(int32,class System.Object)
System.Private.CoreLib!System.Threading.Tasks.Task.InternalWaitCore(int32,value class Syst
System.Private.CoreLib!System.Threading.Tasks.Task.InternalWait(int32,value class System.T
System.Private.CoreLib!System.Threading.Tasks.Task`1[System.Int32].get_Result()
app!Hang.Rate()
```

1. **Счётчики.** Процессор свободен, но очередь пула растёт, и потоков всё больше. Это [голодание](../07-threads-and-thread-pool/overview.ru.md).
2. **Стеки.** Потоки стоят в одном методе: `Hang.Rate` читает `Result` и ждёт. Отчёт застаёт не все потоки сразу, но одинаковых стеков уже достаточно.
3. **Причина.** Блокирующее ожидание async-метода: поток занят пять секунд ради ничего.
4. **Исправление.** `await` по всей цепочке вызовов.

Снизу вверх стек читается как рассказ: `Rate` → `Result` → ожидание.

## Порядок действий

| Шаг | Вопрос | Результат |
|---|---|---|
| 1. Описать | что медленно, с какого времени, у всех ли | одна фраза |
| 2. Спасти | можно ли убрать сервер из-под нагрузки | покупатели не страдают |
| 3. Собрать | счётчики, стеки, дамп | файлы сохранены |
| 4. Перезапустить | | сервис работает |
| 5. Найти | догадка → проверка | строка кода |
| 6. Доказать | тот же счётчик после исправления | число |
| 7. Предупредить | почему не заметили раньше | оповещение, тест |

## Когда использовать

**Подходит:** беда внутри процесса .NET.

**Не подходит:** медленная база ([план запроса](../../../postgresql/overview.ru.md)), сеть, нехватка ресурсов у контейнера — счётчики процесса покажут, что он просто ждёт.

| Подход | Когда |
|---|---|
| порядок от счётчиков | почти всегда |
| «что изменилось вчера?» | беда началась после выпуска: сначала откат |
| воспроизвести у себя | есть точные данные запроса |
| угадать и исправить | никогда |

## Попробуйте сами

<details>
<summary>Замените список на `HashSet<int>` в `Cpu.Discount`. Упадёт ли загрузка процессора?</summary>


Нет: цикл всё так же крутится без остановки, но за секунду сделает намного больше расчётов. Загрузка — не мера скорости; нужен счётчик работы.


</details>

<details>
<summary>Замените `Load().Result` на `await Load()`. Что станет с потоками?</summary>


Их останется несколько: ожидание не занимает поток. Запросы всё равно длятся пять секунд.


</details>

## Ошибки новичка

- ❌ Перезапустить сразу → ✅ минута на стеки и дамп.
- ❌ Исправить три места разом → ✅ по одному, иначе неизвестно, что помогло.
- ❌ «Добавим серверов» → ✅ утечку это только отложит.
- ❌ Искать виновного → ✅ искать причину.

## Итоги

- Три вопроса: процессор, память, очередь.
- Утечку доказывают два снимка, голодание — стеки.
- Улики собирают до перезапуска, исправление доказывают числом.

Это последний модуль трека. Дальше полезны [наблюдаемость](../../../observability/overview.ru.md), чтобы узнавать о беде раньше покупателей, и [устройство компилятора Roslyn](../../../roslyn/overview.ru.md).

## Связанные материалы

- [Инструменты диагностики](../10-diagnostics-tools/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Debug high CPU usage](https://learn.microsoft.com/dotnet/core/diagnostics/debug-highcpu)
- [Debug a memory leak](https://learn.microsoft.com/dotnet/core/diagnostics/debug-memory-leak)
- [Debug ThreadPool starvation](https://learn.microsoft.com/dotnet/core/diagnostics/debug-threadpool-starvation)
