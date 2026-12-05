---
title: "Квиз: Приложение с базой в Compose"
lang: ru
track: docker
kind: recipe
doc: quiz
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# Квиз: Приложение с базой в Compose

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как приложение обращается к базе в Compose?

- A) Через хост `127.0.0.1:5432`
- B) По имени сервиса `db`
- C) По `localhost`
- D) По IP контейнера вручную

<details><summary>Ответ</summary>

**B.** В сети проекта есть DNS по имени сервиса.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что сохраняет данные базы между пересозданиями контейнера?

- A) Переменная окружения
- B) Кэш сборки
- C) Именованный том
- D) Слой образа

<details><summary>Ответ</summary>

**C.** Том живёт отдельно от контейнера.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что проверяет `pg_isready`?

- A) Размер базы
- B) Версию
- C) Пароль
- D) Готовность PostgreSQL принимать соединения

<details><summary>Ответ</summary>

**D.** Для `healthcheck`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `docker compose down` по умолчанию?

- A) Удаляет контейнеры и сеть, тома остаются
- B) Удаляет и тома
- C) Только останавливает
- D) Удаляет образы

<details><summary>Ответ</summary>

**A.** Тома удаляет только `-v`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `depends_on` без `condition`?

- A) Ничего
- B) Ждёт только запуска контейнера
- C) Ждёт `healthy`
- D) Ждёт приём соединений

<details><summary>Ответ</summary>

**B.** Готовность базы нужно проверять отдельно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как сбросить данные базы полностью?

- A) `docker compose stop`
- B) `docker compose build`
- C) `docker compose down -v`
- D) `docker compose restart`

<details><summary>Ответ</summary>

**C.** Удаляет том `pgdata`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему не стоит публиковать порт `5432` наружу?

- A) Это запрещено в Compose
- B) Порт нельзя открыть
- C) Это ускоряет базу
- D) База становится доступной снаружи без нужды

<details><summary>Ответ</summary>

**D.** Приложению достаточно внутренней сети.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `up --wait`?

- A) Ожидание состояния `healthy`
- B) Пересборку образов
- C) Перезапуск
- D) Очистку

<details><summary>Ответ</summary>

**A.** Скрипт продолжит, когда стенд готов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему смена `POSTGRES_PASSWORD` на существующем томе не действует?

- A) Пароль кэшируется в образе
- B) Пароль применяется только при первой инициализации кластера
- C) Переменная не читается
- D) Compose запрещает

<details><summary>Ответ</summary>

**B.** Дальше используются сохранённые данные.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Достаточно ли сменить тег образа postgres для мажорного обновления?

- A) Да, но только с `-v`
- B) Нет, нужно сменить имя сервиса
- C) Нет, нужна миграция данных
- D) Да всегда

<details><summary>Ответ</summary>

**C.** Формат данных между мажорными версиями несовместим.
→ [Экспертная теория](expert.ru.md)

</details>
