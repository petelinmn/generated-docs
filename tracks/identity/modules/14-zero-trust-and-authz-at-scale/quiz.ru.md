---
title: "Квиз: zero Trust и авторизация в масштабе"
lang: ru
track: identity
kind: module
doc: quiz
slug: 14-zero-trust-and-authz-at-scale
part: 3
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
status: draft
updated: 2026-12-15
---

# Квиз: zero Trust и авторизация в масштабе

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что утверждает Zero Trust?

- A) внутри сети доверяем
- B) достаточно VPN
- C) каждый запрос проверяется, права минимальны
- D) пароль достаточно один раз

<details><summary>Ответ</summary>

**C.** NIST SP 800-207.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает PEP?

- A) применяет решение в сервисе
- B) хранит политику
- C) выдаёт токены
- D) шифрует диск

<details><summary>Ответ</summary>

**A.** PDP принимает решение.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что побеждает при конфликте `permit` и `forbid`?

- A) `permit`
- B) первое правило
- C) последнее правило
- D) `forbid`

<details><summary>Ответ</summary>

**D.** Проверено: `DENY (high-risk-session)`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что если нет ни одного `permit`?

- A) разрешить
- B) отказ по умолчанию
- C) спросить пользователя
- D) вернуть ошибку сети

<details><summary>Ответ</summary>

**B.** Проверено: `DENY (no matching permit)`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Как называют OPA и Cedar?

- A) базы данных
- B) провайдеры идентификации
- C) движки политик
- D) шлюзы

<details><summary>Ответ</summary>

**C.** Они принимают решения по политике.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Чем опасен кеш решений?

- A) ускоряет
- B) шифрует
- C) занимает память
- D) может вернуть решение, действовавшее до отзыва права

<details><summary>Ответ</summary>

**D.** Проверено: `cached answer: True | fresh answer: False`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делать при недоступности PDP по умолчанию?

- A) разрешить всё
- B) закрыть доступ (fail closed)
- C) ждать вечно
- D) отключить журнал

<details><summary>Ответ</summary>

**B.** Для критичной доступности — ограниченный кеш.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Для чего токены согласованности (zookies)?

- A) для чтения не старше определённой точки
- B) для шифрования
- C) для сжатия
- D) для входа

<details><summary>Ответ</summary>

**A.** Решают «проблему нового врага».
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Откуда брать атрибуты для политики?

- A) из заголовков клиента
- B) из комментариев
- C) из доверенных источников
- D) из URL

<details><summary>Ответ</summary>

**C.** Данные клиента недостоверны.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 С чего начать внедрение?

- A) с отключения журналов
- B) с инвентаризации и режима наблюдения
- C) с блокировки всего
- D) с покупки продукта

<details><summary>Ответ</summary>

**B.** Потом default deny для критичного.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Какой механизм ограничивает глубину обхода графа в модели?

- A) нет ограничения
- B) случайный выбор
- C) время суток
- D) параметр `depth` с пределом

<details><summary>Ответ</summary>

**D.** Иначе цикл подвесит проверку.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Можно ли «купить» Zero Trust?

- A) нет, это принцип архитектуры
- B) да, одним устройством
- C) да, лицензией
- D) да, VPN

<details><summary>Ответ</summary>

**A.** Продукты лишь помогают.
→ [Экспертная](expert.ru.md)

</details>
