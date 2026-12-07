---
title: "Квиз: 11 · Секреты и конфигурация"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-07
---

# Квиз: 11 · Секреты и конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Секрет `Logging--Level` в конфигурации .NET:

- A) `Level`
- B) `Logging:Level`
- C) `Logging--Level`
- D) `Logging.Level`

<details><summary>Ответ</summary>

**B.** `--` заменяется на `:`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Soft delete в новом хранилище:

- A) Только на Premium
- B) Отключается тегом
- C) Включён и не отключается
- D) Выключен

<details><summary>Ответ</summary>

**C.** Защита от ошибки.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Модель доступа по умолчанию для новых хранилищ:

- A) Access policies
- B) Общий ключ
- C) SAS
- D) Azure RBAC

<details><summary>Ответ</summary>

**D.** Access policies считаются устаревшими.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Секрет сменили в хранилище, `ReloadInterval` не задан:

- A) Приложение видит старое
- B) Видит новое сразу
- C) Падает
- D) Удаляет секрет

<details><summary>Ответ</summary>

**A.** Значения прочитаны при старте.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 При ротации с двумя ключами обновляют:

- A) Ни один
- B) Тот, что не используется
- C) Используемый
- D) Оба сразу

<details><summary>Ответ</summary>

**B.** Иначе клиенты сломаются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 App Configuration и простаивающее приложение:

- A) Перезапускается
- B) Теряет настройки
- C) Обновления не происходит
- D) Обновляется каждые 30 секунд

<details><summary>Ответ</summary>

**C.** Обновление запускают запросы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чтобы код увидел новое значение настройки:

- A) `IOptions<T>`
- B) Поле `static readonly`
- C) Константа
- D) `IOptionsSnapshot<T>` или `IOptionsMonitor<T>`

<details><summary>Ответ</summary>

**D.** `IOptions<T>` не обновляется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Тысяча экземпляров читает секрет на каждый запрос:

- A) Упрётся в ограничения частоты
- B) Ускорится
- C) Ничего не изменит
- D) Хранилище расширится

<details><summary>Ответ</summary>

**A.** Кэшируйте.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Перегенерация ключа учётной записи хранения также:

- A) Отключает managed identity
- B) Отзывает подписанные им account SAS
- C) Удаляет данные
- D) Меняет имя учётной записи

<details><summary>Ответ</summary>

**B.** SAS подписана ключом.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Срок soft delete хранилища:

- A) Всегда 7 дней
- B) Не ограничен
- C) Задаётся только при создании
- D) Меняется когда угодно

<details><summary>Ответ</summary>

**C.** От 7 до 90 дней.
→ [Экспертная теория](expert.ru.md)

</details>
