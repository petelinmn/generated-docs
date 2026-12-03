---
title: "Квиз: Docker Compose"
lang: ru
track: docker
kind: module
doc: quiz
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Квиз: Docker Compose

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как называется сеть проекта `learn-compose` по умолчанию?

- A) `learn-net`
- B) `learn-compose_default`
- C) `bridge`
- D) `default`

<details><summary>Ответ</summary>

**B.** Мы видели `Network learn-compose_default Created`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `docker compose down -v`?

- A) Удаляет образы
- B) Ничего
- C) Удаляет контейнеры, сети и тома проекта
- D) Только останавливает

<details><summary>Ответ</summary>

**C.** Без `-v` тома остаются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как сервис `web` обратится к `writer`?

- A) По `localhost`
- B) Только по IP
- C) Не может
- D) По имени сервиса `writer`

<details><summary>Ответ</summary>

**D.** В сети проекта работает DNS.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая команда правильная?

- A) `docker compose up -d`
- B) `docker-compose-up`
- C) `docker up compose`
- D) `compose docker up`

<details><summary>Ответ</summary>

**A.** Compose v2+ — плагин `docker compose`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что показывает `docker compose config`?

- A) Порты хоста
- B) Итоговую конфигурацию
- C) Логи
- D) Образы

<details><summary>Ответ</summary>

**B.** Подставляет переменные и сливает файлы.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает короткий `depends_on: [db]`?

- A) Перезапускает `db`
- B) Публикует порт `db`
- C) Задаёт порядок запуска, не ждёт готовности
- D) Ждёт готовности `db`

<details><summary>Ответ</summary>

**C.** Для ожидания нужен `service_healthy`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как задать значение переменной по умолчанию?

- A) `$VAR=default`
- B) `VAR||default`
- C) `%VAR%`
- D) `${VAR:-default}`

<details><summary>Ответ</summary>

**D.** Переменные берутся из окружения и `.env`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `compose.override.yaml`?

- A) Автоматически сливается с `compose.yaml`
- B) Игнорируется
- C) Заменяет файл целиком
- D) Запускает второй проект

<details><summary>Ответ</summary>

**A.** Подходит для настроек разработки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Зачем профили?

- A) Для логов
- B) Запускать часть сервисов только по запросу
- C) Для прав доступа
- D) Для лимитов CPU

<details><summary>Ответ</summary>

**B.** `--profile debug`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Чем плох `.env` с секретами в репозитории?

- A) Он замедляет сборку
- B) Ничем
- C) Секреты попадают в историю репозитория
- D) Compose его не читает

<details><summary>Ответ</summary>

**C.** Добавьте `.env` в `.gitignore`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 По чему Compose находит ресурсы проекта?

- A) По имени папки
- B) По порту
- C) По образу
- D) По меткам `com.docker.compose.*`

<details><summary>Ответ</summary>

**D.** Мы фильтровали `docker ps` по метке проекта.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что делает повторный `docker compose up` без изменений?

- A) Оставляет уже работающие сервисы как есть
- B) Пересоздаёт всё
- C) Удаляет тома
- D) Падает с ошибкой

<details><summary>Ответ</summary>

**A.** Пересоздаются только изменившиеся сервисы.
→ [Экспертная теория](expert.ru.md)

</details>
