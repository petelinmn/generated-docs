---
title: "Квиз: Подписи и безопасность"
lang: ru
track: git
kind: module
doc: quiz
slug: 15-signing-and-security
part: 3
tags: [git, signing, ssh-signature, gpg, verify-commit, allowed-signers, supply-chain, security]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Подписи и безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему имени автора в коммите нельзя доверять?

- A) Хеш скрывает его
- B) Это произвольный текст, любой может указать чужое
- C) Git шифрует автора
- D) Оно хранится только на сервере

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как подписать коммит?

<details><summary>Ответ</summary>

`git commit -S` (или включить `commit.gpgsign`).
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что означает `%G?` равный `N`?

- A) Хорошая подпись
- B) Подписи нет
- C) Плохая подпись
- D) Ключ отозван

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где хранится подпись?

<details><summary>Ответ</summary>

В заголовке `gpgsig` объекта коммита.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какие настройки нужны для SSH-подписи?

- A) `gpg.format=ssh` и `user.signingkey`
- B) Только `user.name`
- C) `core.sshCommand`
- D) `push.default`

<details><summary>Ответ</summary>

**A.** Для проверки ещё `gpg.ssh.allowedSignersFile`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает `merge --verify-signatures`?

<details><summary>Ответ</summary>

Отказывает в слиянии при неподписанных коммитах.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что значит состояние `U`?

- A) Подпись плохая
- B) Подпись верна, но ключ не в списке доверенных
- C) Подписи нет
- D) Подпись просрочена

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как проверить подписанный тег?

<details><summary>Ответ</summary>

`git tag -v имя` (или `git verify-tag`).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что даёт `transfer.fsckObjects`?

<details><summary>Ответ</summary>

Проверку целостности объектов при `fetch` и `push`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Какой код возвращает `verify-commit` на неподписанном коммите?

<details><summary>Ответ</summary>

Ненулевой (в лаборатории — 1).
→ [Базовая теория](basics.ru.md)

</details>

## 11. 🔴 Почему `rebase` ломает подписи?

<details><summary>Ответ</summary>

Создаются новые коммиты с новыми хешами; подпись относится к содержимому старых.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Подписанный коммит с автором Linus: что это доказывает?

- A) Что автор — Linus
- B) Что коммит подписан ключом, а имя в `author` может быть любым
- C) Что код безопасен
- D) Ничего

<details><summary>Ответ</summary>

**B.**
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что проверяет `ssh-keygen -Y verify` в схеме Git?

<details><summary>Ответ</summary>

Подпись по открытым ключам из `allowed_signers`.
→ [Экспертная теория](expert.ru.md)

</details>
