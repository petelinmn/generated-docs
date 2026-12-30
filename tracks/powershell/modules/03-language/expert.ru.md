---
title: "Язык: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Язык: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Числа и деньги

Дробный литерал — `double`, суффикс `d` — `decimal`. Преобразование в `decimal` из `double` и из переменной со строкой в проверенной версии сохранило двоичный хвост:

```text
$s = '3.9'
[decimal]$s                        -> 3.8999999999999999111821580300
[decimal]::Parse('3.9', [cultureinfo]::InvariantCulture)  -> 3.9
3.9d                               -> 3.9
(0.1 + 0.2) -eq 0.3                -> False
(0.1d + 0.2d) -eq 0.3d             -> True
```

> ⚠️ Проверить: причина поведения `[decimal]` не разбиралась; наблюдалось в PowerShell 7.7.1. Для денег берите `d` или `Parse`.

## Подвохи

- Порядок ключей хеш-таблицы не гарантирован.
- `if (@(0))` — ложь, `if (@(0,0))` — истина.
- `"False"` как строка — истина.
- `$matches` перезаписывается каждым удачным `-match`.

## Компромиссы

Удобство приведения против неожиданностей.

## Code review

Плохо:

```powershell
if ($items.Count > 0) { $total = $price * 0.9 }
```

Замечания: `>` пишет в файл «0»; деньги считаются в `double`.

Лучше: `if ($items.Count -gt 0) { $total = $price * 0.9d }`.

## Чек-лист code review

- `-gt`/`-eq`, а не символы?
- Деньги — `decimal`?
- Обёрнуты ли результаты в `@( )`, где нужен массив?

## Вопросы с собеседований

**1. Какие кавычки подставляют?**

<details><summary>Ответ</summary>

Двойные.

</details>

**2. `'5'+1`?**

<details><summary>Ответ</summary>

`51`.

</details>

**3. Регистр в `-eq`?**

<details><summary>Ответ</summary>

Не учитывается.

</details>

**4. `(1,2,3) -eq 2`?**

<details><summary>Ответ</summary>

Элемент 2.

</details>

**5. Почему `$null` слева?**

<details><summary>Ответ</summary>

Справа массив отфильтровал бы.

</details>

**6. `?? ` есть в 5.1?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Размер массива меняется?**

<details><summary>Ответ</summary>

Нет, создаётся новый.

</details>

**8. Что такое splatting?**

<details><summary>Ответ</summary>

Параметры из таблицы.

</details>

**9. `-like` против `-match`?**

<details><summary>Ответ</summary>

Шаблон против regex.

</details>

**10. Как хранить деньги?**

<details><summary>Ответ</summary>

`decimal`.

</details>

## Шпаргалка

- `-eq` `-ne` `-gt` `-lt` `-like` `-match` `-contains`.

## Связанные материалы

- [C#](../../../csharp/overview.ru.md)

## Источники

- [about_Arrays](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_arrays)
- [about_Hash_Tables](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_hash_tables)
