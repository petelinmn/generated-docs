---
title: "Квиз: Ветки и слияния"
lang: ru
track: git
kind: module
doc: quiz
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Квиз: Ветки и слияния

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое ветка?

- A) Копия всех файлов
- B) Указатель на коммит
- C) Отдельный репозиторий
- D) Список изменений

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что меняет `git merge feature`?

- A) `feature`
- B) Текущую ветку
- C) Обе ветки
- D) Сервер

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как создать ветку и сразу перейти в неё?

<details><summary>Ответ</summary>

`git switch -c имя`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Когда появляется коммит слияния?

- A) Всегда
- B) Когда обе ветки имеют свои коммиты
- C) Только при конфликте
- D) Только с `--squash`

<details><summary>Ответ</summary>

**B.** Иначе по умолчанию происходит fast-forward.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что между `<<<<<<< HEAD` и `=======`?

<details><summary>Ответ</summary>

Версия текущей ветки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему после `merge --squash` команда `git branch -d` отказывается?

<details><summary>Ответ</summary>

Новый коммит не связан с веткой: её коммиты не стали предками `main`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что выведет последняя команда?

```console
$ git merge --squash f3 && git status --short
Automatic merge went well; stopped before committing as requested
Squash commit -- not updating HEAD
A  three.txt
$ git commit -qm "Squash three"
$ git branch -d f3
error: the branch 'f3' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D f3'
hint: Disable this message with "git config set advice.forceDeleteBranch false"
$ git cat-file -p HEAD | grep -c ^parent
1
```

<details><summary>Ответ</summary>

`1`: squash-коммит обычный, с одним родителем.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Выберите верные утверждения

- [ ] A) `-X ours` игнорирует другую ветку целиком
- [ ] B) `-s ours` записывает слияние без изменений из другой ветки
- [ ] C) При rebase «ours» — это ветка, на которую переносят
- [ ] D) `git add` отмечает конфликт разрешённым

<details><summary>Ответ</summary>

**B, C, D.**
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Слияние прошло без конфликтов. Значит ли это, что код работает?

<details><summary>Ключевые пункты ответа</summary>

- нет: Git сравнивает текст;
- смысловые конфликты находят сборка и тесты.

</details>

## 10. 🔴 Вы сделали три коммита в detached HEAD и переключились на `main`. Как их вернуть?

<details><summary>Ответ</summary>

Найти хеш последнего в предупреждении или `git reflog` и выполнить `git branch имя <хеш>`.
→ [Экспертная теория](expert.ru.md)

</details>
