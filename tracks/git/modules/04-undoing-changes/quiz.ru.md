---
title: "Квиз: Отмена изменений"
lang: ru
track: git
kind: module
doc: quiz
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Отмена изменений

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая команда убирает файл из индекса, оставляя правки?

- A) `git restore файл`
- B) `git restore --staged файл`
- C) `git clean файл`
- D) `git revert файл`

<details><summary>Ответ</summary>

**B.** `restore файл` затирает правки, `clean` работает с неотслеживаемыми файлами, `revert` — с коммитами.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой режим `reset` уничтожает несохранённые правки?

- A) `--soft`
- B) `--mixed`
- C) `--hard`
- D) все

<details><summary>Ответ</summary>

**C.** Только `--hard` сбрасывает рабочий каталог.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем безопасен `git revert` для общей ветки?

<details><summary>Ответ</summary>

Он добавляет новый коммит и не переписывает историю, поэтому у коллег ничего не расходится.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что покажет `git clean -n`?

- A) Удалит файлы
- B) Покажет, какие неотслеживаемые файлы были бы удалены
- C) Покажет игнорируемые файлы
- D) Удалит каталоги

<details><summary>Ответ</summary>

**B.** Это сухой прогон; без `-d` каталоги не затрагиваются, без `-x` игнорируемые файлы тоже.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Вы сделали `git reset --hard HEAD~1` и поняли, что зря. Как вернуть коммит?

<details><summary>Ответ</summary>

`git reset --hard ORIG_HEAD` или найти коммит в `git reflog` и `git reset --hard HEAD@{n}`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что произойдёт при `git revert HEAD`, если `HEAD` — коммит слияния?

- A) Слияние отменится
- B) Ошибка: нужно указать `-m`
- C) Откатится только последний файл
- D) Создастся ветка

<details><summary>Ответ</summary>

**B.** Git не знает, какого родителя считать основной линией; нужен `-m 1`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Вы откатили слияние ветки `feature` и снова выполнили `git merge feature`. Что получите?

<details><summary>Ответ</summary>

`Already up to date.`: коммит слияния остался в истории. Чтобы вернуть ветку, откатите сам коммит отката.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как отменить три последних коммита одним коммитом?

- A) `git reset --hard HEAD~3`
- B) `git revert -n HEAD~3..HEAD`, затем `git commit`
- C) `git restore HEAD~3`
- D) `git clean -fd`

<details><summary>Ответ</summary>

**B.** `A` перепишет историю, `C` и `D` решают другие задачи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делать, если `git revert` остановился на конфликте?

<details><summary>Ответ</summary>

Решить конфликт, `git add`, `git revert --continue`; либо `git revert --abort`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Можно ли найти содержимое файла, который добавили в индекс и затем сбросили `reset --hard`?

<details><summary>Ответ</summary>

Да, до сборки мусора: `git fsck --lost-found` покажет dangling blob, `git show <хеш>` выведет содержимое.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Чем `reset --keep` отличается от `--hard`?

<details><summary>Ответ</summary>

`--keep` прерывается, если пришлось бы перезаписать файл с локальными правками; `--hard` затирает молча.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `git restore --staged x` падает в только что созданном репозитории?

- A) Нужен флаг `-f`
- B) Нет `HEAD` — не из чего восстанавливать индекс
- C) Файл не отслеживается
- D) Команда запрещена

<details><summary>Ответ</summary>

**B.** Используйте `git rm --cached x`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему `revert` может дать конфликт, хотя «просто отменяет» коммит?

<details><summary>Ответ</summary>

Это трёхстороннее слияние (основа — отменяемый коммит, «их» — его родитель, «наши» — `HEAD`). Если позднее строки менялись, Git не знает, как применить обратное изменение.
→ [Экспертная теория](expert.ru.md)

</details>
