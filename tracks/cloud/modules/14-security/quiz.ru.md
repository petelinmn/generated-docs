---
title: "Квиз: 14 · Безопасность"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 14-security
part: 3
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# Квиз: 14 · Безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В PaaS операционную систему обслуживает:

- A) Никто
- B) Microsoft
- C) Клиент
- D) Оба поровну

<details><summary>Ответ</summary>

**B.** В IaaS — клиент.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 За настройку прав доступа к данным в SaaS отвечает:

- A) Поставщик интернета
- B) Регулятор
- C) Клиент
- D) Microsoft

<details><summary>Ответ</summary>

**C.** Данные и доступ всегда ваши.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Принцип «assume breach» означает:

- A) Не защищаться
- B) Доверять внутренней сети
- C) Отключить логи
- D) Ограничивать последствия, будто взлом уже был

<details><summary>Ответ</summary>

**D.** Отсюда сегментация и аудит.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 После создания private endpoint публичный адрес сервиса:

- A) Может всё ещё принимать запросы
- B) Удаляется
- C) Становится частным
- D) Шифруется

<details><summary>Ответ</summary>

**A.** Отключите доступ отдельно.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 SAS с правом Read позволяет:

- A) Бессрочный доступ
- B) Только читать указанный объект до истечения срока
- C) Удалить контейнер
- D) Читать всю учётную запись

<details><summary>Ответ</summary>

**B.** Права и область записаны в подписи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Microsoft рекомендует для SAS:

- A) Передавать ключ учётной записи
- B) SAS без срока
- C) User delegation SAS
- D) Account SAS на год

<details><summary>Ответ</summary>

**C.** Подпись через Entra ID без ключа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Шифрование at rest защищает от:

- A) Пользователя с ролью на чтение
- B) SQL-инъекции
- C) Утёкшей SAS
- D) Доступа к носителям в обход сервиса

<details><summary>Ответ</summary>

**D.** Авторизованному данные расшифровываются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Secure score показывает:

- A) Состояние по рекомендациям
- B) Число атак
- C) Стоимость
- D) SLA

<details><summary>Ответ</summary>

**A.** Это список работы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Отключили customer-managed key. Через некоторое время:

- A) Появится новый ключ
- B) Данные недоступны
- C) Ничего не изменится
- D) Данные расшифруются

<details><summary>Ответ</summary>

**B.** Без KEK не развернуть DEK.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Лучшее ограничение последствий утёкшего секрета CI:

- A) Секрет в двух местах
- B) Роль Owner
- C) Узкая роль и отсутствие долгоживущих секретов
- D) Длинный пароль

<details><summary>Ответ</summary>

**C.** Меньше прав — меньше ущерб.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Смена ключа учётной записи хранения при инциденте также:

- A) Удалит blob
- B) Отзовёт токены Entra ID
- C) Включит WAF
- D) Отзовёт SAS, подписанные им

<details><summary>Ответ</summary>

**D.** Учтите легитимных клиентов.
→ [Экспертная теория](expert.ru.md)

</details>
