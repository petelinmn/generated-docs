---
title: "Квиз: Удалённые репозитории"
lang: ru
track: git
kind: module
doc: quiz
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Квиз: Удалённые репозитории

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `git clone`?

- A) Скачивает только последние файлы
- B) Копирует репозиторий с историей и настраивает `origin`
- C) Создаёт ветку на сервере
- D) Отправляет ваш репозиторий

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Меняет ли `git fetch` ваши ветки?

<details><summary>Ответ</summary>

Нет, только отслеживающие ссылки вроде `origin/main`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему `push` отклоняется?

- A) Нет коммитов
- B) На сервере есть коммиты, которых нет у вас
- C) Ветка называется `main`
- D) Не указан тег

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что делает `-u` в `git push -u origin feature`?

<details><summary>Ответ</summary>

Запоминает upstream, чтобы дальше хватало `git push` и `git pull`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Ветку удалили на сервере, а `git branch -r` её показывает. Что выполнить?

<details><summary>Ответ</summary>

`git fetch --prune`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что выведет второй `ls-remote`?

```console
$ git tag -a v1.0 -m "Release 1.0"
$ git push
Everything up-to-date
$ git ls-remote --tags origin
$ git push origin v1.0
To /lab/g/server.git
 * [new tag]         v1.0 -> v1.0
$ git ls-remote --tags origin
d2252d1e0fef7de73e42ec3055ee834f3f427882	refs/tags/v1.0
cf53819515be12dcf2903d2ea6b70401e8107a85	refs/tags/v1.0^{}
```

<details><summary>Ответ</summary>

Ссылку на объект тега и строку с `^{}` — коммит. До явной отправки тега вывод пуст.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выберите верные утверждения о `pull`

- [ ] A) Это `fetch` плюс объединение
- [ ] B) `--rebase` создаёт коммит слияния
- [ ] C) `--ff-only` откажется при расхождении
- [ ] D) Без настройки при расхождении Git просит выбрать способ

<details><summary>Ответ</summary>

**A, C, D.**
→ [Базовая теория](basics.ru.md)

</details>

## 8. 🔴 Найдите ошибку

```bash
git fetch
git push --force-with-lease      # my branch does not contain the new commits
```

<details><summary>Ответ</summary>

После `fetch` проверка сравнивает сервер с только что увиденным и пропускает отправку, стирая чужие коммиты. Нужен `--force-if-includes` или явный ожидаемый хеш.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что означает `+` в `+refs/heads/*:refs/remotes/origin/*`?

<details><summary>Ответ</summary>

Обновлять отслеживающую ссылку, даже если это не перемотка.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему в CI не находится общий предок веток?

<details><summary>Ключевые пункты ответа</summary>

- клон неглубокий (`--depth`);
- старых коммитов нет локально;
- увеличить глубину или `--unshallow`.

</details>
