---
title: "Квиз: Управление конфигурацией"
lang: ru
track: python
kind: recipe
doc: quiz
slug: config-management
part: 2
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-04
---

# Квиз: Управление конфигурацией

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где хранить адрес базы и ключи по 12-factor?

- A) В `README`
- B) В переменных окружения
- C) В коде
- D) В репозитории

<details><summary>Ответ</summary>

**B.** Один артефакт — разные окружения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как поле `workers` с `env_prefix="APP_"` читается из окружения?

- A) `workers`
- B) `APP.workers`
- C) `APP_WORKERS`
- D) `WORKERS_APP`

<details><summary>Ответ</summary>

**C.** Префикс + имя поля.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что будет при отсутствии обязательной настройки?

- A) `None`
- B) Пустая строка
- C) Ничего
- D) `ValidationError` при создании `Settings()`

<details><summary>Ответ</summary>

**D.** Быстрый отказ при старте.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Нужно ли коммитить `.env` с секретами?

- A) Нет, в `.gitignore`
- B) Да
- C) Только в приватный репозиторий
- D) Только по средам

<details><summary>Ответ</summary>

**A.** Храните `.env.example` без секретов.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что приоритетнее: переменная окружения или `.env`?

- A) Зависит от ОС
- B) Переменная окружения
- C) `.env`
- D) Одинаково

<details><summary>Ответ</summary>

**B.** Аргументы конструктора выше обоих.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как передать `db.port` через окружение?

- A) Нельзя
- B) `APP_DB_PORT` всегда
- C) `env_nested_delimiter="__"` и `APP_DB__PORT`
- D) `APP_DB.PORT`

<details><summary>Ответ</summary>

**C.** Разделитель задаётся явно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `SecretStr`?

- A) Шифрует значение
- B) Хранит в файле
- C) Ускоряет
- D) Скрывает значение в `repr`/логах

<details><summary>Ответ</summary>

**D.** Читать — через `get_secret_value()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему `Settings()` падает с `extra_forbidden` при чужих ключах в `.env`?

- A) `extra="forbid"` по умолчанию
- B) Баг
- C) Нет префикса
- D) Старый Python

<details><summary>Ответ</summary>

**A.** Лечится `extra="ignore"`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Как избежать значений прошлого теста при `lru_cache` на `get_settings`?

- A) Перезапускать Python
- B) `get_settings.cache_clear()` в фикстуре
- C) Не использовать тесты
- D) `del settings`

<details><summary>Ответ</summary>

**B.** Кэш живёт в процессе.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что делает `APP_TOKEN=""` без `env_ignore_empty`?

- A) Ошибка
- B) Удаляет поле
- C) Задаёт пустую строку вместо значения по умолчанию
- D) Берёт значение по умолчанию

<details><summary>Ответ</summary>

**C.** Пустая строка — тоже значение.
→ [Экспертная теория](expert.ru.md)

</details>
