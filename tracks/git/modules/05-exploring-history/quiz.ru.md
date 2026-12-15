---
title: "Квиз: Изучение истории"
lang: ru
track: git
kind: module
doc: quiz
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Изучение истории

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как показать только последние пять коммитов в одну строку каждый?

- A) `git log --short 5`
- B) `git log --oneline -5`
- C) `git show -5`
- D) `git diff -5`

<details><summary>Ответ</summary>

**B.** `--oneline` сжимает вывод, `-5` ограничивает число коммитов.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `git diff` показывает пустой результат после `git add`. Почему?

<details><summary>Ответ</summary>

Без аргументов команда сравнивает рабочий каталог с индексом, а изменения уже в индексе. Нужен `git diff --staged`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как увидеть файл таким, каким он был три коммита назад?

- A) `git show HEAD~3:файл`
- B) `git log HEAD~3 файл`
- C) `git blame HEAD~3`
- D) `git diff HEAD~3`

<details><summary>Ответ</summary>

**A.** `коммит:путь` выводит содержимое файла в этом коммите.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `git log main..feature`?

<details><summary>Ответ</summary>

Показывает коммиты, которые есть в `feature`, но не в `main`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какой командой посмотреть изменения, которые принесёт ветка, игнорируя то, что появилось в `main` после ответвления?

- A) `git diff main..feature`
- B) `git diff main...feature`
- C) `git log main`
- D) `git show feature`

<details><summary>Ответ</summary>

**B.** Три точки сравнивают с общим предком. Две точки включили бы и обратные изменения из `main`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Вы ищете коммит, где пропала строка `return b - a`. Что использовать?

- A) `git log -S"return b - a"`
- B) `git grep`
- C) `git shortlog`
- D) `git diff --check`

<details><summary>Ответ</summary>

**A.** `-S` находит коммиты, в которых число вхождений строки изменилось.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему `git log -- новый_файл` не показывает историю до переименования?

<details><summary>Ответ</summary>

Переименование не хранится, а вычисляется; `log` по умолчанию его не отслеживает. Нужен `--follow`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `git blame` указывает на коммит «Reformat». Как найти настоящий источник?

<details><summary>Ответ</summary>

`git blame -w` или `--ignore-rev <хеш>`; для команды — `.git-blame-ignore-revs` и `blame.ignoreRevsFile`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Чем `-G` отличается от `-S`?

- A) Ничем
- B) `-G` ищет по регулярному выражению в изменённых строках, `-S` — по числу вхождений строки
- C) `-G` ищет по автору
- D) `-S` ищет по ветке

<details><summary>Ответ</summary>

**B.** Поэтому `-G` находит и коммит, заменивший строку другой, а `-S` — нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как посмотреть историю одной функции?

<details><summary>Ответ</summary>

`git log -L:имя_функции:файл`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что означает `HEAD^2`?

<details><summary>Ответ</summary>

Второй родитель коммита слияния (вершина влитой ветки). У обычного коммита второго родителя нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 `git shortlog -sn` в CI выводит пустоту. Почему?

- A) Нет коммитов
- B) Без tty и без ревизии команда читает stdin
- C) Нужен `--all`
- D) Нужны права администратора

<details><summary>Ответ</summary>

**B.** Передайте `HEAD`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Хранит ли Git информацию о переименовании файла?

<details><summary>Ответ</summary>

Нет. Переименование определяется при сравнении по сходству содержимого (порог 50 % по умолчанию); `R100` в `--name-status` означает точное совпадение.
→ [Экспертная теория](expert.ru.md)

</details>
