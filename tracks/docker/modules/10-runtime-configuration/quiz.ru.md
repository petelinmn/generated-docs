---
title: "Квиз: Конфигурация во время выполнения"
lang: ru
track: docker
kind: module
doc: quiz
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Квиз: Конфигурация во время выполнения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что приоритетнее: `-e B=override` или `B=two` из `--env-file`?

- A) Ошибка
- B) `-e`
- C) `--env-file`
- D) Равны

<details><summary>Ответ</summary>

**B.** В нашем запуске получили `override`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `-e A` без значения?

- A) Пустая строка
- B) Ошибка
- C) Берёт значение из окружения оболочки
- D) Удаляет переменную

<details><summary>Ответ</summary>

**C.** Мы получили `A=[fromhost]`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какие статусы у проверки здоровья?

- A) `ok`, `fail`
- B) `up`, `down`
- C) `ready`, `busy`
- D) `starting`, `healthy`, `unhealthy`

<details><summary>Ответ</summary>

**D.** Первые результаты ещё не получены — `starting`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Перезапустит ли Docker контейнер со статусом `unhealthy`?

- A) Нет, это только статус
- B) Да, сразу
- C) Да, через минуту
- D) Только с `--rm`

<details><summary>Ответ</summary>

**A.** Реакцию задаёт оркестратор.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Где лучше хранить пароль базы данных?

- A) В имени образа
- B) Передавать при запуске или файлом-секретом
- C) В `ENV` образа
- D) В `LABEL`

<details><summary>Ответ</summary>

**B.** `ENV` образа читается из метаданных.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что включает ротацию логов `json-file`?

- A) `docker prune`
- B) Ничего, она всегда включена
- C) `--log-opt max-size` и `max-file`
- D) `--rotate`

<details><summary>Ответ</summary>

**C.** Без `max-size` лог растёт неограниченно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как изменить лимит памяти работающего контейнера?

- A) Нельзя
- B) `docker restart --memory`
- C) `docker commit`
- D) `docker update --memory …`

<details><summary>Ответ</summary>

**D.** И `--memory-swap` вместе с ним.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что сделал `--ulimit nofile=256:256`?

- A) Ограничил число открытых файлов процесса
- B) Ограничил размер диска
- C) Ограничил CPU
- D) Ограничил сеть

<details><summary>Ответ</summary>

**A.** `ulimit -n` внутри показал 256.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Для чего метки?

- A) Ускорение запуска
- B) Поиск, фильтрация и автоматизация
- C) Шифрование
- D) Ограничение ресурсов

<details><summary>Ответ</summary>

**B.** `--filter label=tier=web`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что показывает `docker stats` в колонке памяти?

- A) Только использовано
- B) Размер образа
- C) Использовано / лимит
- D) Только лимит

<details><summary>Ответ</summary>

**C.** В нашем запуске лимит был 128MiB.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что неизменяемо у работающего контейнера для `docker update`?

- A) Лимит памяти
- B) Политика перезапуска
- C) Лимит CPU
- D) Образ, переменные окружения, порты

<details><summary>Ответ</summary>

**D.** Для таких изменений нужно пересоздать контейнер.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему статус был `unhealthy` через 2 с, хотя сервис готов позже?

- A) Два неудачных запуска проверки подряд при малом `--health-retries`
- B) Баг Docker
- C) Сеть недоступна
- D) Диск полон

<details><summary>Ответ</summary>

**A.** Помогает `--health-start-period`.
→ [Экспертная теория](expert.ru.md)

</details>
