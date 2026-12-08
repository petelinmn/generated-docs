---
title: "Квиз: 16 · Управление и стандарты"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-08
---

# Квиз: 16 · Управление и стандарты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Политика назначена на management group. Она действует:

- A) На весь каталог
- B) На всё ниже по иерархии
- C) Только на саму группу
- D) Только на новые подписки

<details><summary>Ответ</summary>

**B.** Назначения наследуются.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Запретить создание ресурсов в других регионах:

- A) Тег
- B) Resource lock
- C) Azure Policy
- D) RBAC

<details><summary>Ответ</summary>

**C.** Это свойство ресурса.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Блокировка CanNotDelete позволяет:

- A) Удалять владельцу
- B) Только читать
- C) Ничего
- D) Читать и изменять

<details><summary>Ответ</summary>

**D.** Запрещено только удаление.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Блокировка на storage account и удаление blob:

- A) Удаление пройдёт
- B) Будет отклонено
- C) Требует двух администраторов
- D) Снимает блокировку

<details><summary>Ответ</summary>

**A.** Блокировки не действуют на data plane.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 С чего начать новую запрещающую политику:

- A) Блокировка ReadOnly
- B) `audit`
- C) `deny` на корне
- D) `deployIfNotExists`

<details><summary>Ответ</summary>

**B.** Сначала увидеть последствия.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Добавить тег каждому новому ресурсу:

- A) Тег на группе сам перейдёт
- B) RBAC
- C) Эффект `modify`
- D) Эффект `audit`

<details><summary>Ответ</summary>

**C.** Ресурсы не наследуют теги.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 После назначения `deny` старые нарушающие ресурсы:

- A) Удаляются
- B) Останавливаются
- C) Исправляются сами
- D) Остаются и числятся несоответствующими

<details><summary>Ответ</summary>

**D.** `deny` действует на запросы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Значения тегов `Prod` и `prod`:

- A) Разные
- B) Одинаковые
- C) Запрещены
- D) Объединяются

<details><summary>Ответ</summary>

**A.** Значения чувствительны к регистру.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Порядок эффектов при создании:

- A) Случайный
- B) `modify` раньше `deny`
- C) `deny` раньше `modify`
- D) `audit` первым

<details><summary>Ответ</summary>

**B.** Исправление может предшествовать проверке.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 ReadOnly-блокировка на группе может:

- A) Ускорить развёртывание
- B) Зашифровать данные
- C) Сломать масштабирование и операции POST
- D) Только запретить удаление

<details><summary>Ответ</summary>

**C.** Это шире, чем кажется.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Azure Blueprints:

- A) Рекомендуется для новых проектов
- B) Заменил Policy
- C) Это новое имя ARM
- D) Выводится из эксплуатации

<details><summary>Ответ</summary>

**D.** Используйте deployment stacks и template specs.
→ [Экспертная теория](expert.ru.md)

</details>
