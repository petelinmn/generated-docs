---
title: "Квиз: Hardening SSH"
lang: ru
track: linux
kind: recipe
doc: quiz
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# Квиз: Hardening SSH

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая настройка запрещает вход root?

- A) `AllowRoot no`
- B) `PermitRootLogin no`
- C) `DenyRoot yes`
- D) `RootLogin off`

<details><summary>Ответ</summary>

**B.** Остальных директив не существует.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тип ключа разумно создать сегодня?

- A) RSA 1024
- B) Без разницы
- C) ed25519
- D) DSA

<details><summary>Ответ</summary>

**C.** DSA удалён из OpenSSH.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где на сервере лежат разрешённые ключи пользователя?

- A) `~/.ssh/known_hosts`
- B) `/etc/ssh/keys`
- C) `~/.ssh/config`
- D) `~/.ssh/authorized_keys`

<details><summary>Ответ</summary>

**D.** `known_hosts` — на клиенте.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что сделать сразу после правки конфигурации?

- A) `sshd -t`
- B) Перезагрузить сервер
- C) Выйти из сессии
- D) Удалить ключи

<details><summary>Ответ</summary>

**A.** Ошибка иначе проявится при перезапуске.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 В `00-a.conf` `MaxAuthTries 3`, в `99-b.conf` — `6`. Действует:

- A) Ошибка
- B) 3
- C) 6
- D) 9

<details><summary>Ответ</summary>

**B.** Первое значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Опция `restrict` в `authorized_keys`:

- A) Требует пароль
- B) Ограничивает по времени
- C) Запрещает forwarding, pty и прочие возможности
- D) Запрещает вход

<details><summary>Ответ</summary>

**C.** Нужное включают обратно явно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `AllowGroups`?

- A) Выдать sudo
- B) Создать группу
- C) Настроить umask
- D) Пускать только участников группы

<details><summary>Ответ</summary>

**D.** Это белый список.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Клиент сообщает, что ключ хоста изменился. Что делать?

- A) Выяснить причину и сверить отпечаток
- B) Удалить known_hosts и подключиться
- C) `StrictHostKeyChecking no`
- D) Переустановить клиент

<details><summary>Ответ</summary>

**A.** Это может быть подмена.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему мало одного `PasswordAuthentication no`?

- A) Он только для root
- B) Пароль может приниматься через keyboard-interactive
- C) Он игнорируется
- D) Нужен перезапуск машины

<details><summary>Ответ</summary>

**B.** Отключите и `KbdInteractiveAuthentication`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Безопасная замена agent forwarding для прыжка через бастион:

- A) Пароль
- B) X11 forwarding
- C) `ProxyJump`
- D) Копировать приватный ключ на бастион

<details><summary>Ответ</summary>

**C.** Ключ не покидает ваш компьютер.
→ [Экспертная теория](expert.ru.md)

</details>
