---
title: "Квиз: Внутреннее устройство Docker"
lang: ru
track: docker
kind: module
doc: quiz
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-03
---

# Квиз: Внутреннее устройство Docker

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой компонент создаёт namespaces и cgroup?

- A) Образ
- B) `runc`
- C) CLI `docker`
- D) Реестр

<details><summary>Ответ</summary>

**B.** CLI → `dockerd` → `containerd` → `runc`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая файловая система у корня контейнера?

- A) `tmpfs`
- B) `ntfs`
- C) `overlay`
- D) `ext4` из образа

<details><summary>Ответ</summary>

**C.** Слои образа + записываемый слой.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что показывает `/proc/self/cgroup` в контейнере на cgroup v2?

- A) Список всех cgroup хоста
- B) Пусто
- C) Имя образа
- D) `0::/`

<details><summary>Ответ</summary>

**D.** Контейнер видит свою cgroup как корень.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько ссылок на namespaces увидели в `/proc/self/ns`?

- A) 10: от `cgroup` до `uts`
- B) 2
- C) 1
- D) 100

<details><summary>Ответ</summary>

**A.** Включая `pid_for_children` и `time_for_children`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что такое OCI?

- A) Файловая система
- B) Открытые спецификации образов, рантайма и распространения
- C) Реестр образов
- D) Оркестратор

<details><summary>Ответ</summary>

**B.** Спецификации используются Docker, Podman, containerd.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что общего у контейнеров с `--network container:learn-a`?

- A) Файловая система
- B) Процессы
- C) Net-пространство имён
- D) Имя хоста

<details><summary>Ответ</summary>

**C.** `uts` остался разным.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему `unshare --pid` не сработал в обычном контейнере?

- A) Нет утилиты
- B) Мало памяти
- C) Сеть выключена
- D) Нет `CAP_SYS_ADMIN`, seccomp запрещает вызов

<details><summary>Ответ</summary>

**D.** С `--privileged` в одноразовом контейнере сработал.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что происходит после `docker run` раньше всего?

- A) Запрос в API `dockerd`
- B) `runc` запускает процесс
- C) Создаётся overlay
- D) Применяется seccomp

<details><summary>Ответ</summary>

**A.** Дальше — `containerd`, затем `runc`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что получает главный процесс контейнера?

- A) Случайный PID
- B) PID 1 в своём пространстве имён
- C) PID хоста
- D) PID 0

<details><summary>Ответ</summary>

**B.** Поэтому важна обработка SIGTERM.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Почему не стоит использовать `--privileged` на общей машине?

- A) Увеличивает образ
- B) Ломает DNS
- C) Снимает ключевые барьеры изоляции
- D) Замедляет сеть

<details><summary>Ответ</summary>

**C.** Контейнер получает почти все права хоста.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что такое shim между `containerd` и `runc`?

- A) Сетевой драйвер
- B) Тип образа
- C) Реестр
- D) Процесс-посредник, позволяющий перезапускать демон без остановки контейнеров

<details><summary>Ответ</summary>

**D.** Он держит процесс контейнера независимо от демона.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что в overlayfs — `upperdir`?

- A) Записываемый слой контейнера
- B) Слои образа
- C) Каталог логов
- D) Сеть

<details><summary>Ответ</summary>

**A.** `lowerdir` — слои образа только для чтения.
→ [Экспертная теория](expert.ru.md)

</details>
