---
title: "Квиз: Оптимизация и безопасность образов"
lang: ru
track: docker
kind: module
doc: quiz
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Квиз: Оптимизация и безопасность образов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Под каким пользователем по умолчанию работает процесс в контейнере?

- A) Пользователь хоста
- B) root
- C) nobody
- D) guest

<details><summary>Ответ</summary>

**B.** Мы видели `uid=0(root)`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как сменить пользователя в образе?

- A) Флагом `-p`
- B) Нельзя
- C) Инструкцией `USER`
- D) Инструкцией `LOGIN`

<details><summary>Ответ</summary>

**C.** Лучше числовой UID.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что произойдёт при записи в `/f` с `--read-only`?

- A) Файл создастся
- B) Контейнер упадёт молча
- C) Файл попадёт на хост
- D) `Read-only file system`

<details><summary>Ответ</summary>

**D.** Для временных файлов нужен `--tmpfs`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой из образов меньше всех?

- A) `alpine:3.20` (4 МБ)
- B) `python:3.12-slim` (43 МБ)
- C) `python:3.12-alpine` (18 МБ)
- D) Все одинаковы

<details><summary>Ответ</summary>

**A.** Размеры взяты из `docker image inspect`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Зачем числовой UID в `USER`?

- A) Он скрывает процесс
- B) Не зависит от наличия имени в `/etc/passwd`
- C) Он быстрее
- D) Он обязателен

<details><summary>Ответ</summary>

**B.** Имя можно разрешить не везде.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает `--cap-drop ALL`?

- A) Выключает сеть
- B) Включает `--privileged`
- C) Убирает все возможности ядра
- D) Удаляет все файлы

<details><summary>Ответ</summary>

**C.** `CapEff` стал нулевым.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем опасно монтирование `docker.sock` в контейнер?

- A) Замедляет Docker
- B) Ничем
- C) Блокирует сеть
- D) Равносильно root на хосте

<details><summary>Ответ</summary>

**D.** Через API можно запустить привилегированный контейнер.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `no-new-privileges`?

- A) Запрещает получать новые права, например через setuid
- B) Запрещает сеть
- C) Запрещает запись
- D) Удаляет root

<details><summary>Ответ</summary>

**A.** Это опция `--security-opt`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что лучше для начальной настройки прав?

- A) Отключить seccomp
- B) Не root + `--cap-drop ALL` + `--read-only`, добавлять нужное
- C) `--privileged`
- D) root без ограничений

<details><summary>Ответ</summary>

**B.** Принцип наименьших привилегий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Зачем сканировать образы?

- A) Сжать слои
- B) Проверить размер порта
- C) Найти известные уязвимости в пакетах
- D) Ускорить запуск

<details><summary>Ответ</summary>

**C.** И вовремя пересобрать образ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что показывает `CapEff` в `/proc/self/status`?

- A) Размер кэша
- B) Число процессов
- C) Лимит памяти
- D) Действующие capabilities процесса

<details><summary>Ответ</summary>

**D.** С `--cap-drop ALL` значение нулевое.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что делает user namespace remap?

- A) Отображает root контейнера в обычного пользователя хоста
- B) Меняет имя хоста
- C) Шифрует тома
- D) Удаляет UID 0

<details><summary>Ответ</summary>

**A.** По умолчанию выключен.
→ [Экспертная теория](expert.ru.md)

</details>
