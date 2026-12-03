---
title: "Квиз: Диагностика проблем Docker"
lang: ru
track: docker
kind: module
doc: quiz
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Квиз: Диагностика проблем Docker

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 С чего начать, если контейнер сразу `Exited`?

- A) С перезагрузки хоста
- B) С `docker ps -a` и `docker logs`
- C) С перезапуска
- D) С удаления образа

<details><summary>Ответ</summary>

**B.** Код выхода и лог показывают причину.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Можно ли читать логи остановленного контейнера?

- A) Только с `-f`
- B) Только в Compose
- C) Да, пока он не удалён
- D) Нет

<details><summary>Ответ</summary>

**C.** Мы увидели `fatal: config missing`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даст `docker exec` в упавший контейнер?

- A) Оболочку
- B) Логи
- C) Перезапуск
- D) Ошибку: контейнер не запущен

<details><summary>Ответ</summary>

**D.** Для образа используйте `--entrypoint sh`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что означает `Exited (2)`?

- A) Процесс завершился с кодом 2
- B) Два перезапуска
- C) Два порта
- D) Две минуты

<details><summary>Ответ</summary>

**A.** Код выхода берётся из `docker ps -a`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Как запустить образ с оболочкой вместо его команды?

- A) `docker start sh`
- B) `docker run --rm -it --entrypoint sh образ`
- C) `docker exec sh`
- D) `docker logs sh`

<details><summary>Ответ</summary>

**B.** Так можно заглянуть в образ.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Как подтвердить OOM?

- A) По размеру образа
- B) По имени
- C) `State.OOMKilled` в `docker inspect`
- D) По коду 1

<details><summary>Ответ</summary>

**C.** Мы увидели `oom=true`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Всегда ли 137 — OOM?

- A) Да
- B) Только в Compose
- C) Только на Windows
- D) Нет: также `kill` и таймаут `stop`

<details><summary>Ответ</summary>

**D.** Проверяйте `OOMKilled`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что остаётся после неудачного `docker run -p` с занятым портом?

- A) Контейнер в состоянии `Created`
- B) Работающий контейнер
- C) Ничего
- D) Удалённый образ

<details><summary>Ответ</summary>

**A.** Его нужно удалить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что вернёт повторное использование имени?

- A) Ничего
- B) `Conflict`: имя уже используется
- C) Контейнер перезапишется
- D) Имя изменится само

<details><summary>Ответ</summary>

**B.** Удалите старый контейнер или смените имя.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как узнать, чем занят диск Docker?

- A) `docker top`
- B) `docker diff`
- C) `docker system df`
- D) `docker ps`

<details><summary>Ответ</summary>

**C.** Категории: Images, Containers, Local Volumes, Build Cache.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Как зафиксировать причину OOM внутри Docker?

- A) Приложение пишет в лог
- B) Реестр сообщает
- C) Никак
- D) Engine помечает `OOMKilled` после убийства процесса ядром

<details><summary>Ответ</summary>

**D.** Лимит — `memory.max` в cgroup.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что делать, если в образе нет оболочки (`scratch`)?

- A) Использовать отладочный образ или `docker cp`
- B) `docker exec sh`
- C) Ничего нельзя
- D) Удалить образ

<details><summary>Ответ</summary>

**A.** Оболочки в образе нет.
→ [Экспертная теория](expert.ru.md)

</details>
