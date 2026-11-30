---
title: "pgAdmin: экспертная теория"
lang: ru
track: postgresql
kind: library
doc: expert
slug: pgadmin
part: 1
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pgAdmin: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Справочник

| Область | Что есть |
|---|---|
| режимы | настольный; серверный с пользователями pgAdmin (первый — администратор) |
| контейнер | `PGADMIN_DEFAULT_EMAIL`, `PGADMIN_DEFAULT_PASSWORD` или `..._FILE`; `PGADMIN_LISTEN_PORT`; `PGADMIN_ENABLE_TLS` с `/certs/server.cert` и `server.key`; префикс `PGADMIN_CONFIG_*`; `/pgadmin4/servers.json` |
| Query Tool | запросы, планы, сохранение результата в CSV, сообщения, уведомления `NOTIFY`, графики, макросы |
| задачи | Backup, Restore, Import/Export |
| проектирование | ERD Tool |

## Сохранённые пароли

В настольном режиме (с версии 7.2) по умолчанию используется хранилище паролей ОС. Если его нет, а также в некоторых вариантах серверной аутентификации (OAuth2, Kerberos, Webserver) нужен мастер-пароль, которым шифруются сохранённые пароли. Сброс мастер-пароля удаляет сохранённые пароли.

## Подвохи

- pgAdmin — это отдельное приложение со своими пользователями: его пароль не равен паролю роли базы.
- Контейнер без тома теряет настройки при пересоздании.
- Диалоги Backup и Restore наследуют ограничения `pg_dump` и `pg_restore`.

## Альтернативы

[psql](../psql/overview.ru.md) для скриптов и быстрой диагностики; другие графические клиенты — по вкусу.

## Вопросы с собеседований

**1. Когда psql лучше графического клиента?**

<details><summary>Ответ</summary>

Скрипты, автоматизация, работа по SSH, воспроизводимость.

</details>

**2. Что происходит при Explain Analyze на `DELETE`?**

<details><summary>Ответ</summary>

Оператор выполняется.

</details>

**3. Чем рискуете, открыв pgAdmin наружу?**

<details><summary>Ответ</summary>

Это точка входа к базе: перебор паролей и уязвимости веб-приложения.

</details>

## Шпаргалка

- `dpage/pgadmin4`, порт 80, том `/var/lib/pgadmin`.

## Связанные материалы

- [Безопасность](../../modules/13-security/overview.ru.md)

## Источники

- [Master Password](https://www.pgadmin.org/docs/pgadmin4/latest/master_password.html)
- [Getting Started](https://www.pgadmin.org/docs/pgadmin4/latest/getting_started.html)
- [Container Deployment](https://www.pgadmin.org/docs/pgadmin4/latest/container_deployment.html)
