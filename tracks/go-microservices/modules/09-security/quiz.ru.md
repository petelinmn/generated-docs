---
title: "Квиз: 09 · Безопасность"
lang: ru
track: go-microservices
kind: module
doc: quiz
slug: 09-security
part: 3
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Квиз: 09 · Безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что добавляет mTLS к TLS?

- A) скорость
- B) сертификат клиента
- C) шифрование
- D) токен покупателя

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Отзывы показали верный сертификат, но получили 403. Почему?

- A) сертификат истёк
- B) имя доказано, но права на метод нет
- C) другой центр
- D) нет токена

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какой режим проверяет подпись клиентского сертификата?

- A) `RequireAnyClientCert`
- B) `RequestClientCert`
- C) `RequireAndVerifyClientCert`
- D) `NoClientCert`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Сервис назвал себя в заголовке `X-Service: orders`. Верить?

<details>
<summary>Ответ</summary>


Нет: заголовок напишет любой. Имя берут из проверенного сертификата. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что делает `InsecureSkipVerify: true`?

- A) ускоряет
- B) отключает проверку сервера
- C) отключает шифрование
- D) разрешает старый TLS

<details>
<summary>Ответ</summary>


**B.** Шифрование есть, но неизвестно с кем. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Зачем `WithValidMethods`?

<details>
<summary>Ответ</summary>


Чтобы алгоритм выбирал сервер, а не токен: иначе пройдёт `alg: none`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Токен выдан для сервиса отзывов. Что остановит его в заказах?

- A) подпись
- B) проверка `aud`
- C) срок
- D) mTLS

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Добавлен метод, в списке прав его нет. Что будет?

- A) открыт всем
- B) закрыт всем
- C) паника
- D) открыт заказам

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Когда обновлять сертификат на 24 часа?

<details>
<summary>Ответ</summary>


Примерно через 12 часов: останется запас на сбой центра. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Токен покупателя подделан, сертификат сервиса верен. Что ответить?

<details>
<summary>Ответ</summary>


Отказать целиком, а не считать вызовом от имени сервиса. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `GET /orders/1002` с верным токеном покупателя 7 вернул заказ покупателя 8. Что это?

- A) SSRF
- B) BOLA
- C) CSRF
- D) норма

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему токен не кладут в сообщение очереди?

<details>
<summary>Ответ</summary>


Он истечёт до обработки и будет лежать в брокере. Пишут номер покупателя, право проверяют до записи. → [Экспертная теория](expert.ru.md)


</details>
