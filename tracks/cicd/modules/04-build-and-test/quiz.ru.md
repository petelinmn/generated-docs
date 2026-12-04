---
title: "Квиз: Сборка и тесты в CI"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Квиз: Сборка и тесты в CI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько jobs создаст матрица `os: [ubuntu-latest, windows-latest]`, `python: ["3.12", "3.13"]`?

- A) 8
- B) 4
- C) 2
- D) 1

<details><summary>Ответ</summary>

**B.** Декартово произведение 2 × 2.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Зачем шагу загрузки отчёта `if: always()`?

- A) Чтобы ускорить загрузку
- B) Без него артефакт не создаётся вообще
- C) Чтобы отчёт сохранился и при упавших тестах
- D) Чтобы шаг шёл первым

<details><summary>Ответ</summary>

**C.** После упавшего шага остальные пропускаются, если нет условия.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что из этого — артефакт, а не кэш?

- A) Кэш загрузок pip
- B) Пакеты NuGet между запусками
- C) Скачанный Python в toolcache
- D) JUnit-отчёт конкретного запуска

<details><summary>Ответ</summary>

**D.** Артефакт — результат запуска, кэш — ускорение будущих.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему в матрице версии пишут в кавычках?

- A) YAML читает `3.10` как число 3.1
- B) Так требует GitHub для всех значений
- C) Иначе матрица не раскрывается
- D) Для сортировки jobs

<details><summary>Ответ</summary>

**A.** Подвох из модуля 03.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что даёт `timeout-minutes: 15` у job?

- A) Каждый шаг ограничен 15 секундами
- B) Зависший job прервётся через 15 минут, а не через 360
- C) Job стартует через 15 минут
- D) Кэш живёт 15 минут

<details><summary>Ответ</summary>

**B.** Значение по умолчанию — 360 минут.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Матрица `python: ["3.12", "3.13"]` и `include: [{python: "3.14"}]`. Сколько jobs?

- A) 4
- B) 6
- C) 3
- D) 2

<details><summary>Ответ</summary>

**C.** `3.14` перезаписал бы исходное значение — значит, новая комбинация.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что происходит с другими jobs матрицы при падении одного, если `fail-fast` не задан?

- A) Продолжают работу
- B) Перезапускаются
- C) Ставятся на паузу
- D) Выполняющиеся и ожидающие отменяются

<details><summary>Ответ</summary>

**D.** По умолчанию `fail-fast: true`; act это не воспроизводит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Кэш восстановлен по `restore-keys`. Чему равен `cache-hit`?

- A) `false`
- B) `true`
- C) Пустая строка
- D) Имя ключа

<details><summary>Ответ</summary>

**A.** Третий запуск: `cache-hit=false`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Ключ `deps-Linux-<hash>` уже есть, job изменил файлы в `path`. Что будет с записью?

- A) Создастся дубликат
- B) Не перезапишется: сохранение пропускается
- C) Перезапишется в конце job
- D) Будет удалена

<details><summary>Ответ</summary>

**B.** `Cache hit occurred on the primary key …, not saving cache.`
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как передать собранный `dist/` из job `build` в job `verify`?

- A) Файлы видны автоматически
- B) Через `GITHUB_ENV`
- C) `upload-artifact` в build, `download-artifact` в verify с `needs: build`
- D) Через `outputs`

<details><summary>Ответ</summary>

**C.** Jobs выполняются на разных машинах.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему условие `cache-hit == 'false'` не срабатывает в первом запуске?

- A) Кэш всегда находится
- B) Сравнение регистрозависимо
- C) `cache-hit` — число
- D) При полном промахе `cache-hit` пустой

<details><summary>Ответ</summary>

**D.** Поэтому пишут `!= 'true'`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Job матрицы падает на `upload-artifact@v7` с ошибкой о существующем артефакте. Причина?

- A) Одно имя артефакта во всех jobs матрицы
- B) Не задан `retention-days`
- C) Нет `checkout`
- D) Превышен лимит 10 ГБ

<details><summary>Ответ</summary>

**A.** С v4 артефакты неизменяемы.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Кэш сохранён в ветке `feature-a`. Где его можно восстановить?

- A) Везде после 7 дней
- B) Только в запусках `feature-a`
- C) В `main` и всех ветках
- D) В соседней `feature-c`

<details><summary>Ответ</summary>

**B.** Доступны текущая ветка, ветка по умолчанию и база PR, но не дочерние и соседние.
→ [Экспертная теория](expert.ru.md)

</details>
