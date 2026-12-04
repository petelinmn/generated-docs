---
title: "Квиз: Настройка логирования"
lang: ru
track: python
kind: recipe
doc: quiz
slug: logging-setup
part: 2
tags: [logging,dictconfig,handlers,json-logging,caplog]
versions: "Python 3.15, structlog 26.1.0"
status: draft
updated: 2026-12-04
---

# Квиз: Настройка логирования

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как правильно получить логгер в модуле?

- A) `print`
- B) `logging.getLogger(__name__)`
- C) `logging.Logger()`
- D) `logging.root`

<details><summary>Ответ</summary>

**B.** Имя модуля образует иерархию.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет логгер с уровнем INFO при `log.debug(...)`?

- A) Ошибку
- B) Запись INFO
- C) Ничего
- D) Запись DEBUG

<details><summary>Ответ</summary>

**C.** Ниже уровня — не выводится.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `log.exception("msg")`?

- A) Поднимает исключение
- B) Завершает программу
- C) Пишет DEBUG
- D) Пишет ERROR с трейсбэком текущего исключения

<details><summary>Ответ</summary>

**D.** Вызывается внутри `except`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему `log.info("x %s", v)`, а не f-строка?

- A) Форматирование откладывается, пока запись не нужна
- B) Так короче
- C) F-строки запрещены
- D) Нет разницы

<details><summary>Ответ</summary>

**A.** При выключенном уровне работа не выполняется.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что должна делать библиотека с логированием?

- A) Писать в файл
- B) Только `getLogger(__name__)` и `NullHandler`
- C) Вызвать `basicConfig`
- D) Задать формат

<details><summary>Ответ</summary>

**B.** Настраивает приложение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем опасен `dictConfig` по умолчанию?

- A) Включает DEBUG
- B) Ничем
- C) Отключает ранее созданные логгеры
- D) Удаляет файлы

<details><summary>Ответ</summary>

**C.** Нужен `disable_existing_loggers: False`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как добавить `request_id` в каждую запись?

- A) Передавать параметром везде
- B) Глобальная переменная
- C) Нельзя
- D) `logging.Filter` с `ContextVar`

<details><summary>Ответ</summary>

**D.** Поле используется в формате.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `QueueHandler` + `QueueListener`?

- A) Запись не блокирует поток на медленном I/O
- B) Шифрование
- C) Ротацию
- D) Сжатие

<details><summary>Ответ</summary>

**A.** Медленную работу делает отдельный поток.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что увидит программа без настройки логирования при `log.info(...)`?

- A) Запись в файл
- B) Ничего: INFO ниже уровня обработчика последней надежды
- C) Запись в stdout
- D) Ошибку

<details><summary>Ответ</summary>

**B.** WARNING и выше идут в stderr.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что произойдёт при `log.info("%d", "x")`?

- A) Ничего
- B) Запись выведена как есть
- C) Traceback в stderr, программа продолжается
- D) Исключение в вызывающем коде

<details><summary>Ответ</summary>

**C.** `logging.raiseExceptions`.
→ [Экспертная теория](expert.ru.md)

</details>
