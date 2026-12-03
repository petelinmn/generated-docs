---
title: "Квиз: Тома и данные"
lang: ru
track: docker
kind: module
doc: quiz
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Квиз: Тома и данные

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что остаётся после `docker run --rm -v learn-vol:/data …` и удаления контейнера?

- A) Только логи
- B) Том `learn-vol` с данными
- C) Ничего
- D) Только образ

<details><summary>Ответ</summary>

**B.** Том живёт отдельно от контейнера.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое bind mount?

- A) Файловая система в памяти
- B) Сетевой диск
- C) Подключение конкретной папки хоста
- D) Том под управлением Docker

<details><summary>Ответ</summary>

**C.** Источник — абсолютный путь хоста.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даёт `:ro`?

- A) Ускорение
- B) Шифрование
- C) Резервную копию
- D) Монтирование только для чтения

<details><summary>Ответ</summary>

**D.** Запись даёт `Read-only file system`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что произойдёт с данными в `--tmpfs`?

- A) Пропадут при остановке контейнера
- B) Сохранятся в томе
- C) Запишутся на диск хоста
- D) Попадут в образ

<details><summary>Ответ</summary>

**A.** tmpfs — память.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Как отличить том от bind mount в `-v`?

- A) По первой букве
- B) Имя без слеша — том, путь — bind mount
- C) По расширению
- D) Нельзя

<details><summary>Ответ</summary>

**B.** `data:/x` — том, `./data:/x` — папка.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Какие значения принимает `type=` в `--mount`?

- A) `local`, `remote`
- B) Только `volume`
- C) `volume`, `bind`, `tmpfs`
- D) `disk`, `net`, `ram`

<details><summary>Ответ</summary>

**C.** Три типа монтирования соответствуют `-v` и `--tmpfs`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как безопасно сделать резервную копию тома?

- A) Копированием из /var/lib/docker
- B) Командой `docker backup`
- C) Остановкой Docker
- D) Временным контейнером с `tar`

<details><summary>Ответ</summary>

**D.** Путь хранения зависит от окружения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему процесс получает отказ записи в том?

- A) Несовпадение UID/GID владельца файлов
- B) Том переполнен всегда
- C) Нужен `--rm`
- D) Том только для чтения по умолчанию

<details><summary>Ответ</summary>

**A.** Права определяются числовыми UID/GID.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает Docker при монтировании пустого тома в папку с файлами образа?

- A) Ошибка
- B) Копирует файлы образа в том
- C) Скрывает файлы навсегда
- D) Удаляет файлы образа

<details><summary>Ответ</summary>

**B.** Для bind mount так не происходит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Можно ли подключить один том к двум контейнерам?

- A) Только на чтение
- B) Только в Compose
- C) Да
- D) Нет

<details><summary>Ответ</summary>

**C.** Параллельную запись согласует приложение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Откуда берутся анонимные тома?

- A) Из `docker volume create`
- B) Из `--tmpfs`
- C) Из `docker commit`
- D) `VOLUME` в образе или `-v /путь`

<details><summary>Ответ</summary>

**D.** Они получают случайное имя и копятся.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что делает `docker volume prune`?

- A) Удаляет тома, не используемые ни одним контейнером
- B) Удаляет все тома
- C) Сжимает тома
- D) Копирует тома

<details><summary>Ответ</summary>

**A.** Опасно на общей машине.
→ [Экспертная теория](expert.ru.md)

</details>
