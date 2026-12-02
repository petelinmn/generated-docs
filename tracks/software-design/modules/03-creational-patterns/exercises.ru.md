---
title: "Упражнения: порождающие паттерны"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 03-creational-patterns
part: 1
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: порождающие паттерны

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Простая фабрика

**Задача:** реализуйте функцию `create_logger(kind)`, возвращающую консольный или файловый логгер по строке. Для неизвестной строки бросьте понятное исключение.

**Ожидаемый результат:** словарь создателей; ошибка с именем ключа.

<details><summary>Подсказка</summary>

См. `simple_factory` в [основах](basics.ru.md#простая-фабрика-не-gof).

</details>

<details><summary>Решение</summary>

`creators = {"console": ConsoleLogger, "file": FileLogger}`; при `KeyError` бросить `ValueError(f"unknown logger '{kind}'")`.

</details>

## 2. 🟢 Один экземпляр без статики

**Задача:** замените классический Singleton `Settings.Instance` одним экземпляром, передаваемым в конструктор потребителей.

**Ожидаемый результат:** потребители получают `Settings` в конструкторе; в тесте подставляется другой экземпляр.

<details><summary>Подсказка</summary>

Создайте объект один раз при старте приложения и передайте его.

</details>

<details><summary>Решение</summary>

`var settings = new Settings(); var service = new OrderService(settings);` — «один» обеспечивает место создания (или контейнер), а не статика. См. [продвинутую теорию](advanced.ru.md#singleton-против-внедрения-зависимостей).

</details>

## 3. 🟡 Abstract Factory

**Задача:** добавьте к примеру темы третье семейство «контрастная» и убедитесь, что клиентский код не изменился.

**Ожидаемый результат:** новая фабрика и два новых продукта; `RenderForm` не меняется.

<details><summary>Подсказка</summary>

Реализуйте `IThemeFactory`.

</details>

<details><summary>Решение</summary>

Классы `ContrastButton`, `ContrastCheckbox` и `ContrastTheme : IThemeFactory`; вызов `RenderForm(new ContrastTheme())`. См. [основы](basics.ru.md#abstract-factory--семейство-согласованных-продуктов).

</details>

## 4. 🟡 Builder с проверкой

**Задача:** к `HttpRequestBuilder` добавьте правило «`Timeout` от 1 до 120 секунд» и проверьте его в `Build()`.

**Ожидаемый результат:** недопустимое значение приводит к исключению при сборке, а не при использовании.

<details><summary>Подсказка</summary>

Проверка — в `Build()`.

</details>

<details><summary>Решение</summary>

`if (_timeout is < 1 or > 120) throw new InvalidOperationException("timeout must be 1..120");` перед созданием объекта. См. [основы](basics.ru.md#builder--пошаговая-сборка).

</details>

## 5. 🔴 Глубокая копия

**Задача:** у класса `Order` есть список строк и вложенный `Address`. Реализуйте `DeepCopy` и докажите тестом, что правка копии не меняет оригинал.

**Ожидаемый результат:** после правки копии оригинал не изменился.

<details><summary>Подсказка</summary>

Скопируйте список и создайте новый `Address`; в Python — `copy.deepcopy`.

</details>

<details><summary>Решение</summary>

См. `DeepCopy` в [основах](basics.ru.md#prototype--копирование-образца): список копируется конструктором, адрес создаётся заново.

</details>
