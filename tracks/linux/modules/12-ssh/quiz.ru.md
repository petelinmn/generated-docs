---
title: "Квиз: SSH"
lang: ru
track: linux
kind: module
doc: quiz
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-03
---

# Квиз: SSH

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что копируется на сервер для входа по ключу?

- A) `known_hosts`
- B) Публичный ключ (`.pub`)
- C) Приватный ключ
- D) Оба

<details><summary>Ответ</summary>

**B.** Он попадает в `~/.ssh/authorized_keys`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какие права нужны приватному ключу?

- A) `755`
- B) `777`
- C) `600`
- D) `644`

<details><summary>Ответ</summary>

**C.** Иначе `UNPROTECTED PRIVATE KEY FILE`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что означает код 255 у `ssh`?

- A) Удалённая команда вернула 255
- B) Успех
- C) Таймаут команды
- D) Ошибка самого `ssh`

<details><summary>Ответ</summary>

**D.** Иначе возвращается код удалённой команды.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт `Host web` в `~/.ssh/config`?

- A) Псевдоним с настройками: `ssh web`
- B) Новый DNS-адрес
- C) Ключ хоста
- D) Туннель

<details><summary>Ответ</summary>

**A.** Проверить — `ssh -G web`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `ssh -L 18091:127.0.0.1:18090 web`?

- A) Копирует порт
- B) Локальный 18091 ведёт на 127.0.0.1:18090 сервера
- C) Открывает 18091 на сервере
- D) Запускает SOCKS-прокси

<details><summary>Ответ</summary>

**B.** `127.0.0.1` — с точки зрения сервера.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем отличаются `rsync proj/ dst` и `rsync proj dst`?

- A) Первый удаляет лишнее
- B) Второй сжимает
- C) Содержимое против самого каталога
- D) Ничем

<details><summary>Ответ</summary>

**C.** Мы получили `copy2/proj/...`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что сделать перед `rsync --delete`?

- A) Перезагрузить сервер
- B) Удалить `known_hosts`
- C) Ничего
- D) Запустить с `--dry-run`

<details><summary>Ответ</summary>

**D.** `--dry-run` показал `deleting a.txt`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем `sshd -t` отличается от `sshd -T`?

- A) `-t` проверяет синтаксис, `-T` печатает итоговые значения
- B) Ничем
- C) `-T` перезапускает
- D) `-t` — тестовый порт

<details><summary>Ответ</summary>

**A.** Оба полезны перед `reload`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что вернёт вход по паролю после `PasswordAuthentication no`?

- A) Таймаут
- B) `Permission denied (publickey)`
- C) Успех
- D) Запрос нового пароля

<details><summary>Ответ</summary>

**B.** Сервер предлагает только `publickey`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему `grep server ~/.ssh/known_hosts` вернул 0 совпадений?

- A) Файл пуст
- B) Нужен root
- C) Имена хешированы; нужен `ssh-keygen -F`
- D) Ключ не сохранился

<details><summary>Ответ</summary>

**C.** `HashKnownHosts yes` в Ubuntu.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему `ssh` в цикле `while read` обрывает цикл?

- A) Закрывает терминал
- B) Убивает оболочку
- C) Меняет `IFS`
- D) Читает stdin; нужен `-n`

<details><summary>Ответ</summary>

**D.** Так же оборвался наш скрипт под `bash -s`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Поможет ли `StrictHostKeyChecking=accept-new` при сменившемся ключе?

- A) Нет, изменённый ключ всё равно отклоняется
- B) Да, принимает любой
- C) Только для ed25519
- D) Только с `-v`

<details><summary>Ответ</summary>

**A.** Принимаются лишь новые хосты.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что будет, если перезапустить `sshd` с ошибкой в конфигурации?

- A) Ничего
- B) Сервер останется без SSH
- C) Ошибка игнорируется
- D) Применится старая конфигурация

<details><summary>Ответ</summary>

**B.** `sshd -t` вернул 255 на `maybe`.
→ [Экспертная теория](expert.ru.md)

</details>
