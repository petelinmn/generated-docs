---
title: "Квиз: усиление хоста Linux"
lang: ru
track: infrastructure-security
kind: module
doc: quiz
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
status: draft
updated: 2026-12-15
---

# Квиз: усиление хоста Linux

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какие права должны быть у закрытого ключа SSH?

- A) `600`
- B) `644`
- C) `777`
- D) `666`

<details><summary>Ответ</summary>

**A.** Проверено: `600 .ssh/id_ed25519`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какие права получит новый файл при `umask 077`?

- A) `644`
- B) `755`
- C) `600`
- D) `777`

<details><summary>Ответ</summary>

**C.** Проверено: `600 private`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что рекомендуется для SSH?

- A) вход root по паролю
- B) ключи, без root и паролей
- C) пустые пароли
- D) все пользователи

<details><summary>Ответ</summary>

**B.** Плюс ограничение пользователей и попыток.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что значит `kernel.randomize_va_space = 2`?

- A) отключённый ASLR
- B) отключённый брандмауэр
- C) выключенный аудит
- D) полный ASLR

<details><summary>Ответ</summary>

**D.** Проверено чтением `sysctl`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что делает `auditd`?

- A) шифрует диск
- B) записывает выбранные события ядра
- C) ставит обновления
- D) блокирует порты

<details><summary>Ответ</summary>

**B.** Правила `-w` и `-a`.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Какое значение `PermitRootLogin` действует в примере с `yes` выше `no`?

- A) `no`
- B) оба
- C) `yes`
- D) ошибка

<details><summary>Ответ</summary>

**C.** Первое значение побеждает.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как проверить эффективную конфигурацию sshd?

- A) `sshd -T`
- B) `ls -l`
- C) `ping`
- D) `umask`

<details><summary>Ответ</summary>

**A.** Учитывает `Include` и порядок.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем рискованно отключать пароли SSH без проверки?

- A) ничем
- B) ускорит вход
- C) отключит журнал
- D) можно потерять доступ

<details><summary>Ответ</summary>

**D.** Проверьте ключи в отдельной сессии.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что лучше «лечения» серверов вручную?

- A) больше администраторов
- B) образ и конфигурация как код, замена серверов
- C) отключение проверок
- D) общий пароль

<details><summary>Ответ</summary>

**B.** Повторяемость и проверка дрейфа.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что даёт sticky-бит на общем каталоге?

- A) шифрование
- B) запрет чтения
- C) удалять файл может только его владелец
- D) запуск от root

<details><summary>Ответ</summary>

**C.** `/tmp` имеет `1777`.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что показывает `CapEff: 0000000000000000`?

- A) у процесса полный root
- B) нет сети
- C) процесс остановлен
- D) у процесса нет особых возможностей ядра

<details><summary>Ответ</summary>

**D.** Проверено в `/proc/self/status`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему значение, заданное `sysctl -w`, нужно дублировать в `/etc/sysctl.d/`?

- A) иначе оно пропадёт после перезагрузки
- B) иначе оно не применится
- C) иначе будет ошибка
- D) это не нужно

<details><summary>Ответ</summary>

**A.** Постоянство конфигурации.
→ [Экспертная](expert.ru.md)

</details>
