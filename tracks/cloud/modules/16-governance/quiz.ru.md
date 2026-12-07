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
updated: 2026-12-07
---

# Квиз: 16 · Управление и стандарты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Запретить создание ресурсов в других регионах:

- A) Resource lock
- B) Azure Policy
- C) RBAC
- D) Тег

<details><summary>Ответ</summary>

**B.** Это свойство ресурса.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Блокировка CanNotDelete позволяет:

- A) Только читать
- B) Ничего
- C) Читать и изменять
- D) Удалять владельцу

<details><summary>Ответ</summary>

**C.** Запрещено только удаление.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Блокировка на storage account и удаление blob:

- A) Будет отклонено
- B) Требует двух администраторов
- C) Снимает блокировку
- D) Удаление пройдёт

<details><summary>Ответ</summary>

**D.** Блокировки не действуют на data plane.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 С чего начать новую запрещающую политику:

- A) `audit`
- B) `deny` на корне
- C) `deployIfNotExists`
- D) Блокировка ReadOnly

<details><summary>Ответ</summary>

**A.** Сначала увидеть последствия.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Добавить тег каждому новому ресурсу:

- A) RBAC
- B) Эффект `modify`
- C) Эффект `audit`
- D) Тег на группе сам перейдёт

<details><summary>Ответ</summary>

**B.** Ресурсы не наследуют теги.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После назначения `deny` старые нарушающие ресурсы:

- A) Останавливаются
- B) Исправляются сами
- C) Остаются и числятся несоответствующими
- D) Удаляются

<details><summary>Ответ</summary>

**C.** `deny` действует на запросы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Значения тегов `Prod` и `prod`:

- A) Одинаковые
- B) Запрещены
- C) Объединяются
- D) Разные

<details><summary>Ответ</summary>

**D.** Значения чувствительны к регистру.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Порядок эффектов при создании:

- A) `modify` раньше `deny`
- B) `deny` раньше `modify`
- C) `audit` первым
- D) Случайный

<details><summary>Ответ</summary>

**A.** Исправление может предшествовать проверке.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 ReadOnly-блокировка на группе может:

- A) Зашифровать данные
- B) Сломать масштабирование и операции POST
- C) Только запретить удаление
- D) Ускорить развёртывание

<details><summary>Ответ</summary>

**B.** Это шире, чем кажется.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Azure Blueprints:

- A) Заменил Policy
- B) Это новое имя ARM
- C) Выводится из эксплуатации
- D) Рекомендуется для новых проектов

<details><summary>Ответ</summary>

**C.** Используйте deployment stacks и template specs.
→ [Экспертная теория](expert.ru.md)

</details>
