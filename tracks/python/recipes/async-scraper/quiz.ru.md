---
title: "Квиз: Асинхронный скрейпер"
lang: ru
track: python
kind: recipe
doc: quiz
slug: async-scraper
part: 2
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-04
---

# Квиз: Асинхронный скрейпер

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему для скрейпинга подходит asyncio?

- A) Он запрещает потоки
- B) Задача ждёт сеть, а не процессор
- C) asyncio ускоряет процессор
- D) Он обходит GIL для расчётов

<details><summary>Ответ</summary>

**B.** Ожидание ввода-вывода можно перекрывать.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько `AsyncClient` нужно приложению?

- A) Один на страницу
- B) Два
- C) Один на всё приложение
- D) Один на запрос

<details><summary>Ответ</summary>

**C.** Переиспользуются соединения.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `asyncio.gather(a(), b())`?

- A) Результат первого завершившегося
- B) `None`
- C) Генератор
- D) Список результатов в порядке аргументов

<details><summary>Ответ</summary>

**D.** Не в порядке завершения.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему `requests.get` внутри корутины — плохо?

- A) Блокирует весь event loop
- B) Он не работает
- C) Он медленнее в 2 раза
- D) Он запрещён

<details><summary>Ответ</summary>

**A.** Пока он ждёт, остальные задачи стоят.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чем ограничить число одновременных запросов?

- A) `async.limit(N)`
- B) `asyncio.Semaphore(N)`
- C) `time.sleep(N)`
- D) `gather(N)`

<details><summary>Ответ</summary>

**B.** Корутины ждут на входе в `async with`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какую ошибку не стоит повторять?

- A) Тайм-аут соединения
- B) Обрыв соединения
- C) `404 Not Found`
- D) `503`

<details><summary>Ответ</summary>

**C.** Страница не появится от повтора.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `TaskGroup` при ошибке в одной задаче?

- A) Игнорирует ошибку
- B) Повторяет задачу
- C) Ничего
- D) Отменяет остальные и поднимает `ExceptionGroup`

<details><summary>Ответ</summary>

**D.** Поэтому ошибки страниц ловят внутри задачи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем и `httpx.Timeout`, и `asyncio.timeout`?

- A) Сетевые тайм-ауты и общий срок операции — разные защиты
- B) Это одно и то же
- C) Для разных ОС
- D) Для логов

<details><summary>Ответ</summary>

**A.** Медленный сервер не нарушает сетевые тайм-ауты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что будет, если воркер не вызовет `task_done()` при исключении?

- A) Программа упадёт
- B) `queue.join()` зависнет
- C) Ничего
- D) Очередь очистится

<details><summary>Ответ</summary>

**B.** Нужен `try/finally`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что должно быть базой для `urljoin` после редиректа?

- A) Адрес главной страницы
- B) Любой
- C) Адрес ответа (`response.url`)
- D) Адрес запроса

<details><summary>Ответ</summary>

**C.** Относительные ссылки считаются от итогового адреса.
→ [Экспертная теория](expert.ru.md)

</details>
