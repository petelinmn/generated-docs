---
title: "Квиз: балансировка и прокси"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 10-load-balancing-and-proxies
part: 2
tags: [grpc, load-balancing, proxy, envoy, grpc-web, json-transcoding]
status: draft
updated: 2026-12-16
---

# Квиз: балансировка и прокси

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что напечатал `pick_first`?

- A) Все три по очереди
- B) Ошибки
- C) Случайный порядок
- D) Шесть раз один сервер

<details><summary>Ответ</summary>

**D.** Один субканал.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что напечатал `round_robin`?

- A) Все три сервера по очереди
- B) Шесть раз один сервер
- C) Только два сервера
- D) Ничего

<details><summary>Ответ</summary>

**A.** Чередование; с какого сервера начнётся круг, зависит от порядка подключения.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что распределяет L4?

- A) Поля
- B) Соединения
- C) Вызовы
- D) Сообщения

<details><summary>Ответ</summary>

**B.** Он не видит HTTP/2.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что нужно браузеру?

- A) mTLS
- B) Reflection
- C) gRPC-Web или transcoding
- D) `round_robin`

<details><summary>Ответ</summary>

**C.** Обычный gRPC недоступен.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какой балансировщик видит отдельные вызовы?

- A) L4
- B) DNS-сервер
- C) Коммутатор
- D) L7

<details><summary>Ответ</summary>

**D.** Разбирает HTTP/2.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что даёт headless-сервис?

- A) Адреса всех подов
- B) Один виртуальный IP
- C) TLS
- D) Повторы

<details><summary>Ответ</summary>

**A.** Для клиентской балансировки.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает resolver?

- A) Логирует
- B) Выдаёт адреса
- C) Шифрует
- D) Сериализует

<details><summary>Ответ</summary>

**B.** Первый шаг канала.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему новые поды без нагрузки?

- A) Нет `.proto`
- B) Мал deadline
- C) Соединения уже установлены к старым
- D) Они не поддерживают HTTP/2

<details><summary>Ответ</summary>

**C.** Долгоживущие соединения.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Где остаётся поток?

- A) Чередуется по сообщениям
- B) На балансировщике
- C) На всех сразу
- D) На одном сервере

<details><summary>Ответ</summary>

**D.** Выбор при открытии.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что помогает перераспределить соединения?

- A) Ограничить их время жизни на сервере
- B) Увеличить deadline
- C) Отключить health
- D) Добавить поля

<details><summary>Ответ</summary>

**A.** Клиенты переподключаются.
→ [Экспертная](expert.ru.md)

</details>
