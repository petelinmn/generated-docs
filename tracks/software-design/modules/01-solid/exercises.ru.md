---
title: "Упражнения: SOLID"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 01-solid
part: 1
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: SOLID

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Решения опираются на примеры из [основ](basics.ru.md).

## 1. 🟢 Найдите ответственности

**Задача:** в классе `Invoice` из примера S перечислите причины для изменения и назовите, кто их инициирует (какой актор).

**Ожидаемый результат:** четыре причины: правило расчёта, формат текста, способ хранения, канал отправки.

<details><summary>Подсказка</summary>

Спросите: «Кто попросит изменить этот метод?»

</details>

<details><summary>Решение</summary>

Бухгалтерия (расчёт), маркетинг или юристы (формат), администраторы (хранилище), служба клиентов (канал). См. [основы](basics.ru.md#s--одна-причина-для-изменения).

</details>

## 2. 🟢 Новое правило без правки

**Задача:** добавьте скидку «чёрная пятница» (−30 %) к калькулятору по принципу OCP, не меняя `PriceCalculator`.

**Ожидаемый результат:** новый класс или функция; существующий код не изменился.

<details><summary>Подсказка</summary>

Реализуйте `IDiscount` (или функцию `float -> float`).

</details>

<details><summary>Решение</summary>

C#: `public class BlackFriday : IDiscount { public decimal Apply(decimal a) => a * 0.7m; }`; Python: `rules["black_friday"] = lambda amount: amount * 0.7`. См. [основы](basics.ru.md#o--открыт-для-расширения-закрыт-для-правки).

</details>

## 3. 🟡 Нарушение контракта

**Задача:** добавьте наследнику `Storage` проверку, нарушающую LSP, и напишите тест (или проверочный код), который это обнаружит, запуская тот же код для каждого наследника.

**Ожидаемый результат:** тест на базовом контракте падает для `PdfStorage` и проходит для `Storage`.

<details><summary>Подсказка</summary>

Параметризуйте проверку списком реализаций.

</details>

<details><summary>Решение</summary>

Создайте список `[Storage(), PdfStorage()]` и вызовите `Save("report.txt", "...")` для каждого: второй бросит исключение. См. [продвинутую теорию](advanced.ru.md#lsp-контракт-важнее-наследования).

</details>

## 4. 🟡 Разделите интерфейс

**Задача:** разбейте интерфейс `IWorker { Work(); Eat(); }` на роли так, чтобы робот не обязан был «есть».

**Ожидаемый результат:** `IWorkable` и `IFeedable`; `Robot` реализует только первую.

<details><summary>Подсказка</summary>

Спросите, кому нужен каждый метод.

</details>

<details><summary>Решение</summary>

`interface IWorkable { void Work(); } interface IFeedable { void Eat(); } class Human : IWorkable, IFeedable {...} class Robot : IWorkable {...}`. См. [основы](basics.ru.md#i--узкие-интерфейсы).

</details>

## 5. 🔴 Инвертируйте зависимость

**Задача:** есть сервис, внутри которого создаётся `SqlRepository`. Перепишите его так, чтобы сервис зависел от интерфейса, принадлежащего его модулю, и проверьте работу с фейковым репозиторием.

**Ожидаемый результат:** сервис получает `IOrderRepository` в конструкторе; тест с фейком не обращается к базе.

<details><summary>Подсказка</summary>

Интерфейс объявите рядом с сервисом, а `SqlRepository` реализует его.

</details>

<details><summary>Решение</summary>

Схема — как у `OrderService` и `IMessageSender` в [основах](basics.ru.md#d--зависеть-от-абстракций): интерфейс в модуле заказов, конкретная реализация подставляется при сборке приложения.

</details>
