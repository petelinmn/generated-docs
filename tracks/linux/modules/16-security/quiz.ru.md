---
title: "Квиз: Безопасность"
lang: ru
track: linux
kind: module
doc: quiz
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-07
---

# Квиз: Безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой пользователь нужен сервису?

- A) Общий для всех сервисов
- B) Отдельный системный без оболочки
- C) root
- D) Администратор

<details><summary>Ответ</summary>

**B.** Взлом одного сервиса не откроет остальные.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем проверить файл sudoers?

- A) `bash -n`
- B) `sshd -t`
- C) `visudo -cf`
- D) `sudo -k`

<details><summary>Ответ</summary>

**C.** `-c` проверяет, `-f` задаёт файл.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что отключает `PasswordAuthentication no`?

- A) Все входы
- B) sudo
- C) Локальный вход
- D) Вход по паролю по SSH

<details><summary>Ответ</summary>

**D.** Остаются ключи.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой командой увидеть слушающие порты?

- A) `ss -tulnp`
- B) `ps aux`
- C) `df -h`
- D) `visudo`

<details><summary>Ответ</summary>

**A.** `ss` — замена netstat.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Бит `4000` на файле — это:

- A) immutable
- B) SUID
- C) sticky
- D) SGID

<details><summary>Ответ</summary>

**B.** SGID — 2000, sticky — 1000.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как разрешить программе порт 80 без SUID?

- A) `chown root`
- B) `umask 000`
- C) `setcap cap_net_bind_service=+ep`
- D) `chmod 777`

<details><summary>Ответ</summary>

**C.** Только одна capability.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 SELinux мешает сервису. Что делать?

- A) Отключить SELinux
- B) Выдать 777
- C) Запустить от root
- D) Прочитать отказ и поправить метку или политику

<details><summary>Ответ</summary>

**D.** Права файла тут ни при чём.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает fail2ban?

- A) Блокирует адреса после серии неудач в логах
- B) Шифрует диск
- C) Обновляет пакеты
- D) Меняет пароли

<details><summary>Ответ</summary>

**A.** Правила — в jail.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Правило `deploy ALL=(root) NOPASSWD: /usr/bin/find` опасно, потому что:

- A) Нужен полный путь
- B) `find -exec` запускает любую команду от root
- C) `find` удаляет sudoers сам
- D) `NOPASSWD` запрещён

<details><summary>Ответ</summary>

**B.** Это полный root.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 ufw запрещает порт, но контейнер с `-p` доступен извне. Почему?

- A) Порт зашифрован
- B) Это кеш DNS
- C) Docker добавляет свои правила в обход цепочек ufw
- D) ufw выключен

<details><summary>Ответ</summary>

**C.** Публикуйте на 127.0.0.1 или настраивайте цепочку DOCKER-USER.
→ [Экспертная теория](expert.ru.md)

</details>
