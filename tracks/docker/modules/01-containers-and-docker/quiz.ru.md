---
title: "Квиз: Контейнеры и Docker"
lang: ru
track: docker
kind: module
doc: quiz
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Квиз: Контейнеры и Docker

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем контейнер отличается от виртуальной машины?

- A) Требует гипервизора
- B) Использует ядро хоста, своего ядра нет
- C) Запускает собственное ядро
- D) Работает только на Linux-хосте без VM

<details><summary>Ответ</summary>

**B.** Контейнер — изолированный процесс на общем ядре; ВМ запускает гостевое ядро.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Когда контейнер переходит в `exited`?

- A) Когда закрыт терминал
- B) Когда кончился образ
- C) Когда завершился главный процесс
- D) Через 10 минут простоя

<details><summary>Ответ</summary>

**C.** Жизнь контейнера = жизнь PID 1.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет `docker run --rm alpine:3.20 ps`?

- A) Все процессы хоста
- B) Пустую строку
- C) Ошибку: нет команды ps
- D) Только процесс `ps` с PID 1

<details><summary>Ответ</summary>

**D.** Пространство имён PID скрывает остальные процессы.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `-p 18081:80`?

- A) Порт 18081 хоста → порт 80 контейнера
- B) Порт 80 хоста → порт 18081 контейнера
- C) Открывает оба порта в контейнере
- D) Задаёт лимит соединений

<details><summary>Ответ</summary>

**A.** Формат `хост:контейнер`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Как запустить ещё одну команду в работающем контейнере?

- A) `docker logs`
- B) `docker exec`
- C) `docker run` с тем же именем
- D) `docker start`

<details><summary>Ответ</summary>

**B.** `exec` работает в существующем контейнере, `run` создаёт новый.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что означает код выхода 137?

- A) Команда не найдена
- B) Успех
- C) SIGKILL: 128 + 9
- D) SIGTERM: 128 + 15

<details><summary>Ответ</summary>

**C.** 137 — убит сигналом 9; 143 — SIGTERM, 127 — команда не найдена.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что запишет `--memory=64m` в cgroup?

- A) `memory.max = 64000000`
- B) `memory.max = 64`
- C) Ничего, это только подсказка
- D) `memory.max = 67108864`

<details><summary>Ответ</summary>

**D.** 64 × 1024 × 1024 = 67108864 — мы прочитали это внутри контейнера.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем `unless-stopped` отличается от `always`?

- A) Не поднимает контейнер, остановленный вручную
- B) Не перезапускает при сбое
- C) Перезапускает только раз
- D) Ничем

<details><summary>Ответ</summary>

**A.** Оба переживают перезапуск демона, но `unless-stopped` уважает ручную остановку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Остаются ли файлы, записанные в контейнер, после `docker rm`?

- A) Да, если был `-d`
- B) Нет, записываемый слой удаляется
- C) Да, в образе
- D) Да, на хосте

<details><summary>Ответ</summary>

**B.** Данные нужно хранить в томах.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что произойдёт при `docker rm` работающего контейнера?

- A) Контейнер перезапустится
- B) Удалится только образ
- C) Ошибка: container is running
- D) Контейнер удалится

<details><summary>Ответ</summary>

**C.** Нужен `stop` или `rm -f`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Какое пространство имён отвечает за `--hostname`?

- A) pid
- B) mnt
- C) net
- D) uts

<details><summary>Ответ</summary>

**D.** UTS — имя хоста и домена.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Какой компонент создаёт namespaces и cgroups для контейнера?

- A) `runc` (по запросу `containerd`)
- B) `docker` CLI
- C) Реестр образов
- D) Сам образ

<details><summary>Ответ</summary>

**A.** CLI → `dockerd` → `containerd` → `runc`.
→ [Экспертная теория](expert.ru.md)

</details>
