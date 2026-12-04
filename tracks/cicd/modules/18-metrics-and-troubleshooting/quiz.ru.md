---
title: "Квиз: Метрики и диагностика"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 18-metrics-and-troubleshooting
part: 3
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-04
---

# Квиз: Метрики и диагностика

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какие метрики DORA относятся к нестабильности?

- A) Failed deployment recovery time
- B) Change fail rate и deployment rework rate
- C) Deployment frequency и change lead time
- D) Только change fail rate

<details><summary>Ответ</summary>

**B.** Время восстановления — в группе пропускной способности.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что измеряет change lead time?

- A) Время ревью PR
- B) Время от задачи до коммита
- C) Время от коммита до развёртывания в production
- D) Длительность CI

<details><summary>Ответ</summary>

**C.** От системы контроля версий до production.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему длительность конвейера описывают медианой и p90?

- A) Так требует GitHub
- B) Среднее нельзя посчитать
- C) Медиана всегда меньше
- D) Распределение скошено: редкие долгие запуски искажают среднее

<details><summary>Ответ</summary>

**D.** p90 — хвост ожидания.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `echo "::add-mask::$TOKEN"`?

- A) Заменяет значение на `***` в следующих строках лога
- B) Удаляет переменную
- C) Шифрует секрет
- D) Скрывает уже выведенные строки

<details><summary>Ответ</summary>

**A.** Маска не действует назад.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Куда писать Markdown-сводку шага?

- A) В артефакт
- B) В файл `$GITHUB_STEP_SUMMARY`
- C) В `$GITHUB_OUTPUT`
- D) Командой `::notice::`

<details><summary>Ответ</summary>

**B.** До 1 МиБ на шаг.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Лог: `TLS handshake timeout` при `docker push`. Что разумно?

- A) Поднять `timeout-minutes`
- B) Обновить lock-файл
- C) Перезапустить; если повторяется — retry, зеркало, проверка сети
- D) Исправить тест

<details><summary>Ответ</summary>

**C.** Сетевой сбой — внешняя причина.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как получить только логи упавших шагов?

- A) `gh run list --failed`
- B) `gh run rerun --log`
- C) `gh run watch --errors`
- D) `gh run view <id> --log-failed`

<details><summary>Ответ</summary>

**D.** `--log` — полный лог.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как включить debug-логи для одного перезапуска?

- A) `gh run rerun <id> --debug`
- B) `gh run view --debug`
- C) `::debug::on`
- D) Только через секрет

<details><summary>Ответ</summary>

**A.** Постоянно — `ACTIONS_STEP_DEBUG`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что передают в `gh run rerun --job`?

- A) Номер запуска
- B) `databaseId` job из `gh run view --json jobs`
- C) Номер job из URL
- D) Имя job

<details><summary>Ответ</summary>

**B.** Документация предупреждает об этом.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 6 из 30 запусков позеленели со второй попытки. Что это значит?

- A) Не хватает раннеров
- B) Медленный кэш
- C) Заметная нестабильность тестов или инфраструктуры
- D) Всё в порядке

<details><summary>Ответ</summary>

**C.** Считать отдельно и разбирать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Исправили workflow и нажали Re-run. Почему снова падает?

- A) Кэш не сброшен
- B) Нужен `--debug`
- C) GitHub не применил изменения сразу
- D) Перезапуск использует workflow из исходного коммита

<details><summary>Ответ</summary>

**D.** Тот же `GITHUB_SHA`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Шаг печатает содержимое файла из PR со строкой `::add-mask::…`. Чем это опасно и что делать?

- A) Строка выполнится как команда; использовать `::stop-commands::`
- B) Ничем
- C) Лог обрежется
- D) Нужен `--debug`

<details><summary>Ответ</summary>

**A.** Команды распознаются в stdout.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Сколько по умолчанию может выполняться job без `timeout-minutes`?

- A) 24 часа
- B) 360 минут
- C) 60 минут
- D) Без ограничений

<details><summary>Ответ</summary>

**B.** Задавайте лимит явно.
→ [Экспертная теория](expert.ru.md)

</details>
