---
title: "Квиз: Безопасность Docker: углублённо"
lang: ru
track: docker
kind: module
doc: quiz
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Квиз: Безопасность Docker: углублённо

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чему равен `NoNewPrivs` с `--security-opt no-new-privileges`?

- A) Не определён
- B) 1
- C) 0
- D) 2

<details><summary>Ответ</summary>

**B.** Без флага было `0`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что значит `Seccomp: 2`?

- A) Два профиля
- B) Ошибка
- C) Применён фильтр seccomp
- D) Seccomp выключен

<details><summary>Ответ</summary>

**C.** 0 — выключен, 1 — строгий режим, 2 — фильтр.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 От чего защищает `--pids-limit`?

- A) От утечки секретов
- B) От DNS-спуфинга
- C) От больших образов
- D) От «форк-бомбы»

<details><summary>Ответ</summary>

**D.** Порождение процессов упирается в лимит.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Можно ли считать контейнер границей безопасности уровня ВМ?

- A) Нет: ядро общее
- B) Да
- C) Только с `--rm`
- D) Только на Linux

<details><summary>Ответ</summary>

**A.** Для недоверенного кода — sandbox или ВМ.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что такое эшелонированная защита?

- A) Только лимиты
- B) Несколько независимых барьеров
- C) Один сильный флаг
- D) Только сканирование

<details><summary>Ответ</summary>

**B.** Обход одного не открывает всё.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Почему не-root процесс мог слушать порт 80?

- A) Seccomp разрешил
- B) Порт 80 не защищён
- C) `ip_unprivileged_port_start=0` в контейнере
- D) Он стал root

<details><summary>Ответ</summary>

**C.** Мы прочитали значение `0`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем опасно монтирование `docker.sock`?

- A) Замедляет Docker
- B) Ничем
- C) Блокирует сеть
- D) Эквивалентно root на хосте

<details><summary>Ответ</summary>

**D.** Можно запустить привилегированный контейнер.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что нужно для `unshare` кроме разрешения seccomp?

- A) `CAP_SYS_ADMIN`
- B) `--rm`
- C) Больше памяти
- D) `-p`

<details><summary>Ответ</summary>

**A.** Без неё вызов отклонён.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как безопаснее запускать сборки в CI?

- A) Отключить лимиты
- B) Изолированный демон вместо `docker.sock` хоста
- C) Пробросить `docker.sock`
- D) `--privileged` везде

<details><summary>Ответ</summary>

**B.** DinD, rootless или удалённый builder.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как не оставить секрет в образе?

- A) `ENV`
- B) `COPY`
- C) Секреты сборки `--mount=type=secret`
- D) `ARG`

<details><summary>Ответ</summary>

**C.** Остальное остаётся в метаданных или слоях.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Можно ли сбросить `NoNewPrivs`?

- A) Да, командой `unset`
- B) Да, перезапуском демона
- C) Да, `--cap-add`
- D) Нет: он наследуется и необратим

<details><summary>Ответ</summary>

**D.** Это бит состояния процесса.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему результаты seccomp могут отличаться на Docker Desktop?

- A) Контейнеры работают в Linux-VM со своей конфигурацией
- B) Seccomp не существует на Windows
- C) Это баг
- D) Нет различий

<details><summary>Ответ</summary>

**A.** Проверяйте на целевой платформе.
→ [Экспертная теория](expert.ru.md)

</details>
