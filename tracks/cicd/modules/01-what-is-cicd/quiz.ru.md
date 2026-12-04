---
title: "Квиз: Что такое CI/CD"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Квиз: Что такое CI/CD

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем continuous delivery отличается от continuous deployment?

- A) Deployment не запускает тесты
- B) В delivery выпуск — ручное решение, в deployment — автоматический
- C) Delivery — только тесты, deployment — только сборка
- D) Это синонимы

<details><summary>Ответ</summary>

**B.** Обе практики требуют зелёной сборки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что останавливает конвейер?

- A) Предупреждение линтера в логе
- B) Длинный лог
- C) Ненулевой код выхода шага
- D) Любой вывод в stderr

<details><summary>Ответ</summary>

**C.** `0` — успех, остальное — провал.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем `set -euo pipefail` в скрипте конвейера?

- A) Ускорить скрипт
- B) Скрыть вывод
- C) Включить отладку
- D) Остановиться на первой ошибке, включая ошибки в пайпах

<details><summary>Ответ</summary>

**D.** Иначе ошибка посередине пройдёт незамеченной.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где хранится конвейер GitHub Actions?

- A) В `.github/workflows/*.yml` в репозитории
- B) В настройках сервера CI
- C) В Wiki
- D) Только в веб-интерфейсе

<details><summary>Ответ</summary>

**A.** Конвейер — код и проходит ревью.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что такое артефакт сборки?

- A) Конфигурация раннера
- B) Результат сборки: архив, пакет, образ
- C) Лог сборки
- D) Исходный код

<details><summary>Ответ</summary>

**B.** Артефакт продвигается по окружениям.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Почему нельзя пересобирать артефакт для production?

- A) GitHub запрещает
- B) Сломается кэш
- C) Получится не тот артефакт, что проверили на staging
- D) Это дольше

<details><summary>Ответ</summary>

**C.** Принцип «собрать один раз».
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как jobs на разных раннерах передают файл?

- A) Через общую папку раннера
- B) Через переменную окружения
- C) Никак
- D) Через артефакт: upload-artifact → download-artifact

<details><summary>Ответ</summary>

**D.** Каждый job — на чистой машине.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что даёт feature flag в trunk-based development?

- A) Сливать незаконченный код, не включая его
- B) Отключает CI
- C) Создаёт ветку
- D) Ускоряет тесты

<details><summary>Ответ</summary>

**A.** Выпуск отделён от включения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Какой порядок проверок даёт самую быструю обратную связь?

- A) Порядок не важен
- B) Линтер → юнит-тесты → интеграционные → сборка → развёртывание
- C) Развёртывание → тесты
- D) Интеграционные → линтер

<details><summary>Ответ</summary>

**B.** Дешёвое — первым.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Почему в примере первая версия проверки сумм упала?

- A) Неверный SHA
- B) Нет прав
- C) В `SHA256SUMS` попал путь `dist/…`, а файл лежал в корне
- D) act сломан

<details><summary>Ответ</summary>

**C.** Исправление — `cd dist` перед `sha256sum`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Тест упал, а job зелёный. Возможная причина?

- A) Тест слишком быстрый
- B) Раннер на Linux
- C) Нет кэша
- D) Код выхода подавлен, например `|| true`

<details><summary>Ответ</summary>

**D.** Так же действуют `continue-on-error` и пайп без `pipefail`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Локально на Windows тест проходит, в CI на Linux — `FileNotFoundError`. Причина?

- A) Регистр в имени файла
- B) Кодировка
- C) Версия Python
- D) Нет сети

<details><summary>Ответ</summary>

**A.** Linux различает `Data.txt` и `data.txt`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему в act шаг видит файл, которого нет в коммите?

- A) Это ошибка Docker
- B) Checkout в act копирует рабочую папку
- C) act делает git pull
- D) Файл в кэше GitHub

<details><summary>Ответ</summary>

**B.** На GitHub тот же шаг упадёт.
→ [Экспертная теория](expert.ru.md)

</details>
