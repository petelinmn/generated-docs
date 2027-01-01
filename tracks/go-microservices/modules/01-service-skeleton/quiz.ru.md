---
title: "Квиз: 01 · Каркас сервиса"
lang: ru
track: go-microservices
kind: module
doc: quiz
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Квиз: 01 · Каркас сервиса

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `STOCK_URL` не задан. Когда сервис должен об этом сообщить?

- A) при первом заказе
- B) при запуске, и выйти
- C) раз в минуту в журнале
- D) никогда, взять `localhost`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 База не отвечает. Что вернёт `/livez`?

- A) 200: процесс жив
- B) 503
- C) 500
- D) ничего

<details>
<summary>Ответ</summary>


**A.** Перезапуск сервиса базу не починит. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что делает `Shutdown` с запросом, который уже выполняется?

- A) обрывает
- B) ждёт до срока контекста
- C) повторяет
- D) передаёт соседу

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Найдите ошибку: `<-ctx.Done(); server.Shutdown(ctx)`.

<details>
<summary>Ответ</summary>


`ctx` уже отменён: `Shutdown` вернётся немедленно. Нужен новый контекст со сроком. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем `LoadConfig` получает `getenv` параметром?

<details>
<summary>Ответ</summary>


Чтобы проверить разбор тестом без изменения окружения процесса. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Потребитель сообщений упал, HTTP работает. Что сделать?

- A) ничего
- B) остановить весь сервис
- C) скрыть ошибку
- D) вернуть 500 на все запросы

<details>
<summary>Ответ</summary>


**B.** Перезапуск вернёт обе части. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что запрещает папка `internal/`?

<details>
<summary>Ответ</summary>


Импорт её пакетов из других модулей: компилятор не соберёт. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем опасна общая библиотека с правилами заказа?

<details>
<summary>Ответ</summary>


Сервисы придётся обновлять вместе, независимость пропадёт. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Где взять номер версии в работающей программе?

- A) из имени файла
- B) из переменной, заданной `-ldflags -X`, или `ReadBuildInfo`
- C) из времени запуска
- D) из `go.mod`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Что закрывают раньше: базу или HTTP-сервер?

<details>
<summary>Ответ</summary>


HTTP-сервер: пока идут запросы, база нужна. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Контейнер с `CMD ./orders` не реагирует на остановку. Почему?

- A) Go не поддерживает SIGTERM
- B) сигнал получает оболочка `sh`
- C) порт занят
- D) нужен SIGINT

<details>
<summary>Ответ</summary>


**B.** Запускайте программу напрямую: `["/orders"]`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Отчёт идёт пять минут, на остановку дано 20 секунд. Как сообщить обработчику?

<details>
<summary>Ответ</summary>


Отменить `BaseContext` сервера; `Shutdown` сам контекст запросов не отменяет. → [Экспертная теория](expert.ru.md)


</details>
