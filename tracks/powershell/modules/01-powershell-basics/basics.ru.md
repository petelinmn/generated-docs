---
title: "Основы PowerShell: базовая теория"
lang: ru
track: powershell
kind: module
doc: basics
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Основы PowerShell: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** командная строка · **Время:** ~3 ч

## О чём этот модуль

Администратор «Лавки чая» выполняет одни и те же действия руками: ищет файлы, смотрит переменные окружения. В `cmd` у каждой программы свои ключи и свой текстовый вывод.

К концу модуля читатель умеет находить нужную команду, читать справку и понимать, что за имя он ввёл.

## Модель

Набор инструментов с одинаковыми бирками: на каждом написано, что он делает и с чем.

```mermaid
flowchart LR
  V["verb: Get, Set, New, Remove"] --- N["noun: ChildItem, Content, Process"]
  N --> C["cmdlet: Get-ChildItem"]
  C --> O["objects"]
```

## Основные понятия

**Командлет** (cmdlet) — команда PowerShell вида `Глагол-Существительное`.

**Параметр** — `-Recurse`, `-Path`.

**Псевдоним** (alias) — короткое второе имя.

**Провайдер** — представляет хранилище как диск: файлы, переменные окружения.

**Модуль** — пакет команд.

**PowerShell** и **Windows PowerShell** — разные продукты: 7.x кроссплатформенный, 5.1 встроен в Windows.

## Подготовка

Нужен PowerShell 7 (`pwsh`). Примеры запускаются из файла: `pwsh -NoProfile -File ./имя.ps1`. Ключ `-NoProfile` отключает личные настройки, чтобы результат не зависел от машины. В выводах ниже папка примеров показана как `C:\shop`.

## Первые команды

```powershell
$PSVersionTable.PSEdition
Get-Command -Verb Get -Noun Child*, Content | Select-Object Name, CommandType | Format-Table -AutoSize
(Get-Alias ls, cd, cat -ErrorAction SilentlyContinue | ForEach-Object { "$($_.Name) -> $($_.Definition)" })
(Get-Command Get-ChildItem).Parameters.Keys | Where-Object { $_ -in 'Path', 'Recurse', 'Filter', 'File' }
Get-PSDrive | Where-Object Name -in 'Env', 'Variable', 'Function', 'Alias' | Select-Object Name, @{ n = 'Provider'; e = { $_.Provider.Name } } | Sort-Object Name | Format-Table -AutoSize
$env:SHOP = 'tea'
Get-Item Env:SHOP | ForEach-Object { "$($_.Name)=$($_.Value)" }
```

```text
Core

Name          CommandType
----          -----------
Get-ChildItem      Cmdlet
Get-Content        Cmdlet

ls -> Get-ChildItem
cd -> Set-Location
cat -> Get-Content
Path
Filter
Recurse
File

Name     Provider
----     --------
Alias    Alias
Env      Environment
Function Function
Variable Variable

SHOP=tea
```

Разбор:

- `Core` — это PowerShell 7; в 5.1 было бы `Desktop`.
- `Get-Command` находит команды по глаголу и существительному. Так ищут то, чего не помнят: `Get-Command *Process*`.
- `ls`, `cd`, `cat` — псевдонимы на Windows. Они принимают параметры командлетов, а не утилит Linux: `ls -la` не сработает.
- У команды можно спросить список параметров; справка с примерами — `Get-Help Get-ChildItem -Examples`.
- `Env:`, `Variable:`, `Function:`, `Alias:` — диски. К ним применяют те же `Get-ChildItem` и `Get-Item`, что и к файлам.

## Отличия от Windows PowerShell 5.1

Один и тот же файл:

```powershell
$PSVersionTable.PSEdition
$PSVersionTable.PSVersion.Major
[string][char]0x0447 | Set-Content tea51.txt
([IO.File]::ReadAllBytes("$PWD\tea51.txt") | ForEach-Object { $_.ToString('X2') }) -join ' '
[string][char]0x0447 | Out-File tea51b.txt
([IO.File]::ReadAllBytes("$PWD\tea51b.txt") | ForEach-Object { $_.ToString('X2') }) -join ' '
try { [scriptblock]::Create('$x ?? 1') | Out-Null; 'parsed' } catch { 'parse error' }
(Get-Command ConvertFrom-Json).Parameters.ContainsKey('AsHashtable')
(Get-Command ForEach-Object).Parameters.ContainsKey('Parallel')
(Get-Alias curl -ErrorAction SilentlyContinue).Definition
```

5.1:

```text
Desktop
5
F7 0D 0A
FF FE 47 04 0D 00 0A 00
parse error
False
False
Invoke-WebRequest
```

7.7:

```text
Core
7
D1 87 0D 0A
D1 87 0D 0A
parsed
True
True
```

По строкам: редакция, версия, байты буквы «ч» после `Set-Content` и после `Out-File`, разбор оператора `??`, наличие `ConvertFrom-Json -AsHashtable` и `ForEach-Object -Parallel`. Псевдоним `curl` есть только в 5.1 и указывает на `Invoke-WebRequest`.

Главная ловушка — кодировка: 5.1 пишет `Set-Content` в ANSI (один байт `F7`), а `Out-File` — в UTF-16 с меткой. PowerShell 7 в обоих случаях пишет UTF-8 без метки.

## Когда использовать

| Оболочка | Данные в конвейере | Где уместна |
|---|---|---|
| PowerShell | объекты | Windows, Azure, .NET, кроссплатформенные скрипты |
| [bash](../../../linux/overview.ru.md) | текст | Linux-серверы и контейнеры |
| `cmd` | текст | старые `.bat` |
| Python | объекты | сложная логика и библиотеки |

## Попробуйте сами

<details>
<summary>Выполните <code>Get-Command -Verb Stop</code>.</summary>

Список команд с глаголом Stop: <code>Stop-Process</code> и другие.

</details>

<details>
<summary>Выполните <code>Get-ChildItem Env: | Select-Object -First 3</code>.</summary>

Три переменные окружения как объекты с <code>Name</code> и <code>Value</code>.

</details>

<details>
<summary>Присвойте <code>$env:SHOP</code> и откройте новое окно.</summary>

Переменной там нет: изменение действует в текущем процессе и его потомках.

</details>

## Ошибки новичка

- ❌ Писать в скриптах псевдонимы.
- ❌ Считать `ls` утилитой Linux.
- ❌ Проверять скрипт только в 5.1 или только в 7.
- ❌ Считать политику выполнения защитой от злоумышленника.

## Итоги

- Команды называются «Глагол-Существительное».
- `Get-Command`, `Get-Help`, `Get-Member` заменяют запоминание.
- 5.1 и 7 отличаются, особенно кодировками.

**Дальше:** что именно течёт по конвейеру — [модуль 02](../02-pipeline-and-objects/overview.ru.md).

## Связанные материалы

- [Linux](../../../linux/overview.ru.md), [C#](../../../csharp/overview.ru.md)

## Источники

- [Discover PowerShell](https://learn.microsoft.com/powershell/scripting/discover-powershell)
- [about_Providers](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_providers)
- [Differences from Windows PowerShell 5.1](https://learn.microsoft.com/powershell/scripting/whats-new/differences-from-windows-powershell)
