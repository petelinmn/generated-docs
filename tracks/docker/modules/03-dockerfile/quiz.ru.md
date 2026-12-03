---
title: "Квиз: Dockerfile"
lang: ru
track: docker
kind: module
doc: quiz
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Квиз: Dockerfile

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что означает `CACHED` в выводе сборки?

- A) Образ загружен из реестра
- B) Шаг взят из кэша без выполнения
- C) Шаг завершился с ошибкой
- D) Шаг пропущен инструкцией

<details><summary>Ответ</summary>

**B.** Кэш используется, если инструкция и входные файлы не менялись.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему зависимости копируют и ставят до `COPY . .`?

- A) Чтобы образ был меньше в два раза
- B) Чтобы ускорить запуск контейнера
- C) Чтобы правка кода не сбрасывала кэш установки
- D) Так требует синтаксис

<details><summary>Ответ</summary>

**C.** Шаг установки зависит только от файла зависимостей.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что произойдёт при `docker run learn/app:2 --custom 42`?

- A) Заменится `ENTRYPOINT`
- B) Ошибка: аргументы не допускаются
- C) Аргументы добавятся к `CMD`
- D) `CMD` заменится на `--custom 42`, `ENTRYPOINT` останется

<details><summary>Ответ</summary>

**D.** Мы получили `app started with args: ['--custom', '42']`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как заменить `ENTRYPOINT` при запуске?

- A) `--entrypoint`
- B) Аргументами после образа
- C) `-e ENTRYPOINT=…`
- D) Нельзя

<details><summary>Ответ</summary>

**A.** Аргументы заменяют только `CMD`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что означает точка в `docker build -t learn/app:1 .`?

- A) Опечатка
- B) Контекст сборки — текущая папка
- C) Имя образа
- D) Платформа

<details><summary>Ответ</summary>

**B.** `COPY` видит только файлы контекста.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что попадёт в образ, если в `.dockerignore` указать `big/`, а в Dockerfile — `COPY . /ctx`?

- A) Ничего
- B) Всё, включая `big/`
- C) Всё, кроме папки `big/`
- D) Только `big/`

<details><summary>Ответ</summary>

**C.** В нашем запуске `ls -A /ctx` не показал `big`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой процесс — PID 1 для `CMD sleep 300 && echo done`?

- A) `sleep 300`
- B) `docker-init`
- C) `echo done`
- D) `/bin/sh -c …`

<details><summary>Ответ</summary>

**D.** Shell-форма запускает оболочку, `sleep` — её дочерний процесс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как быстро остановить `sleep 300` в exec-форме?

- A) Запустить с `--init`
- B) Использовать shell-форму
- C) Добавить `EXPOSE`
- D) Увеличить `-t`

<details><summary>Ответ</summary>

**A.** `docker-init` пересылает SIGTERM; в нашем замере остановка была быстрой.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему `RUN apt-get update` и `install` лучше в одном `RUN`?

- A) Экономит порты
- B) Отдельный `update` кэшируется и устаревает
- C) Это быстрее запускается
- D) Это требует синтаксис

<details><summary>Ответ</summary>

**B.** Кэш не знает, что индекс пакетов устарел.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что делает `WORKDIR /app`?

- A) Копирует файлы
- B) Публикует порт
- C) Задаёт рабочую папку и создаёт её
- D) Монтирует том

<details><summary>Ответ</summary>

**C.** Она же становится папкой процесса контейнера.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Публикует ли `EXPOSE 80` порт на хосте?

- A) Да, порт 80
- B) Да, случайный порт
- C) Да, только на localhost
- D) Нет, это документация

<details><summary>Ответ</summary>

**D.** Публикуют `-p` или `-P`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что произойдёт, если в Dockerfile две `CMD`?

- A) Действует последняя
- B) Ошибка сборки
- C) Выполнятся обе
- D) Действует первая

<details><summary>Ответ</summary>

**A.** Только последняя `CMD` попадает в конфигурацию.
→ [Экспертная теория](expert.ru.md)

</details>
