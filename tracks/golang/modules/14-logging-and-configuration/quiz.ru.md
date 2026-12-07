---
title: "Квиз: 14 · Логи и конфигурация"
lang: ru
track: golang
kind: module
doc: quiz
slug: 14-logging-and-configuration
part: 2
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-07
---

# Квиз: 14 · Логи и конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `logger.Info("x", "id")` выведет:

- A) Панику
- B) Атрибут `!BADKEY=id`
- C) `id=""`
- D) Ошибку компиляции

<details><summary>Ответ</summary>

**B.** Значения не хватает.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `app file.txt -v`: флаг `-v`:

- A) Вызывает ошибку
- B) Заменяет `file.txt`
- C) Не разобран
- D) Разобран

<details><summary>Ответ</summary>

**C.** Разбор уже остановился.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `os.Getenv` для отсутствующей переменной:

- A) Ошибка
- B) Паника
- C) `nil`
- D) Пустая строка

<details><summary>Ответ</summary>

**D.** Для различения есть `LookupEnv`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Менять уровень логов без перезапуска:

- A) `slog.LevelVar`
- B) `slog.LevelInfo = 1`
- C) Новый `os.Stdout`
- D) `flag.Parse` повторно

<details><summary>Ответ</summary>

**A.** Обработчик читает переменную при каждой записи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Обёртка обработчика без `WithAttrs` после `With`:

- A) Не компилируется
- B) Теряет своё поведение
- C) Паникует
- D) Работает как раньше

<details><summary>Ответ</summary>

**B.** Возвращается внутренний обработчик.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `-X main.version=1.2` задаёт:

- A) Переменную окружения
- B) Версию модуля
- C) Строковую переменную при линковке
- D) Константу

<details><summary>Ответ</summary>

**C.** Константы так не меняются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем передавать `getenv` параметром?

- A) Это быстрее
- B) `os.Getenv` небезопасен для горутин
- C) Так требует `flag`
- D) Тестировать без изменения окружения

<details><summary>Ответ</summary>

**D.** Окружение — глобальное состояние.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Куда сервису в контейнере писать логи?

- A) В stdout
- B) В файл в образе
- C) В переменную окружения
- D) В `/tmp` и ротировать самому

<details><summary>Ответ</summary>

**A.** Сбор делает платформа.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `CGO_ENABLED=0` нужен, чтобы:

- A) Включить `-race`
- B) Получить статический файл без C
- C) Отключить сборщик мусора
- D) Ускорить горутины

<details><summary>Ответ</summary>

**B.** Детектору гонок, наоборот, cgo нужен.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Секрет в конфигурации лучше:

- A) Вшить через `-ldflags`
- B) Положить в образ
- C) Передавать извне и не логировать
- D) Хранить в коде

<details><summary>Ответ</summary>

**C.** Всё вшитое можно извлечь.
→ [Экспертная теория](expert.ru.md)

</details>
