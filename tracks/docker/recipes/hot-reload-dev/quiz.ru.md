---
title: "Квиз: Разработка с горячей перезагрузкой"
lang: ru
track: docker
kind: recipe
doc: quiz
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Квиз: Разработка с горячей перезагрузкой

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как увидеть правку файла в контейнере без пересборки образа?

- A) Нельзя
- B) Bind mount или Compose Watch
- C) `docker commit`
- D) Только пересборкой

<details><summary>Ответ</summary>

**B.** Оба способа доставляют файл в контейнер.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кто перезагружает приложение при изменении файла в примере?

- A) Compose
- B) Браузер
- C) Сам Flask в отладочном режиме
- D) Docker

<details><summary>Ответ</summary>

**C.** Docker только доставляет файл.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой командой запускают Compose Watch?

- A) `docker compose monitor`
- B) `docker watch`
- C) `docker compose reload`
- D) `docker compose watch`

<details><summary>Ответ</summary>

**D.** Правила — в `develop.watch`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что синхронизирует действие `sync`?

- A) Файл хоста в контейнер
- B) Образ в реестр
- C) Том в том
- D) Логи

<details><summary>Ответ</summary>

**A.** Копирование по событию.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Для чего действие `rebuild`?

- A) Для сети
- B) Для изменений зависимостей
- C) Для логов
- D) Для портов

<details><summary>Ответ</summary>

**B.** Зависимость нельзя скопировать файлом.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что скрывает bind mount?

- A) Переменные
- B) Сеть
- C) Файлы образа по тому же пути
- D) Порты

<details><summary>Ответ</summary>

**C.** Монтируйте только нужное.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему нельзя включать `--debug` в продакшене?

- A) Он замедляет сеть
- B) Он запрещён Docker
- C) Он удаляет файлы
- D) Отладчик выполняет код и раскрывает данные

<details><summary>Ответ</summary>

**D.** Только для разработки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем Compose Watch отличается от bind mount?

- A) Копирует файлы по событиям и применяет правила
- B) Монтирует тот же каталог
- C) Не требует Compose
- D) Работает только на Linux

<details><summary>Ответ</summary>

**A.** Файлы контейнера — копии.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что делать, если перезагрузчик не замечает правок на смонтированной ФС?

- A) Ничего
- B) Включить опрос или использовать Compose Watch
- C) Перезапускать вручную всегда
- D) Отключить Docker

<details><summary>Ответ</summary>

**B.** События файловой системы не везде доходят.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему dev-конфигурации недостаточно для проверки образа?

- A) Она не использует Docker
- B) Это одно и то же
- C) Образ без монтирования мог не получить нужные файлы
- D) Она слишком быстрая

<details><summary>Ответ</summary>

**C.** Монтирование скрывает пробелы образа.
→ [Экспертная теория](expert.ru.md)

</details>
