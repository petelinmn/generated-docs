---
title: "Квиз: операции PKI"
lang: ru
track: infrastructure-security
kind: module
doc: quiz
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
status: draft
updated: 2026-12-15
---

# Квиз: операции PKI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое корневой CA?

- A) любой сервер
- B) клиент
- C) якорь доверия, самоподписанный сертификат
- D) пароль

<details><summary>Ответ</summary>

**C.** `CA:TRUE`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что проверяет клиент по SAN?

- A) имя узла
- B) срок
- C) размер
- D) язык

<details><summary>Ответ</summary>

**A.** `hostname mismatch`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что даёт `-attime` в `openssl verify`?

- A) ускорение
- B) новый ключ
- C) шифрование
- D) проверку на заданный момент

<details><summary>Ответ</summary>

**D.** Имитация истечения.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что значит mTLS?

- A) один сертификат
- B) взаимная аутентификация сертификатами
- C) без шифрования
- D) только сервер

<details><summary>Ответ</summary>

**B.** Обе стороны.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Какая авария самая частая?

- A) сбой диска
- B) сбой сети
- C) истёкший сертификат
- D) сбой питания

<details><summary>Ответ</summary>

**C.** Нужен мониторинг сроков.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Где хранить корневой ключ?

- A) в репозитории
- B) офлайн или в HSM
- C) на сервере
- D) в чате

<details><summary>Ответ</summary>

**B.** Редкое использование.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Зачем короткие сроки?

- A) чтобы чаще платить
- B) для красоты
- C) для скорости
- D) утечка и отзыв теряют значение

<details><summary>Ответ</summary>

**D.** Автоматизация обязательна.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает cert-manager?

- A) выпускает и продлевает сертификаты
- B) хранит пароли
- C) сканирует образы
- D) строит сети

<details><summary>Ответ</summary>

**A.** `Certificate`, `Issuer`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Почему CRL/OCSP ненадёжны?

- A) слишком быстрые
- B) слишком большие
- C) клиенты применяют их непоследовательно
- D) нет

<details><summary>Ответ</summary>

**C.** Короткие сроки надёжнее.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что надо мониторить?

- A) цвет
- B) сроки всех сертификатов и цепочек
- C) только корень
- D) ничего

<details><summary>Ответ</summary>

**B.** Включая промежуточные.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что означал alert 116 в примере?

- A) неверный пароль
- B) сеть недоступна
- C) истёк срок
- D) нужен клиентский сертификат

<details><summary>Ответ</summary>

**D.** `certificate required`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что разделяют `serverAuth` и `clientAuth`?

- A) роли сертификата
- B) сроки
- C) имена
- D) алгоритмы

<details><summary>Ответ</summary>

**A.** При строгой проверке.
→ [Экспертная](expert.ru.md)

</details>
