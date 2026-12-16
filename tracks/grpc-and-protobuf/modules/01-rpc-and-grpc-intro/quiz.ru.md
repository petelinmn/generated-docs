---
title: "Квиз: RPC и gRPC"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
status: draft
updated: 2026-12-16
---

# Квиз: RPC и gRPC

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 На каком протоколе работает gRPC?

- A) HTTP/2
- B) HTTP/1.0
- C) AMQP
- D) SMTP

<details><summary>Ответ</summary>

**A.** Мультиплексирование и потоки берутся из HTTP/2.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где описывается контракт?

- A) В заголовке ответа
- B) В файле `.proto`
- C) В комментариях к коду
- D) В URL

<details><summary>Ответ</summary>

**B.** Из него генерируется код.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какой HTTP-метод использует вызов?

- A) Зависит от имени метода
- B) `CONNECT`
- C) `POST`
- D) `GET`

<details><summary>Ответ</summary>

**C.** Это видно в выводе сервера.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как выглядит путь вызова?

- A) `/api/метод`
- B) `/?method=Метод`
- C) `/Метод.proto`
- D) `/пакет.Сервис/Метод`

<details><summary>Ответ</summary>

**D.** Пакет и сервис берутся из `.proto`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему protobuf меньше JSON?

- A) Передаются номера полей вместо имён
- B) Всегда включено сжатие gzip
- C) Отбрасываются значения
- D) Строки не передаются

<details><summary>Ответ</summary>

**A.** Имена есть только в схеме.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что нужно браузеру?

- A) Ничего
- B) gRPC-Web или прокси с transcoding
- C) Только HTTPS
- D) Обычный `fetch` к gRPC-серверу

<details><summary>Ответ</summary>

**B.** Браузер не даёт нужного контроля над HTTP/2.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что даёт генерация кода?

- A) Базу данных
- B) Тесты
- C) Типизированные клиент и заготовку сервера
- D) Готовую бизнес-логику

<details><summary>Ответ</summary>

**C.** Логику пишете вы.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чего не убирает RPC по сравнению с локальным вызовом?

- A) Необходимости в типах
- B) Имён методов
- C) Параметров
- D) Сетевых отказов и задержек

<details><summary>Ответ</summary>

**D.** Поэтому нужны deadline.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему статус идёт в trailers?

- A) Итог потокового ответа известен в конце
- B) Заголовки запрещены
- C) Так меньше TLS
- D) Из-за JSON

<details><summary>Ответ</summary>

**A.** Статус отправляется после данных.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что неверно мониторить только по HTTP-кодам?

- A) Прокси не видит запросы
- B) Ошибки gRPC приходят с HTTP 200
- C) Коды не передаются вовсе
- D) gRPC всегда отдаёт 500

<details><summary>Ответ</summary>

**B.** Нужен `grpc-status`.
→ [Экспертная](expert.ru.md)

</details>
