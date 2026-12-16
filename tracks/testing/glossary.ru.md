---
title: "Словарь: Тестирование"
lang: ru
track: testing
kind: track
doc: glossary
slug: testing
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Словарь: Тестирование

🌐 **Русский** · [English](glossary.en.md)

## AAA

<!-- match: AAA, Arrange — Act — Assert -->

Структура теста: подготовить данные, выполнить действие, проверить результат. [Подробнее](modules/01-testing-basics/basics.ru.md)

## Пирамида тестов

<!-- match: пирамида тестов, пирамиды тестов, пирамиде тестов, пирамиду тестов, test pyramid -->

Модель распределения: много быстрых юнит-тестов, меньше интеграционных, мало E2E. [Подробнее](modules/01-testing-basics/advanced.ru.md)

## Фикстура

<!-- match: фикстура, фикстуры, фикстуру, фикстурой, фикстур, фикстуре, ~fixture, ~fixtures -->

Подготовленное окружение теста вместе с уборкой после него. [Подробнее](modules/02-unit-tests/basics.ru.md)

## Тестовый дублёр

<!-- match: тестовый дублёр, тестовые дублёры, тестовых дублёров, test double -->

Замена настоящей зависимости в тесте: dummy, stub, spy, mock или fake. [Подробнее](modules/03-test-doubles/basics.ru.md)

## TDD

<!-- match: =TDD -->

Разработка через тесты: сначала падающий тест, затем код, затем рефакторинг. [Подробнее](modules/04-tdd/basics.ru.md)

## Граничные значения

<!-- match: граничные значения, граничных значений, граничными значениями, boundary value, boundary values -->

Значения на краях допустимых диапазонов, где ошибки сравнения встречаются чаще всего. [Подробнее](modules/05-test-design/basics.ru.md)

## Testcontainers

<!-- match: Testcontainers -->

Библиотека, запускающая настоящие зависимости в одноразовых Docker-контейнерах для тестов. [Подробнее](modules/06-integration-tests/advanced.ru.md)

## Контрактный тест

<!-- match: контрактный тест, контрактные тесты, контрактных тестов, contract test -->

Проверка соглашения о формате обмена между потребителем и поставщиком. [Подробнее](modules/07-contract-and-api-tests/basics.ru.md)

## Property-based тест

<!-- match: property-based тест, property-based тесты, property-based тестов, property-based testing -->

Проверка свойства на множестве сгенерированных входов. [Подробнее](modules/08-property-based-testing/basics.ru.md)

## Мутант

<!-- match: мутант, мутанта, мутанты, мутантов, ~mutant -->

Намеренное мелкое изменение кода, которое тесты должны заметить. [Подробнее](modules/09-mutation-testing/basics.ru.md)

## Flaky-тест

<!-- match: flaky-тест, flaky-тесты, flaky-тестов, flaky test -->

Тест, меняющий результат без изменения кода. [Подробнее](modules/10-flaky-and-deterministic-tests/basics.ru.md)

## Playwright

<!-- match: Playwright -->

Инструмент автоматизации браузеров с авто-ожиданием элементов. [Подробнее](modules/12-e2e-and-ui-tests/basics.ru.md)

## Перцентиль

<!-- match: перцентиль, перцентили, перцентилей, ~percentile -->

Значение, ниже которого лежит заданный процент измерений, например p95. [Подробнее](modules/13-load-testing/basics.ru.md)

## Canary-релиз

<!-- match: canary-релиз, canary release, ~canary -->

Выкатка новой версии на малую долю трафика со сравнением с текущей. [Подробнее](modules/14-testing-in-production/basics.ru.md)

## Characterization test

<!-- match: characterization test, characterization-тест, characterization tests -->

Тест, фиксирующий текущее поведение кода перед изменениями. [Подробнее](modules/16-testing-legacy-code/basics.ru.md)
