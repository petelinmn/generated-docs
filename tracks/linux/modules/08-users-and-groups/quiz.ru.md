---
title: "Квиз: Пользователи и группы"
lang: ru
track: linux
kind: module
doc: quiz
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-03
---

# Квиз: Пользователи и группы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где хранятся хеши паролей?

- A) `/etc/hosts`
- B) `/etc/shadow`
- C) `/etc/passwd`
- D) `/etc/group`

<details><summary>Ответ</summary>

**B.** В `/etc/passwd` на месте пароля стоит `x`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чему равен UID root?

- A) 1000
- B) -1
- C) 0
- D) 1

<details><summary>Ответ</summary>

**C.** Права определяются UID, а не именем.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как правильно добавить `ann` в группу `devs`?

- A) `usermod -G devs ann`
- B) `groupadd ann devs`
- C) Правкой `/etc/shadow`
- D) `usermod -aG devs ann`

<details><summary>Ответ</summary>

**D.** Без `-a` список групп заменяется.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `userdel` без `-r`?

- A) Оставляет домашний каталог
- B) Удаляет домашний каталог
- C) Блокирует пароль
- D) Ничего

<details><summary>Ответ</summary>

**A.** `-r` удаляет и каталог.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какой командой проверять `sudoers`?

- A) `id`
- B) `visudo -c`
- C) `sudo -t`
- D) `cat /etc/sudoers`

<details><summary>Ответ</summary>

**B.** Ошибка в `sudoers` может лишить вас `sudo`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `sudo -n`?

- A) Включает журнал
- B) Меняет пользователя
- C) Не спрашивает пароль, при необходимости завершается ошибкой
- D) Запускает от root без проверки

<details><summary>Ответ</summary>

**C.** Полезно в скриптах.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что значит `NOPASSWD:` в правиле?

- A) У пользователя нет пароля
- B) Правило отключено
- C) Пароль root не нужен
- D) Команда выполняется без пароля

<details><summary>Ответ</summary>

**D.** Используйте только для узких правил.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что значит `useradd -r`?

- A) Системный пользователь
- B) Рекурсивное создание
- C) Только чтение
- D) Удалённый вход

<details><summary>Ответ</summary>

**A.** UID ниже `UID_MIN`, обычно `nologin`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Чем `su -` отличается от `su`?

- A) Вызывает `sudo`
- B) Запускает оболочку входа в чистом окружении
- C) Ничем
- D) Работает без пароля

<details><summary>Ответ</summary>

**B.** Переходит и в домашний каталог.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему `getent passwd имя` надёжнее `grep /etc/passwd`?

- A) Работает без root
- B) Читает `/etc/shadow`
- C) Использует все источники из `nsswitch.conf`
- D) Быстрее

<details><summary>Ответ</summary>

**C.** Пользователь может быть в LDAP, а не в локальном файле.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что произойдёт после `usermod -G devs ann`, если `ann` была в `sudo`?

- A) Ничего
- B) Добавится `devs`, `sudo` останется
- C) Команда завершится ошибкой
- D) Она выйдет из `sudo`

<details><summary>Ответ</summary>

**D.** Без `-a` список заменяется.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что такое sudo-rs?

- A) Реализация sudo на Rust, по умолчанию в Ubuntu 26.04
- B) Режим sudo только для чтения
- C) Отдельный пакет без `sudoers`
- D) Замена `su`

<details><summary>Ответ</summary>

**A.** Правила те же, тексты сообщений могут отличаться.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 `nologin` — это защита от входа?

- A) Только на SSH
- B) Нет, это лишь оболочка; обходится `su -s`
- C) Да, полностью
- D) Только для root

<details><summary>Ответ</summary>

**B.** Нужны также права, блокировка и настройки SSH.
→ [Экспертная теория](expert.ru.md)

</details>
