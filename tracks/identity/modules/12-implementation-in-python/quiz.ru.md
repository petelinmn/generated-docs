---
title: "Квиз: реализация на Python"
lang: ru
track: identity
kind: module
doc: quiz
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
status: draft
updated: 2026-12-15
---

# Квиз: реализация на Python

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что задаёт параметр `algorithms` в `jwt.decode`?

- A) белый список допустимых алгоритмов
- B) время жизни
- C) получателя
- D) ключ

<details><summary>Ответ</summary>

**A.** Алгоритм не берётся из токена.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какую ошибку даёт токен для другого получателя?

- A) `ExpiredSignatureError`
- B) `InvalidSignatureError`
- C) `InvalidAudienceError`
- D) `InvalidAlgorithmError`

<details><summary>Ответ</summary>

**C.** Проверено запуском.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как защитить эндпойнт в FastAPI?

- A) не нужно
- B) `Depends` на зависимость проверки токена
- C) отдельный порт
- D) CORS

<details><summary>Ответ</summary>

**B.** Эндпойнт без зависимости открыт.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что вернуть при нехватке области?

- A) 200
- B) 401
- C) 404
- D) 403

<details><summary>Ответ</summary>

**D.** Токен верен, прав нет.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что произойдёт с токеном `alg=none`?

- A) принят
- B) принят при `leeway`
- C) отвергнут `InvalidAlgorithmError`
- D) приведёт к ошибке 500

<details><summary>Ответ</summary>

**C.** Алгоритма нет в белом списке.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Для чего `options={"require": [...]}`?

- A) для шифрования
- B) чтобы отсутствие утверждения делало токен недействительным
- C) для кеша
- D) для CORS

<details><summary>Ответ</summary>

**B.** Например, `exp`, `iss`, `aud`, `sub`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает `verify_signature=False`?

- A) ускоряет проверку
- B) проверяет подпись дважды
- C) включает `none`
- D) читает утверждения без проверки подписи

<details><summary>Ответ</summary>

**D.** Не для решений о доступе.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Где подключать защиту, чтобы её не забыть?

- A) на уровне роутера
- B) только в `main`
- C) в браузере
- D) в `.env`

<details><summary>Ответ</summary>

**A.** Плюс тест, обходящий маршруты.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что даёт `leeway=30`?

- A) срок токена 30 минут
- B) 30 попыток
- C) допуск по времени 30 секунд
- D) 30 ключей

<details><summary>Ответ</summary>

**C.** Проверено: просроченный на 10 с принят.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Как получить ключ проверки токена провайдера?

- A) из токена
- B) `PyJWKClient`: JWKS, `kid`, кеш
- C) из cookie
- D) из `localStorage`

<details><summary>Ответ</summary>

**B.** Ключи не берут из токена.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Почему в production не стоит возвращать тип ошибки клиенту?

- A) он слишком длинный
- B) это запрещено HTTP
- C) он нарушает JSON
- D) это помогает подбору; причину пишут в журнал

<details><summary>Ответ</summary>

**D.** Клиенту — общий 401.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Чем опасен синхронный `PyJWKClient` в асинхронном приложении?

- A) блокирует цикл событий при сетевом запросе
- B) шифрует токены
- C) отключает `aud`
- D) требует Docker

<details><summary>Ответ</summary>

**A.** Кешируйте и обновляйте вне горячего пути.
→ [Экспертная](expert.ru.md)

</details>
