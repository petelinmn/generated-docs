---
title: "Квиз: безопасность"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 08-security
part: 2
tags: [grpc, tls, mtls, authentication, authorization]
status: draft
updated: 2026-12-16
---

# Квиз: безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вернул вызов без токена?

- A) `Unavailable`
- B) `Unauthenticated`
- C) `PermissionDenied`
- D) `OK`

<details><summary>Ответ</summary>

**B.** Токен не прошёл проверку.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернул вызов без клиентского сертификата?

- A) `OK`
- B) `Internal`
- C) `Unavailable`
- D) `Unauthenticated`

<details><summary>Ответ</summary>

**C.** Соединение не установилось.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что удостоверяет mTLS дополнительно?

- A) Только сервер
- B) Базу данных
- C) Схему
- D) Клиента

<details><summary>Ответ</summary>

**D.** Взаимная проверка.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где обычно передают токен?

- A) В метаданных `authorization`
- B) В пути метода
- C) В имени сервиса
- D) В `.proto`

<details><summary>Ответ</summary>

**A.** Заголовок вызова.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Заменяет ли mTLS токен пользователя?

- A) Только без TLS
- B) Нет
- C) Да
- D) Только в Python

<details><summary>Ответ</summary>

**B.** Разные вопросы.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что проверяет `CustomRootTrust`?

- A) Размер ключа
- B) Ничего
- C) Цепочку до своего центра
- D) Только имя файла

<details><summary>Ответ</summary>

**C.** Явное доверие.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Чем плох callback, возвращающий `true`?

- A) Замедляет вызовы
- B) Ломает protobuf
- C) Отключает deadline
- D) Разрешает перехват

<details><summary>Ответ</summary>

**D.** Сервер не проверяется.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что нужно кроме аутентификации?

- A) Авторизация
- B) Сжатие
- C) Reflection
- D) Health check

<details><summary>Ответ</summary>

**A.** Права.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Зачем ALPN?

- A) Балансировать
- B) Выбрать HTTP/2 при TLS
- C) Шифровать метаданные
- D) Проверять токен

<details><summary>Ответ</summary>

**B.** Без TLS его нет.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Когда можно верить заголовку прокси о клиенте?

- A) Никогда не нужно
- B) Если он длинный
- C) Когда обойти прокси нельзя
- D) Всегда

<details><summary>Ответ</summary>

**C.** Иначе подделывается.
→ [Экспертная](expert.ru.md)

</details>
