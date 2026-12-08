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
updated: 2026-12-08
---

# Квиз: 14 · Логи и конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Уровень `slog` по умолчанию:

- A) Error
- B) Info
- C) Debug
- D) Warn

<details><summary>Ответ</summary>

**B.** Debug не выводится.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `logger.Info("x", "id")` выведет:

- A) Ошибку компиляции
- B) Панику
- C) Атрибут `!BADKEY=id`
- D) `id=""`

<details><summary>Ответ</summary>

**C.** Значения не хватает.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `app file.txt -v`: флаг `-v`:

- A) Разобран
- B) Вызывает ошибку
- C) Заменяет `file.txt`
- D) Не разобран

<details><summary>Ответ</summary>

**D.** Разбор уже остановился.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `os.Getenv` для отсутствующей переменной:

- A) Пустая строка
- B) Ошибка
- C) Паника
- D) `nil`

<details><summary>Ответ</summary>

**A.** Для различения есть `LookupEnv`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Менять уровень логов без перезапуска:

- A) `flag.Parse` повторно
- B) `slog.LevelVar`
- C) `slog.LevelInfo = 1`
- D) Новый `os.Stdout`

<details><summary>Ответ</summary>

**B.** Обработчик читает переменную при каждой записи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Обёртка обработчика без `WithAttrs` после `With`:

- A) Работает как раньше
- B) Не компилируется
- C) Теряет своё поведение
- D) Паникует

<details><summary>Ответ</summary>

**C.** Возвращается внутренний обработчик.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `-X main.version=1.2` задаёт:

- A) Константу
- B) Переменную окружения
- C) Версию модуля
- D) Строковую переменную при линковке

<details><summary>Ответ</summary>

**D.** Константы так не меняются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем передавать `getenv` параметром?

- A) Тестировать без изменения окружения
- B) Это быстрее
- C) `os.Getenv` небезопасен для горутин
- D) Так требует `flag`

<details><summary>Ответ</summary>

**A.** Окружение — глобальное состояние.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Куда сервису в контейнере писать логи?

- A) В `/tmp` и ротировать самому
- B) В stdout
- C) В файл в образе
- D) В переменную окружения

<details><summary>Ответ</summary>

**B.** Сбор делает платформа.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `CGO_ENABLED=0` нужен, чтобы:

- A) Ускорить горутины
- B) Включить `-race`
- C) Получить статический файл без C
- D) Отключить сборщик мусора

<details><summary>Ответ</summary>

**C.** Детектору гонок, наоборот, cgo нужен.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Секрет в конфигурации лучше:

- A) Хранить в коде
- B) Вшить через `-ldflags`
- C) Положить в образ
- D) Передавать извне и не логировать

<details><summary>Ответ</summary>

**D.** Всё вшитое можно извлечь.
→ [Экспертная теория](expert.ru.md)

</details>
