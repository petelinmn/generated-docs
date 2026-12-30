---
title: "Язык: базовая теория"
lang: ru
track: powershell
kind: module
doc: basics
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Язык: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-pipeline-and-objects/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Скрипт склада «Лавки чая» сложил «5» и 1 и получил «51», а в другой раз — 6. Оба результата верны по правилам языка.

К концу модуля читатель предсказывает такие случаи.

## Модель

Переводчик, который всегда переводит на язык собеседника слева.

```mermaid
flowchart LR
  L["left operand"] --> T{"its type"}
  T -->|string| S["right is converted to string: concatenation"]
  T -->|number| N["right is converted to number: addition"]
```

## Основные понятия

**Интерполяция** — подстановка значений в строку; выражение пишут в `$( )`.

**Хеш-таблица** — `@{ ключ = значение }`.

**Массив** — `@( )`, фиксированного размера.

**Тернарный оператор** `? :` и **объединение с null** `??` — есть в 7.

## Подготовка

Нужен PowerShell 7 (`pwsh`). Примеры запускаются из файла: `pwsh -NoProfile -File ./имя.ps1`. Ключ `-NoProfile` отключает личные настройки, чтобы результат не зависел от машины. В выводах ниже папка примеров показана как `C:\shop`.

## Строки, типы, коллекции

```powershell
$name = 'Sencha'
"Item: $name, length $($name.Length)"
'Item: $name'
$n = '5'
$n + 1
1 + $n
$n.GetType().Name
$list = @()
$list.GetType().Name
$one = @('a') | Where-Object { $true }
$one.GetType().Name
@(@('a') | Where-Object { $true }).GetType().Name
$stock = @{ Sencha = 12; Assam = 0 }
foreach ($key in $stock.Keys | Sort-Object) {
    $state = $stock[$key] -gt 0 ? 'in stock' : 'sold out'
    "$key is $state"
}
'abc' -eq 'ABC'
'abc' -ceq 'ABC'
(1, 2, 3, 4) -gt 2
$null -eq $missing
switch -Wildcard ('Sencha') { 'Sen*' { 'japanese' } '*a' { 'ends with a' } default { 'other' } }
$x = $undefined ?? 'fallback'
$x
```

```text
Item: Sencha, length 6
Item: $name
51
6
String
Object[]
String
Object[]
Assam is sold out
Sencha is in stock
True
False
3
4
True
japanese
ends with a
fallback
```

Разбор по порядку вывода:

- `"…$($name.Length)"` вычислил выражение; в одинарных кавычках текст остался как есть.
- `'5' + 1` дало строку `51`, а `1 + '5'` — число 6: решает левый операнд.
- `@()` — `Object[]`. Конвейер с одним результатом вернул строку, а не массив; обёртка `@( )` гарантирует массив.
- Тернарный оператор выбрал текст по остатку.
- `-eq` не различает регистр, `-ceq` различает.
- Сравнение массива с числом не даёт `True`/`False`, а отбирает элементы: 3 и 4.
- `$null` пишут слева.
- `switch -Wildcard` выполнил все подходящие ветки; `default` не сработал.
- `??` подставил запасное значение вместо отсутствующего.

## Циклы

```powershell
$stock = [ordered]@{ Sencha = 12; Assam = 0; Oolong = 3 }

foreach ($name in $stock.Keys) { "foreach: $name $($stock[$name])" }

for ($i = 1; $i -le 3; $i++) { "for: $i" }

$n = 3
while ($n -gt 0) { "while: $n"; $n-- }

do { "do: runs at least once" } while ($false)

foreach ($name in $stock.Keys) {
    if ($stock[$name] -eq 0) { continue }
    if ($stock[$name] -lt 5) { "first low stock: $name"; break }
}
```

```text
foreach: Sencha 12
foreach: Assam 0
foreach: Oolong 3
for: 1
for: 2
for: 3
while: 3
while: 2
while: 1
do: runs at least once
first low stock: Oolong
```

`foreach` обходит коллекцию, `for` считает, `while` проверяет условие до тела, `do … while` — после, поэтому тело выполняется хотя бы раз. `continue` пропустил Assam с нулевым остатком, `break` остановил цикл на первом найденном.

## Когда использовать

| Коллекция | Когда |
|---|---|
| массив | небольшой неизменяемый набор |
| `List<T>` | много добавлений |
| хеш-таблица | поиск по ключу |
| `[ordered]@{}` | важен порядок ключей |
| `[pscustomobject]` | запись с полями |

## Попробуйте сами

<details>
<summary>Что даст <code>"$name.Length"</code> без скобок?</summary>

<code>Sencha.Length</code>: подставляется только переменная.

</details>

<details>
<summary>Выполните <code>@(1,2) * 2</code>.</summary>

<code>1 2 1 2</code>: массив повторяется, а не умножается поэлементно.

</details>

<details>
<summary>Выполните <code>[int]'2.6'</code> и <code>[int]2.5</code>.</summary>

3 и 2: округление к ближайшему, половины — к чётному.

</details>

## Ошибки новичка

- ❌ `=` вместо `-eq` в условии.
- ❌ `>` как «больше»: это перенаправление в файл.
- ❌ `$x -eq $null` для массивов.
- ❌ Ждать массив от конвейера с одним результатом.

## Итоги

- Левый операнд задаёт тип.
- Сравнения — `-eq`, `-gt`, по умолчанию без регистра.
- `@( )` защищает от разворачивания.

**Дальше:** как оформить код в функции — [модуль 04](../04-scripts-and-functions/overview.ru.md).

## Связанные материалы

- [Python](../../../python/overview.ru.md)

## Источники

- [about_Quoting_Rules](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_quoting_rules)
- [about_Comparison_Operators](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_comparison_operators)
- [about_Type_Conversion](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_type_conversion)
