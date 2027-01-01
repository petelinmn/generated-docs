---
title: "Упражнения: 11 · Перехватчики и скрипты"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 11 · Перехватчики и скрипты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Хранилище формул

**Задача:** напишите класс, который выполняет формулу по тексту, но компилирует каждый текст один раз, даже при одновременных вызовах.

<details>
<summary>Подсказка</summary>

`ConcurrentDictionary` может вызвать фабрику дважды; `Lazy<T>` — нет.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using System.Collections.Concurrent;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

var rules = new RuleCache();
decimal sum = 0;
for (int i = 1; i <= 1000; i++) sum += await rules.Run(i % 2 == 0 ? "Total * 0.1m" : "Items * 5", new Order(i, 2));
Console.WriteLine($"{sum}, compiled: {rules.Compiled}");

public record Order(decimal Total, int Items);

class RuleCache
{
    private readonly ConcurrentDictionary<string, Lazy<ScriptRunner<decimal>>> cache = new();
    public int Compiled;

    public Task<decimal> Run(string rule, Order order) => cache.GetOrAdd(rule, text => new(() =>
    {
        Interlocked.Increment(ref Compiled);
        return CSharpScript.Create<decimal>(text, ScriptOptions.Default.AddReferences(typeof(Order).Assembly), typeof(Order)).CreateDelegate();
    })).Value(order);
}
```

```text
30050.0, compiled: 2
```

В настоящей системе словарь ограничивают по размеру: сборки старых формул всё равно останутся в памяти, поэтому тексты не должны меняться на каждый запрос.

</details>

## 2. Скрипт, генератор или настройки

**Задача:** выберите средство: а) процент скидки по дням недели; б) правила доставки, которые пишет аналитик раз в неделю; в) формула в таблице покупателя; г) быстрый `Parse` для констант.

<details>
<summary>Подсказка</summary>

Кто пишет? Как часто? Насколько ему доверяют?

</details>

<details>
<summary>Решение</summary>

- а) таблица в настройках;
- б) Scripting API с проверкой при сохранении и журналом изменений;
- в) вычислитель выражений или белый список узлов;
- г) перехватчик, если вызовы уже написаны; проще — обычная константа.

</details>

## 3. Изоляция

**Задача:** учебный сайт запускает код учеников. Опишите устройство.

<details>
<summary>Подсказка</summary>

Что будет при `while (true)`, чтении файлов, выделении 10 ГБ?

</details>

<details>
<summary>Решение</summary>

1. Веб-сервер не компилирует, а ставит задание в очередь.
2. Исполнитель — одноразовый контейнер: без сети, с файловой системой только для чтения, непривилегированный пользователь.
3. Ограничения памяти, процессора, числа процессов и общего времени; по истечении контейнер уничтожается.
4. Вывод ограничен по длине.
5. Контейнер не переиспользуют для другого ученика.

</details>
