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
updated: 2026-12-08
---

# Квиз: 11 · Секреты и конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где хранить пароль к сторонней системе?

- A) Тег ресурса
- B) Key Vault
- C) App Configuration
- D) Репозиторий

<details><summary>Ответ</summary>

**B.** Это секрет.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Секрет `Logging--Level` в конфигурации .NET:

- A) `Logging.Level`
- B) `Level`
- C) `Logging:Level`
- D) `Logging--Level`

<details><summary>Ответ</summary>

**C.** `--` заменяется на `:`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Soft delete в новом хранилище:

- A) Выключен
- B) Только на Premium
- C) Отключается тегом
- D) Включён и не отключается

<details><summary>Ответ</summary>

**D.** Защита от ошибки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Модель доступа по умолчанию для новых хранилищ:

- A) Azure RBAC
- B) Access policies
- C) Общий ключ
- D) SAS

<details><summary>Ответ</summary>

**A.** Access policies считаются устаревшими.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Секрет сменили в хранилище, `ReloadInterval` не задан:

- A) Удаляет секрет
- B) Приложение видит старое
- C) Видит новое сразу
- D) Падает

<details><summary>Ответ</summary>

**B.** Значения прочитаны при старте.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 При ротации с двумя ключами обновляют:

- A) Оба сразу
- B) Ни один
- C) Тот, что не используется
- D) Используемый

<details><summary>Ответ</summary>

**C.** Иначе клиенты сломаются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 App Configuration и простаивающее приложение:

- A) Обновляется каждые 30 секунд
- B) Перезапускается
- C) Теряет настройки
- D) Обновления не происходит

<details><summary>Ответ</summary>

**D.** Обновление запускают запросы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чтобы код увидел новое значение настройки:

- A) `IOptionsSnapshot<T>` или `IOptionsMonitor<T>`
- B) `IOptions<T>`
- C) Поле `static readonly`
- D) Константа

<details><summary>Ответ</summary>

**A.** `IOptions<T>` не обновляется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Тысяча экземпляров читает секрет на каждый запрос:

- A) Хранилище расширится
- B) Упрётся в ограничения частоты
- C) Ускорится
- D) Ничего не изменит

<details><summary>Ответ</summary>

**B.** Кэшируйте.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Перегенерация ключа учётной записи хранения также:

- A) Меняет имя учётной записи
- B) Отключает managed identity
- C) Отзывает подписанные им account SAS
- D) Удаляет данные

<details><summary>Ответ</summary>

**C.** SAS подписана ключом.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Срок soft delete хранилища:

- A) Меняется когда угодно
- B) Всегда 7 дней
- C) Не ограничен
- D) Задаётся только при создании

<details><summary>Ответ</summary>

**D.** От 7 до 90 дней.
→ [Экспертная теория](expert.ru.md)

</details>
