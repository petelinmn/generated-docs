---
title: "Квиз: 02 · Идентичность и доступ"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Квиз: 02 · Идентичность и доступ

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Роль на группе ресурсов действует на:

- A) Только новые ресурсы
- B) Группу и все ресурсы в ней
- C) Только саму группу
- D) Всю подписку

<details><summary>Ответ</summary>

**B.** Права наследуются вниз.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кто управляет секретом managed identity?

- A) Администратор вручную
- B) Key Vault пользователя
- C) Платформа Azure
- D) Разработчик

<details><summary>Ответ</summary>

**C.** Секрет вам не виден.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 System-assigned identity после удаления ресурса:

- A) Остаётся
- B) Переходит к группе
- C) Отключается на 90 дней
- D) Удаляется

<details><summary>Ответ</summary>

**D.** Жизненный цикл общий.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Роль A исключает действие в `NotActions`, роль B разрешает. Итог:

- A) Разрешено
- B) Запрещено
- C) Зависит от порядка
- D) Ошибка назначения

<details><summary>Ответ</summary>

**A.** Модель аддитивна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какая переменная ограничивает цепочку credential'ов?

- A) `DOTNET_ENVIRONMENT`
- B) `AZURE_TOKEN_CREDENTIALS`
- C) `AZURE_AUTH_MODE`
- D) `AZURE_CLI_ONLY`

<details><summary>Ответ</summary>

**B.** Значения `prod`, `dev` или имя класса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Токен для Resource Manager подойдёт для хранилища?

- A) Да, если вы Owner
- B) Только для чтения
- C) Нет, scope другой
- D) Да

<details><summary>Ответ</summary>

**C.** Токен выдаётся под ресурс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Лучший способ дать приложению в Azure доступ к блобам:

- A) Ключ учётной записи в `appsettings`
- B) `Owner` на подписку
- C) Пароль администратора
- D) Managed identity и роль данных

<details><summary>Ответ</summary>

**D.** Без секретов и с минимальными правами.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что проверяет Entra ID при федерации?

- A) Издателя, субъект и аудиторию внешнего токена
- B) Пароль репозитория
- C) IP-адрес разработчика
- D) Только срок действия

<details><summary>Ответ</summary>

**A.** По ним строится доверие.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Deny assignment против `Owner`:

- A) Только предупреждает
- B) Блокирует действие
- C) Игнорируется
- D) Удаляется

<details><summary>Ответ</summary>

**B.** Запрет сильнее назначений.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Подписка приближается к 5000 назначений. Что делать?

- A) Выдавать `Owner` всем
- B) Отключить RBAC
- C) Объединять через группы и более высокие области
- D) Запросить увеличение

<details><summary>Ответ</summary>

**C.** Предел фиксирован.
→ [Экспертная теория](expert.ru.md)

</details>
