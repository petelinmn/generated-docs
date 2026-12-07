---
title: "Квиз: Trivy"
lang: ru
track: kubernetes
kind: library
doc: quiz
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Квиз: Trivy

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой командой просканировать образ?

- A) `trivy check NAME`
- B) `trivy image NAME`
- C) `trivy scan NAME`
- D) `trivy docker NAME`

<details><summary>Ответ</summary>

**B.** Подкоманда задаёт тип цели.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что проверяет `trivy config`?

- A) Производительность
- B) Сеть кластера
- C) Ошибки конфигурации в IaC и манифестах
- D) Только уязвимости пакетов

<details><summary>Ответ</summary>

**C.** Уязвимости — `image` и `fs`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как показать только серьёзные находки?

- A) `--level 4`
- B) `--only-bad`
- C) `--min HIGH`
- D) `--severity HIGH,CRITICAL`

<details><summary>Ответ</summary>

**D.** Перечисляются нужные уровни.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `trivy fs .`?

- A) Сканирует файлы проекта, включая lock-файлы
- B) Проверяет файловую систему узла кластера
- C) Форматирует диск
- D) Собирает образ

<details><summary>Ответ</summary>

**A.** `fs` — файловая цель.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что произойдёт в CI без `--exit-code`, если найдены CRITICAL?

- A) Отчёт не создастся
- B) Шаг завершится успешно
- C) Шаг упадёт
- D) Образ удалится

<details><summary>Ответ</summary>

**B.** Код возврата по умолчанию 0.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Где объявляют принятые исключения?

- A) `.gitignore`
- B) `trivy.lock`
- C) `.trivyignore`
- D) `.dockerignore`

<details><summary>Ответ</summary>

**C.** С комментарием-обоснованием.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `--ignore-unfixed`?

- A) Исправляет их
- B) Понижает серьёзность
- C) Отключает проверку секретов
- D) Скрывает уязвимости без исправления

<details><summary>Ответ</summary>

**D.** Риск при этом остаётся.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Почему тот же образ даёт разные отчёты в разные дни?

- A) Обновляется база уязвимостей
- B) Образ меняется сам
- C) Случайность сканера
- D) Меняется Docker

<details><summary>Ответ</summary>

**A.** База обновляется регулярно.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что значит «0 находок» для статического бинарника в `scratch`?

- A) Образ пустой
- B) Мало данных для анализа, а не гарантия безопасности
- C) Образ полностью безопасен
- D) Trivy не работает

<details><summary>Ответ</summary>

**B.** Нет пакетной базы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Секрет добавлен в слое 2 и удалён в слое 3. Он доступен?

- A) Только root
- B) Только до первого запуска
- C) Да, в слое 2
- D) Нет

<details><summary>Ответ</summary>

**C.** Слои неизменяемы.
→ [Экспертная теория](expert.ru.md)

</details>
