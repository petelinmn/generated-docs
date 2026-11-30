---
title: "pgAdmin: базовая теория"
lang: ru
track: postgresql
kind: library
doc: basics
slug: pgadmin
part: 1
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: draft
updated: 2026-11-30
---

# pgAdmin: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../../modules/01-postgresql-basics/basics.ru.md) · **Время:** ~1 ч

pgAdmin 4 — графический клиент и средство администрирования PostgreSQL. Работает как настольное приложение или как веб-сервер. Описание соответствует документации версии 9.19; названия пунктов меню в других версиях могут отличаться.

> ⚠️ Проверить: сценарии в интерфейсе и запуск контейнера pgAdmin взяты из документации 9.19 и не прогонялись.

## Запуск в контейнере

```bash
docker run -d --name pgadmin -p 8080:80 \
  -e PGADMIN_DEFAULT_EMAIL=admin@example.com \
  -e PGADMIN_DEFAULT_PASSWORD=learn \
  -v pgadmin-data:/var/lib/pgadmin \
  dpage/pgadmin4
```

Обе переменные обязательны. Контейнер работает в серверном режиме и слушает порт 80; том `/var/lib/pgadmin` хранит настройки. Откройте `http://localhost:8080`. Пароль — только для локального стенда, не выставляйте порт наружу.

## Подключение к серверу

Зарегистрируйте сервер (Register → Server): на вкладке подключения укажите хост, порт, базу и пользователя. Из контейнера `localhost` — это сам pgAdmin: используйте общую Docker-сеть и имя контейнера базы.

## Первые действия

- Дерево объектов слева: серверы, базы, схемы, таблицы.
- Query Tool открывается из меню Tools или контекстного меню узла: пишите SQL, смотрите панели Data Output и Messages.

## Ошибки новичка

- ❌ Хост `localhost` из контейнера pgAdmin → ✅ имя контейнера в общей сети.
- ❌ Открыть pgAdmin в интернет → ✅ локально или за защищённым доступом.

## Связанные материалы

- [psql](../psql/overview.ru.md)

## Источники

- [Container Deployment](https://www.pgadmin.org/docs/pgadmin4/latest/container_deployment.html)
- [Query Tool](https://www.pgadmin.org/docs/pgadmin4/latest/query_tool.html)
