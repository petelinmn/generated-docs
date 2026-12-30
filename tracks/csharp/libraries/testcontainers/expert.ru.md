---
title: "Testcontainers: экспертный уровень"
lang: ru
track: csharp
kind: library
doc: expert
slug: testcontainers
part: 2
tags: [testcontainers, docker-api, ryuk, ci, interview-questions]
versions: ".NET 11, C# 15; Testcontainers 4.17.0"
status: verified
updated: 2026-12-30
---

# Testcontainers: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Основы](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Эксперт** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](basics.ru.md) и [продвинутый](advanced.ru.md). **Время:** ~30 мин.

## Внутреннее устройство

Testcontainers для .NET — клиент **Docker Engine API**: билдеры накапливают конфигурацию (образ, порты, переменные окружения, команды, стратегию ожидания), `Build()` создаёт объект контейнера, `StartAsync()` скачивает образ (при необходимости), создаёт и запускает контейнер и ждёт готовности по стратегии. Типизированные модули (`Testcontainers.PostgreSql`, `.Redis`…) — надстройки над универсальным `ContainerBuilder` с готовым образом, портами, ожиданием и методом `GetConnectionString()`.

Проверено: уже `Build()` обращается к Docker (бросает `DockerUnavailableException` с попыткой подключения к `npipe://./pipe/docker_engine`) — то есть определение endpoint-а Docker происходит на этапе сборки контейнера. Endpoint можно настроить переменными окружения или файлом `~/.testcontainers.properties` (сообщение исключения прямо на это указывает).

Для уборки после аварий Testcontainers обычно использует служебный контейнер-«сторож» (Ryuk), который удаляет контейнеры сессии, когда тестовый процесс исчезает.

Ryuk настраивается переменными `TESTCONTAINERS_RYUK_DISABLED`, `TESTCONTAINERS_RYUK_CONTAINER_PRIVILEGED` и `TESTCONTAINERS_RYUK_CONTAINER_IMAGE` ([Resource Reaper](https://dotnet.testcontainers.org/api/resource_reaper/)).

## Грани и подвохи

**1. Нет Docker — падение при `Build()`.** Проверено: `DockerUnavailableException`.

**2. Порты хоста случайны.** Не зашивайте порты; используйте `GetConnectionString()`/отображённый порт.

**3. «Готов» не значит «принимает соединения».** Нужная стратегия ожидания: порт, лог-строка, команда `pg_isready`; в модулях она уже подобрана.

**4. Версии образов и архитектура.** На ARM-машинах нужен ARM-образ (или эмуляция); тег `latest` ломает воспроизводимость.

**5. Docker-in-Docker и rootless.** В CI доступ к сокету Docker/привилегии для Ryuk могут быть ограничены — требуется настройка.

**6. Скорость.** Первый запуск — загрузка образа; кэшируйте образы в CI.

**7. Общая БД между тестами.** Параллельные тесты на одной БД мешают друг другу — изоляция через схему/базу на тест или последовательный запуск.

**8. Секреты и данные.** Контейнеры одноразовые, но не кладите реальные данные/секреты в тестовые образы и логи.

**9. Windows-контейнеры.** Образы Linux на Windows работают через WSL2/Hyper-V; `Wait.ForUnixContainer()` — для Linux-контейнеров.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| Testcontainers | реальные зависимости, изоляция, код-как-конфигурация | нужен Docker, медленнее |
| In-memory провайдер (EF InMemory) | быстро | не ведёт себя как настоящая БД |
| SQLite in-memory | быстро, SQL | другой диалект, не все функции |
| Общая тестовая БД | просто | состояние, гонки, дрейф |
| docker-compose в CI | знакомо | состояние вне теста, ручная координация |
| Облачные эфемерные окружения | реалистично | стоимость, сложность |

## Чек-лист code review

- Версия образа закреплена тегом, а не `latest`, и совпадает с продакшеном.
- Строка подключения и порт берутся из контейнера, а не пишутся в коде.
- Контейнер общий на класс или коллекцию тестов, данные очищаются между тестами.
- Ожидание готовности соответствует сервису и опрашивает тот порт, который проброшен.
- Контейнеры и сети освобождаются (`DisposeAsync`), Resource Reaper не отключён без причины.
- Без Docker интеграционные тесты пропускаются с понятным сообщением, а в CI они действительно выполняются.

## Вопросы с собеседований

<details><summary>1. Что такое Testcontainers?</summary>

Библиотека, запускающая одноразовые Docker-контейнеры с настоящими зависимостями из кода теста и удаляющая их после.

</details>

<details><summary>2. Чем это лучше in-memory БД?</summary>

Тестируется настоящая БД: диалект, транзакции, миграции, индексы — поведение, которое in-memory-заглушки не воспроизводят.

</details>

<details><summary>3. Как узнать строку подключения?</summary>

`container.GetConnectionString()` — хост и порт хоста определяются в рантайме (порт случаен).

</details>

<details><summary>4. Что такое стратегия ожидания?</summary>

Условие, по которому `StartAsync` считает контейнер готовым (порт открыт, HTTP отвечает, строка в логе).

</details>

<details><summary>5. Что произойдёт без Docker?</summary>

Проверено: `DockerUnavailableException` на `Build()`; тесты нужно пропускать или запускать в среде с Docker.

</details>

<details><summary>6. Как не поднимать контейнер на каждый тест?</summary>

Фикстура класса/набора (`IAsyncLifetime` + `IClassFixture`/`ICollectionFixture`) и очистка данных между тестами.

</details>

<details><summary>7. Как изолировать данные между тестами?</summary>

Откат транзакции, очистка таблиц (Respawn), отдельная схема/база на тест.

</details>

<details><summary>8. Зачем нужен Ryuk?</summary>

Служебный контейнер, который удаляет оставшиеся контейнеры, если тестовый процесс аварийно завершился.

</details>

<details><summary>9. Подвох: тест проходит локально и падает в CI с таймаутом при старте контейнера. Причины?</summary>

Нет Docker/нет доступа к сокету, медленная загрузка образа, неверный endpoint, архитектура образа.

</details>

<details><summary>10. Подвох: контейнер «запущен», но первое подключение падает. Почему?</summary>

Процесс внутри ещё не готов; нужна корректная стратегия ожидания (в готовых модулях она есть).

</details>

<details><summary>11. Когда Testcontainers не подходит?</summary>

Когда нужен очень быстрый юнит-тест (там достаточно подмен), в средах без Docker или при жёстких ограничениях на запуск контейнеров.

</details>

## Связанные материалы

- Назад: [продвинутый](advanced.ru.md). Проверьте себя: [квиз](quiz.ru.md) и [упражнения](exercises.ru.md).
- [17 · Интеграционное тестирование](../../modules/17-testing-integration/overview.ru.md)
- [21 · Архитектура приложения](../../modules/21-architecture/overview.ru.md) — границы тестов.
- [Kubernetes](../../../kubernetes/overview.ru.md) — контейнеры и kind как среда для тестов.

## Источники

- [Testcontainers for .NET: documentation](https://dotnet.testcontainers.org/)
- [Testcontainers for .NET: Custom configuration](https://dotnet.testcontainers.org/custom_configuration/)
- [Testcontainers for .NET: Wait strategies](https://dotnet.testcontainers.org/api/wait_strategies/)
