---
title: "Квиз: 03 · Вычисления"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# Квиз: 03 · Вычисления

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая операция останавливает оплату вычислений VM?

- A) `az vm restart`
- B) `az vm deallocate`
- C) `az vm stop`
- D) Выключение из ОС

<details><summary>Ответ</summary>

**B.** Только освобождение железа.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что оплачивается в App Service (платные уровни)?

- A) Каждый слот
- B) Только запросы
- C) Экземпляры плана
- D) Каждое приложение отдельно всегда

<details><summary>Ответ</summary>

**C.** Слоты не стоят отдельно.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что может масштабироваться до нуля реплик?

- A) Виртуальная машина
- B) App Service Standard
- C) Выделенный пул узлов системы AKS
- D) Container Apps

<details><summary>Ответ</summary>

**D.** Это его встроенная возможность.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Режим оркестрации scale set:

- A) Нельзя изменить после создания
- B) Меняется на лету
- C) Меняется при остановке
- D) Определяется регионом

<details><summary>Ответ</summary>

**A.** Выбирайте заранее.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Настройка, помеченная slot-specific, при swap:

- A) Дублируется
- B) Остаётся в своём слоте
- C) Переезжает
- D) Удаляется

<details><summary>Ответ</summary>

**B.** Для этого её и помечают.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 HTTP-цель 10, максимум 10 реплик, 400 одновременных запросов:

- A) 4 реплики
- B) Ошибка конфигурации
- C) 10 реплик
- D) 40 реплик

<details><summary>Ответ</summary>

**C.** Максимум ограничивает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Причина колебаний масштаба:

- A) Слишком большой максимум
- B) Stateless-экземпляры
- C) Один регион
- D) Слишком близкие пороги

<details><summary>Ответ</summary>

**D.** После сжатия срабатывает расширение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Где в .NET окажется переменная `Logging__Level`?

- A) `Logging:Level`
- B) `Logging__Level`
- C) `Logging.Level`
- D) Нигде

<details><summary>Ответ</summary>

**A.** `__` означает вложенность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Уведомление о вытеснении Spot VM:

- A) Нет вовсе
- B) Около 30 секунд
- C) 24 часа
- D) 10 минут

<details><summary>Ответ</summary>

**B.** Нужны контрольные точки.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Функция на Flex Consumption по HTTP работает 10 минут. Клиент:

- A) Получит частичный ответ
- B) Функция не запустится
- C) Не получит ответ: предел 230 секунд
- D) Получит ответ

<details><summary>Ответ</summary>

**C.** Нужен асинхронный шаблон.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Платформа останавливает экземпляр во время обработки сообщения. Правильная защита:

- A) Запретить остановку
- B) Подтверждать до работы
- C) Увеличить диск
- D) Идемпотентная обработка и подтверждение после работы

<details><summary>Ответ</summary>

**D.** Сообщение должно вернуться.
→ [Экспертная теория](expert.ru.md)

</details>
