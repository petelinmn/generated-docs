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
updated: 2026-12-08
---

# Квиз: 02 · Идентичность и доступ

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое область (scope) в RBAC?

- A) Тип пользователя
- B) Где действует назначение
- C) Список действий
- D) Срок действия

<details><summary>Ответ</summary>

**B.** Что — это роль, где — область.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Роль на группе ресурсов действует на:

- A) Всю подписку
- B) Только новые ресурсы
- C) Группу и все ресурсы в ней
- D) Только саму группу

<details><summary>Ответ</summary>

**C.** Права наследуются вниз.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Кто управляет секретом managed identity?

- A) Разработчик
- B) Администратор вручную
- C) Key Vault пользователя
- D) Платформа Azure

<details><summary>Ответ</summary>

**D.** Секрет вам не виден.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 System-assigned identity после удаления ресурса:

- A) Удаляется
- B) Остаётся
- C) Переходит к группе
- D) Отключается на 90 дней

<details><summary>Ответ</summary>

**A.** Жизненный цикл общий.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Роль A исключает действие в `NotActions`, роль B разрешает. Итог:

- A) Ошибка назначения
- B) Разрешено
- C) Запрещено
- D) Зависит от порядка

<details><summary>Ответ</summary>

**B.** Модель аддитивна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какая переменная ограничивает цепочку credential'ов?

- A) `AZURE_CLI_ONLY`
- B) `DOTNET_ENVIRONMENT`
- C) `AZURE_TOKEN_CREDENTIALS`
- D) `AZURE_AUTH_MODE`

<details><summary>Ответ</summary>

**C.** Значения `prod`, `dev` или имя класса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Токен для Resource Manager подойдёт для хранилища?

- A) Да
- B) Да, если вы Owner
- C) Только для чтения
- D) Нет, scope другой

<details><summary>Ответ</summary>

**D.** Токен выдаётся под ресурс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Лучший способ дать приложению в Azure доступ к блобам:

- A) Managed identity и роль данных
- B) Ключ учётной записи в `appsettings`
- C) `Owner` на подписку
- D) Пароль администратора

<details><summary>Ответ</summary>

**A.** Без секретов и с минимальными правами.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что проверяет Entra ID при федерации?

- A) Только срок действия
- B) Издателя, субъект и аудиторию внешнего токена
- C) Пароль репозитория
- D) IP-адрес разработчика

<details><summary>Ответ</summary>

**B.** По ним строится доверие.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Deny assignment против `Owner`:

- A) Удаляется
- B) Только предупреждает
- C) Блокирует действие
- D) Игнорируется

<details><summary>Ответ</summary>

**C.** Запрет сильнее назначений.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Подписка приближается к 5000 назначений. Что делать?

- A) Запросить увеличение
- B) Выдавать `Owner` всем
- C) Отключить RBAC
- D) Объединять через группы и более высокие области

<details><summary>Ответ</summary>

**D.** Предел фиксирован.
→ [Экспертная теория](expert.ru.md)

</details>
