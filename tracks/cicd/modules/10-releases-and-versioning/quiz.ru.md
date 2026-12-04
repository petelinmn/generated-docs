---
title: "Квиз: Релизы и версии"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Квиз: Релизы и версии

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Текущая версия `1.4.2`. С прошлого релиза: `fix`, `docs`, `feat(cli)`, `chore`. Какая следующая?

- A) `2.0.0`
- B) `1.5.0`
- C) `1.4.3`
- D) `1.5.3`

<details><summary>Ответ</summary>

**B.** Есть `feat` и нет признака MAJOR — MINOR, PATCH сбрасывается.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какое сообщение коммита даёт MAJOR по Conventional Commits?

- A) `feat: drop Python 3.11 (breaking)`
- B) `fix!drop: Python 3.11`
- C) `feat!: drop Python 3.11`
- D) `major: drop Python 3.11`

<details><summary>Ответ</summary>

**C.** `!` прямо перед двоеточием или футер `BREAKING CHANGE:`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что из этого — корректная версия semver?

- A) `01.6.0`
- B) `1.6`
- C) `v1.6.0`
- D) `2.0.0-rc.1`

<details><summary>Ответ</summary>

**D.** Ведущие нули запрещены, нужны три части, `v` — префикс тега.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем в workflow релиза шаг «тег совпадает с версией в `pyproject.toml`»?

- A) Чтобы не опубликовать пакет с другим номером, чем тег
- B) GitHub требует его для Release
- C) Без него не соберётся пакет
- D) Он обновляет версию в файле

<details><summary>Ответ</summary>

**A.** Сборщик берёт версию из файла, а не из тега.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Почему `contents: write` выдан только job `release`?

- A) Права нельзя задать на workflow
- B) Только он создаёт Release; остальным хватает чтения
- C) Иначе не работает `upload-artifact`
- D) Так требует `gh`

<details><summary>Ответ</summary>

**B.** Минимальные права для каждого job.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает release-please на push в `main`, если release PR ещё не слит?

- A) Ничего
- B) Создаёт новый тег
- C) Обновляет release PR: версию и changelog
- D) Сразу публикует релиз

<details><summary>Ответ</summary>

**C.** Релиз — после слияния PR.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что обязательно для trusted publishing в PyPI из GitHub Actions?

- A) Секрет `PYPI_TOKEN`
- B) Self-hosted раннер
- C) Reusable workflow для публикации
- D) `id-token: write` у job публикации

<details><summary>Ответ</summary>

**D.** Workflow обменивает OIDC-токен на короткоживущий токен PyPI. Из reusable workflow это как раз не работает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как передать `inputs.version` в скрипт `run` безопасно?

- A) Через `env:` и `$VERSION` в скрипте
- B) `${{ inputs.version }}` прямо в `run`
- C) В кавычках `"${{ inputs.version }}"`
- D) Через `toJSON(inputs)`

<details><summary>Ответ</summary>

**A.** Подстановка выражения в текст скрипта — инъекция; кавычки не спасают.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что даёт `"*"` в категориях `.github/release.yml`?

- A) Ошибку конфигурации
- B) Категорию для PR, не попавших в предыдущие
- C) Все PR во всех категориях
- D) Исключение всех PR

<details><summary>Ответ</summary>

**B.** Категории проверяются по порядку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что запрещает неизменяемый релиз?

- A) Создавать новые релизы
- B) Удалять ветку `main`
- C) Перемещать тег и менять или удалять файлы релиза
- D) Редактировать текст релиза

<details><summary>Ответ</summary>

**C.** Название и текст править можно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Job создал тег `v1.5.0` с `GITHUB_TOKEN`. Workflow на `push: tags` не запустился. Почему?

- A) Шаблон `v*.*.*` не подходит
- B) Теги не запускают workflow
- C) Не хватает `actions: write`
- D) События от `GITHUB_TOKEN` не запускают новые workflow

<details><summary>Ответ</summary>

**D.** Нужен токен App или PAT, либо публикация в том же запуске.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 `git describe --tags` в CI: `fatal: No names found`. Что исправить?

- A) `fetch-depth: 0` у `actions/checkout`
- B) `git tag -a` перед describe
- C) Права `contents: write`
- D) Запускать на `windows-latest`

<details><summary>Ответ</summary>

**A.** По умолчанию checkout берёт один коммит без тегов.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 `git tag --sort=v:refname` выдал `v1.0.0`, затем `v1.0.0-rc.1`. Что верно?

- A) Нужен `--sort=-creatordate`
- B) По semver порядок обратный; помогает `versionsort.suffix=-`
- C) Порядок правильный
- D) Теги повреждены

<details><summary>Ответ</summary>

**B.** Pre-release младше релиза.
→ [Экспертная теория](expert.ru.md)

</details>
