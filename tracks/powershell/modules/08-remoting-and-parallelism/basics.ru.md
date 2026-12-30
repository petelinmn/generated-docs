---
title: "Удалённое управление и параллельность: базовая теория"
lang: ru
track: powershell
kind: module
doc: basics
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Удалённое управление и параллельность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-scripts-and-functions/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Нужно проверить двадцать серверов «Лавки чая». По очереди это минуты ожидания.

К концу модуля читатель запускает задачи параллельно и знает, чем отличается удалённое выполнение.

## Модель

Несколько касс вместо одной: очередь идёт быстрее, но касса не видит чужой бумажник.

```mermaid
flowchart LR
  M["main runspace"] -->|"$using:"| A["runspace 1"]
  M --> B["runspace 2"]
  A --> R["output"]
  B --> R
```

## Основные понятия

**Runspace** — отдельное окружение выполнения в процессе.

**`-ThrottleLimit`** — сколько задач одновременно (по умолчанию 5).

**Задание** (job) — фоновая работа, результат забирают `Receive-Job`.

**Remoting** — выполнение на другой машине через WSMan или SSH.

## Подготовка

Нужен PowerShell 7. Примеры запускаются из файла: `pwsh -NoProfile -File ./имя.ps1`; в выводах папка примеров показана как `C:\shop`.

## Параллельный перебор, задания, splatting

```powershell
$prefix = 'order'
'--- sequential vs parallel (3 tasks of 1 s):'
$s = Measure-Command { 1..3 | ForEach-Object { Start-Sleep 1 } }
$p = Measure-Command { 1..3 | ForEach-Object -Parallel { Start-Sleep 1 } }
"sequential about $([math]::Round($s.TotalSeconds)) s, parallel about $([math]::Round($p.TotalSeconds)) s"
'--- variables need $using:'
1..2 | ForEach-Object -Parallel { "[$prefix] $_" } | Sort-Object
1..2 | ForEach-Object -Parallel { "[$using:prefix] $_" } | Sort-Object
'--- shared state:'
$bag = [System.Collections.Concurrent.ConcurrentDictionary[int, int]]::new()
1..50 | ForEach-Object -Parallel { $d = $using:bag; $d[$_] = $_ * 2 } -ThrottleLimit 8
$bag.Count
'--- jobs:'
$job = Start-ThreadJob { param($n) $n * 10 } -ArgumentList 4
$job | Wait-Job | Receive-Job
$job.State
$job | Remove-Job
'--- splatting:'
$params = @{ Path = '.'; Filter = '*.psm1'; Recurse = $true }
Get-ChildItem @params | ForEach-Object Name
```

```text
--- sequential vs parallel (3 tasks of 1 s):
sequential about 3 s, parallel about 1 s
--- variables need $using:
[] 1
[] 2
[order] 1
[order] 2
--- shared state:
50
--- jobs:
40
Completed
--- splatting:
ShopTools.psm1
```

Разбор:

- Три паузы по секунде: по очереди около 3 с, параллельно около 1 с.
- Внутри `-Parallel` переменной `$prefix` нет: вывелись пустые скобки. С `$using:prefix` значение передано.
- 50 задач записали в один `ConcurrentDictionary`; обычная хеш-таблица при одновременной записи небезопасна.
- `Start-ThreadJob` запустил фоновую задачу; результат получен после `Wait-Job`.
- Splatting передал параметры таблицей.

Порядок вывода параллельных задач не гарантирован, поэтому в примере он отсортирован.

## Другие машины

```powershell
# over SSH, PowerShell 7
Invoke-Command -HostName web01 -UserName deploy -ScriptBlock { Get-Process pwsh }

$session = New-PSSession -HostName web01 -UserName deploy
Invoke-Command -Session $session -ScriptBlock { param($n) "hello $n" } -ArgumentList 'tea'
Remove-PSSession $session
```

> ⚠️ Проверить: удалённое выполнение здесь не запускалось: ему нужны настроенные SSH или WinRM.

## Когда использовать

| Средство | Когда |
|---|---|
| обычный цикл | быстрые операции |
| `ForEach-Object -Parallel` | много независимых ожиданий |
| `Start-ThreadJob` | фоновая задача в том же процессе |
| `Start-Job` | нужна изоляция отдельным процессом |
| `Invoke-Command` | работа на других машинах |
| Ansible и подобные | управление конфигурацией парка |

## Попробуйте сами

<details>
<summary>Поставьте <code>-ThrottleLimit 1</code> в замере.</summary>

Около 3 с: задачи идут по одной.

</details>

<details>
<summary>Увеличивайте в параллельном блоке обычную переменную <code>$using:n</code>.</summary>

Ошибка разбора: переменную <code>$using:</code> нельзя присваивать.

</details>

<details>
<summary>Уберите <code>Sort-Object</code> и запустите несколько раз.</summary>

Порядок строк может меняться.

</details>

## Ошибки новичка

- ❌ Параллелить быстрые операции.
- ❌ Забыть `$using:`.
- ❌ Писать в общую хеш-таблицу из потоков.
- ❌ Не закрывать сеансы и задания.

## Итоги

- Параллельность для ожидания.
- Переменные — явно, состояние — потокобезопасно.
- Удалённые объекты — копии без методов.

**Дальше:** как не навредить и не раскрыть секреты — [модуль 09](../09-security/overview.ru.md).

## Связанные материалы

- [Linux](../../../linux/overview.ru.md), [операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [ForEach-Object -Parallel](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/foreach-object)
- [about_Jobs](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_jobs)
- [Remoting over SSH](https://learn.microsoft.com/powershell/scripting/security/remoting/ssh-remoting-in-powershell)
