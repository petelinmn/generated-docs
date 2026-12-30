---
title: "Testcontainers: продвинутый уровень"
lang: ru
track: csharp
kind: library
doc: advanced
slug: testcontainers
part: 2
tags: [testcontainers, xunit-fixture, iasynclifetime, webapplicationfactory, networks]
versions: ".NET 11, C# 15; Testcontainers 4.17.0"
status: verified
updated: 2026-12-30
---

# Testcontainers: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Основы](basics.ru.md) · **2. Продвинутый** · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](basics.ru.md). **Время:** ~45 мин.

## Время жизни контейнера

Запуск контейнера занимает секунды. Поднимать его на каждый тест слишком дорого — используйте один контейнер на класс или набор тестов (фикстуру) и чистите данные между тестами.

```csharp
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _pg = new PostgreSqlBuilder("postgres:16-alpine").Build();
    public string ConnectionString => _pg.GetConnectionString();

    public async ValueTask InitializeAsync() => await _pg.StartAsync();
    public async ValueTask DisposeAsync() => await _pg.DisposeAsync();
}
```

В xUnit v3 методы `IAsyncLifetime` возвращают `ValueTask` (в xUnit v2 — `Task`); фикстура подключается к классу через `IClassFixture<PostgresFixture>`.

## Пропуск тестов без Docker

Проверено: без Docker `Build()` бросает `DockerUnavailableException`. Интеграционные тесты не должны ломать локальный прогон без Docker:

```csharp
static bool DockerAvailable()
{
    try { _ = new ContainerBuilder("hello-world").Build(); return true; }
    catch (DockerUnavailableException) { return false; }
}
```

Результат используйте для условного пропуска. По правилам этого репозитория интеграционные тесты помечаются явно и пропускаются, если среда недоступна.

В xUnit v3 тест пропускается из кода вызовом `Assert.Skip("Docker is not available")`: в отчёте он отмечен как пропущенный, а не упавший.

## Подмена БД в `WebApplicationFactory`

Типичный сценарий: приложение ASP.NET Core тестируется целиком, а строка подключения подменяется на контейнерную:

```csharp
builder.ConfigureServices(s => { /* replace DbContext options with fixture.ConnectionString */ });
```

См. [17 · Интеграционное тестирование](../../modules/17-testing-integration/overview.ru.md) про `WebApplicationFactory`; миграции применяются к пустой БД контейнера в начале набора тестов ([15 · EF Core](../../modules/15-ef-core/overview.ru.md)).

Самый короткий способ подмены — настройка конфигурации: `factory.WithWebHostBuilder(b => b.UseSetting("ConnectionStrings:Db", fixture.ConnectionString))`.

## Несколько контейнеров и сети

Для связки сервисов (приложение + БД + брокер) контейнеры объединяют в одну сеть (`NetworkBuilder`) и обращаются друг к другу по сетевому алиасу.

```csharp
await using var network = new NetworkBuilder().Build();
await using var redis = new RedisBuilder("redis:7-alpine").WithNetwork(network).WithNetworkAliases("cache").Build();
```

Другой контейнер в той же сети обращается к нему по имени `cache`: `redis-cli -h cache ping` отвечает `PONG`.

## Очистка данных между тестами

- Транзакция с откатом на тест (быстро, но не для кода, который сам управляет транзакциями).
- Очистка таблиц (`TRUNCATE`) или библиотека вроде Respawn.
- Новая база/схема на тест из шаблона (изоляция, дороже).

Respawn создаётся по открытому соединению (`Respawner.CreateAsync(connection, new RespawnerOptions { DbAdapter = DbAdapter.Postgres })`) и очищает таблицы вызовом `ResetAsync`. Копия базы по шаблону — `CREATE DATABASE copy1 TEMPLATE postgres`; в момент копирования к базе-шаблону не должно быть соединений.

## Ресурсы и образы

- Фиксируйте версии образов (`postgres:16-alpine`, не `latest`).
- В CI заранее загружайте образы (`docker pull`) или используйте кэш — первая загрузка занимает минуты.
- Контейнер-«сторож» очищает оставшиеся контейнеры при аварийном завершении тестов (в Testcontainers это отдельный служебный контейнер).

Этот контейнер называется Moby Ryuk (Resource Reaper). Его можно отключить переменной `TESTCONTAINERS_RYUK_DISABLED`, но документация советует делать это только там, где окружение очищается само.

## Best practices

| Правило | Почему |
|---|---|
| Один контейнер на набор тестов | скорость |
| Строка подключения из контейнера | порт случайный |
| Фиксированная версия образа | воспроизводимость |
| Пропуск при отсутствии Docker | локальный прогон не падает |
| Очистка данных между тестами | изоляция |
| Не логировать пароли контейнера | безопасность (одноразовые, но привычка важна) |

## Связанные материалы

- Назад: [основы](basics.ru.md). Дальше: [эксперт](expert.ru.md).
- [17 · Интеграционное тестирование](../../modules/17-testing-integration/overview.ru.md)
- [16 · Юнит-тестирование](../../modules/16-testing-unit/overview.ru.md) — фикстуры xUnit.
- [Linux](../../../linux/overview.ru.md) — контейнеры и контрольные группы.

## Источники

- [Testcontainers for .NET: xUnit.net](https://dotnet.testcontainers.org/test_frameworks/xunit_net/)
- [Testcontainers for .NET: Networks](https://dotnet.testcontainers.org/api/create_docker_network/)
- [Respawn](https://github.com/jbogard/Respawn)
