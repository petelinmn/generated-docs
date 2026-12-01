---
title: "sqlcmd: экспертная теория"
lang: ru
track: mssql
kind: library
doc: expert
slug: sqlcmd
part: 1
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# sqlcmd: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Варианты и подвохи

- В Go-варианте `-I` игнорируется: quoted identifiers всегда включены.
- Без `-I` в ODBC-варианте операции с фильтрованными индексами и вычисляемыми столбцами могут падать из-за `QUOTED_IDENTIFIER OFF`.
- `GO` — команда клиента, а не T-SQL.
- Без `-C` и доверенного сертификата подключение 18-й версии не устанавливается.
- Заголовки и разделители не делают вывод надёжным CSV: значения не экранируются.

## Компромиссы

| Инструмент | Когда |
|---|---|
| `sqlcmd` | скрипты, контейнеры, CI |
| [SSMS](../ssms/overview.ru.md) | администрирование и планы |
| инструмент миграций | версионированные изменения |

## Вопросы с собеседований

**1. Что делает `GO`?**

<details><summary>Ответ</summary>

Отправляет пакет; это команда клиента.

</details>

**2. Зачем `-b`?**

<details><summary>Ответ</summary>

Остановка и ненулевой код при ошибке.

</details>

**3. Как передать переменную?**

<details><summary>Ответ</summary>

`-v name=value` и `$(name)`.

</details>

**4. Безопасно ли это для пользовательского ввода?**

<details><summary>Ответ</summary>

Нет, это подстановка текста.

</details>

**5. Как не показывать пароль в списке процессов?**

<details><summary>Ответ</summary>

Переменная `SQLCMDPASSWORD` или запрос ввода.

</details>

**6. Что такое `-C`?**

<details><summary>Ответ</summary>

Доверие сертификату без проверки.

</details>

**7. Что даёт `-I`?**

<details><summary>Ответ</summary>

`QUOTED_IDENTIFIER ON`.

</details>

**8. Подвох: код возврата без `-b` после ошибки?**

<details><summary>Ответ</summary>

Может быть 0.

</details>

**9. Как выполнить файл?**

<details><summary>Ответ</summary>

`-i`.

</details>

**10. Годится ли вывод как CSV?**

<details><summary>Ответ</summary>

Только для простых значений.

</details>

## Шпаргалка

- `-b` в автоматизации.
- `-I` в ODBC-варианте.
- Пароль — через окружение.

## Источники

- [sqlcmd utility](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility)

## Связанные материалы

- [Эксплуатация](../../modules/14-operations/overview.ru.md)
