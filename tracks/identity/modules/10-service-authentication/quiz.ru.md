---
title: "Квиз: аутентификация API и сервисов"
lang: ru
track: identity
kind: module
doc: quiz
slug: 10-service-authentication
part: 2
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
status: draft
updated: 2026-12-15
---

# Квиз: аутентификация API и сервисов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как хранить ключи API на сервере?

- A) открытым текстом
- B) только хэш
- C) в журнале
- D) в cookie

<details><summary>Ответ</summary>

**B.** Сохранённое значение не равно ключу.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько раз показывают ключ API?

- A) каждый раз
- B) по запросу
- C) по почте
- D) один раз при создании

<details><summary>Ответ</summary>

**D.** Потом он недоступен.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что привязывает токен к сертификату?

- A) `cnf` с `x5t#S256`
- B) `aud`
- C) `jti`
- D) `nbf`

<details><summary>Ответ</summary>

**A.** Отпечаток SHA-256 сертификата.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какой grant_type у обмена токенов?

- A) `client_credentials`
- B) `authorization_code`
- C) `urn:ietf:params:oauth:grant-type:token-exchange`
- D) `refresh_token`

<details><summary>Ответ</summary>

**C.** RFC 8693.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что заменяет идентичность нагрузки?

- A) пароли пользователей
- B) долгоживущие секреты
- C) TLS
- D) токены доступа

<details><summary>Ответ</summary>

**B.** Платформа выдаёт короткоживущий токен.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что даст украденный токен с `cnf`, если нет закрытого ключа сертификата?

- A) полный доступ
- B) доступ на час
- C) доступ только на чтение
- D) ничего

<details><summary>Ответ</summary>

**D.** Проверено: `stolen token with another cert: False`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему для случайных ключей API достаточно SHA-256?

- A) он шифрует
- B) он медленный
- C) высокая энтропия делает перебор нереальным
- D) его нельзя взломать

<details><summary>Ответ</summary>

**C.** Медленные хэши — для паролей.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает обмен токенов безопаснее передачи токена дальше?

- A) новый токен предназначен следующему получателю и уже по правам
- B) он шифруется
- C) он не истекает
- D) он без подписи

<details><summary>Ответ</summary>

**A.** Передача исходного токена расширяет доверие.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Почему плох «один общий ключ»?

- A) слишком короткий
- B) нельзя отозвать у одного сервиса и нет аудита
- C) слишком длинный
- D) он не работает по TLS

<details><summary>Ответ</summary>

**B.** Нужна отдельная идентичность.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Какой срок у проецируемого токена Kubernetes по умолчанию?

- A) 10 минут
- B) сутки
- C) один час
- D) бессрочный

<details><summary>Ответ</summary>

**C.** Минимум 600 секунд.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Какое утверждение указывает получателя проецируемого токена?

- A) `sub`
- B) `iat`
- C) `jti`
- D) `aud` (поле `audience` тома)

<details><summary>Ответ</summary>

**D.** Получатель проверяет свой идентификатор.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Должен ли обмен токенов расширять права?

- A) нет, только сужать и по политике
- B) да, всегда
- C) да, для админов
- D) только для refresh

<details><summary>Ответ</summary>

**A.** Иначе обмен — способ эскалации.
→ [Экспертная](expert.ru.md)

</details>
