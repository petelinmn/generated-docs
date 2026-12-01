---
title: "SSMS: базовая теория"
lang: ru
track: mssql
kind: library
doc: basics
slug: ssms
part: 1
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# SSMS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

SQL Server Management Studio — графическая среда для работы с SQL Server. Текущая крупная версия — SSMS 22; она работает с SQL Server 2014 и новее.

> Этот материал основан на документации: действия в графическом интерфейсе здесь не проверялись запуском.

## Первое подключение

1. Установите SSMS по инструкции из документации.
2. Server name: `127.0.0.1,1433`; аутентификация SQL Server, логин `sa` учебного стенда.
3. Для учебного контейнера отметьте доверие сертификату сервера.

## Основное

| Что | Где |
|---|---|
| обзор объектов | Object Explorer |
| запросы | редактор запросов, `F5` выполняет |
| план выполнения | кнопки оценочного и фактического плана |

## Источники

- [SSMS](https://learn.microsoft.com/ssms/sql-server-management-studio-ssms)
- [Install SSMS](https://learn.microsoft.com/ssms/install/install)

## Связанные материалы

- [sqlcmd](../sqlcmd/overview.ru.md)
