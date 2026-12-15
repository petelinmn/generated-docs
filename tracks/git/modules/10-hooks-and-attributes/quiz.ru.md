---
title: "Квиз: Хуки и атрибуты"
lang: ru
track: git
kind: module
doc: quiz
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Хуки и атрибуты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где лежат хуки по умолчанию?

- A) `.git/hooks`
- B) `.githooks`
- C) `~/.gitconfig`
- D) `hooks/` в корне проекта

<details><summary>Ответ</summary>

**A.** `.githooks` — частое имя общей папки, но Git сам её не использует без `core.hooksPath`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что должен вернуть `pre-commit`, чтобы остановить коммит?

<details><summary>Ответ</summary>

Ненулевой код возврата, а причину вывести в stderr.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Передаются ли хуки при `git clone`?

- A) Да
- B) Нет, только образцы
- C) Только серверные
- D) Только `pre-commit`

<details><summary>Ответ</summary>

**B.** Поэтому для команды нужен `core.hooksPath` и папка в репозитории.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `* text=auto` в `.gitattributes`?

<details><summary>Ответ</summary>

Git сам определяет текстовые файлы и хранит их с `LF`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как пропустить `pre-commit` для одного коммита?

- A) `git commit --force`
- B) `git commit --no-verify`
- C) `git commit -x`
- D) Удалить хук

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Хук написан, исполняемый бит снят. Что произойдёт?

<details><summary>Ответ</summary>

Git проигнорирует хук и покажет подсказку (`The ... hook was ignored because it's not set as executable`).
→ [Базовая теория](basics.ru.md)

</details>

## 7. 🟡 Что показывает `git ls-files --eol`?

- A) Права файлов
- B) Концы строк в индексе, рабочем каталоге и действующий атрибут
- C) Размеры
- D) Авторов

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что получает `pre-push` на stdin?

<details><summary>Ответ</summary>

Строки `<локальная ссылка> <хеш> <удалённая ссылка> <хеш>` для каждой отправляемой ссылки; в аргументах имя и адрес remote.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как исключить каталог `tests/` из `git archive`?

<details><summary>Ответ</summary>

`tests/ export-ignore` в `.gitattributes`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 После добавления `* text=auto` в репозитории остались файлы с CRLF. Как привести их в порядок?

<details><summary>Ответ</summary>

`git add --renormalize .` и отдельный коммит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Чем `binary` отличается от `-diff`?

<details><summary>Ответ</summary>

`binary` = `-diff -merge -text`: ещё и запрет автослияния и нормализации; `-diff` отключает только построчный diff.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `merge=ours` в `.gitattributes` ничего не делает?

- A) Опечатка в имени
- B) Не определён драйвер `merge.ours.driver`
- C) Он работает только на сервере
- D) Он устарел

<details><summary>Ответ</summary>

**B.** Драйвер надо задать в конфигурации.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Как обеспечить обязательность проверки, которую можно обойти `--no-verify`?

<details><summary>Ответ</summary>

Продублировать её на сервере: серверный хук `pre-receive`, защита ветки и проверки в CI.
→ [Экспертная теория](expert.ru.md)

</details>
