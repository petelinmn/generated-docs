---
title: "Квиз: structlog"
lang: ru
track: python
kind: library
doc: quiz
slug: structlog
part: 2
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: structlog

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что возвращает `log.bind(a=1)`?

- A) `None`
- B) Новый логгер с контекстом; старый не меняется
- C) Тот же логгер, изменённый
- D) Словарь

<details><summary>Ответ</summary>

**B.** Поэтому результат нужно присвоить.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое `event` в `log.info("user_login", user="ann")`?

- A) Контекст
- B) Имя логгера
- C) Первый аргумент — имя события
- D) Уровень

<details><summary>Ответ</summary>

**C.** Поля — именованные аргументы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где в конвейере должен стоять `JSONRenderer`?

- A) Первым
- B) Где угодно
- C) Его не нужно ставить
- D) Последним

<details><summary>Ответ</summary>

**D.** Он превращает словарь в строку.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `make_filtering_bound_logger(logging.INFO)`?

- A) Отбрасывает записи ниже INFO
- B) Включает JSON
- C) Пишет в файл
- D) Добавляет время

<details><summary>Ответ</summary>

**A.** `debug` не печатается.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как попасть полям запроса во все логи без передачи логгера?

- A) Нельзя
- B) `bind_contextvars` + `merge_contextvars`
- C) Глобальная переменная
- D) `log.new()`

<details><summary>Ответ</summary>

**B.** `contextvars` работают и в async.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как отбросить запись в процессоре?

- A) `return {}`
- B) `del event_dict`
- C) `raise structlog.DropEvent`
- D) `return None`

<details><summary>Ответ</summary>

**C.** Другие варианты ломают конвейер.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как тестировать, что функция залогировала событие?

- A) Читать stdout
- B) `mock.patch("print")`
- C) Нельзя
- D) `with capture_logs() as logs:`

<details><summary>Ответ</summary>

**D.** Уровень — в поле `log_level`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `ProcessorFormatter`?

- A) Единый формат для structlog и обычного `logging`
- B) Ускорение
- C) Ротацию файлов
- D) Сжатие

<details><summary>Ответ</summary>

**A.** `foreign_pre_chain` — для чужих записей.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что будет, если `merge_contextvars` стоит не первым?

- A) Контекст очистится
- B) Поля контекста могут не попасть в вывод (рендерер уже отработал)
- C) Ничего
- D) Ошибка при старте

<details><summary>Ответ</summary>

**B.** Порядок процессоров важен.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему поля прошлого запроса могут оказаться в логах следующего?

- A) Из-за JSON
- B) Из-за `bind`
- C) Не вызван `clear_contextvars()` на входе запроса
- D) Баг Python

<details><summary>Ответ</summary>

**C.** В потоках и пулах контекст переживает запрос.
→ [Экспертная теория](expert.ru.md)

</details>
