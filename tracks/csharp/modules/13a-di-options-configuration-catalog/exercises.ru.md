---
title: "Упражнения: справочник DI, Options и Configuration"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, keyed-services, configuration-providers, options-pattern, options-validation]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# Упражнения: справочник DI, Options и Configuration

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`.

## 1. 🟢 Расширение `Decorate`

**Задача:** `services.Decorate<TService, TDecorator>()` заменяет последнюю неключевую регистрацию `TService` на декоратор, который получает прежнюю реализацию в конструктор. Время жизни сохраняется. Если сервис не зарегистрирован — `InvalidOperationException`. Два вызова подряд вкладывают декораторы друг в друга.

<details><summary>Подсказка</summary>

Найдите дескриптор по индексу, замените его новым `ServiceDescriptor` с фабрикой. Прежний экземпляр берите из `ImplementationInstance`, `ImplementationFactory` или создавайте `ActivatorUtilities.CreateInstance`.

</details>

<details><summary>Решение</summary>

```csharp
public static class DecorateExtensions
{
    public static IServiceCollection Decorate<TService, TDecorator>(this IServiceCollection services)
        where TService : class
        where TDecorator : class, TService
    {
        var index = services.ToList().FindLastIndex(d => d.ServiceType == typeof(TService) && !d.IsKeyedService);
        if (index < 0) throw new InvalidOperationException($"{typeof(TService).Name} is not registered.");
        var inner = services[index];

        services[index] = new ServiceDescriptor(typeof(TService), provider =>
        {
            var instance = inner.ImplementationInstance
                ?? inner.ImplementationFactory?.Invoke(provider)
                ?? ActivatorUtilities.CreateInstance(provider, inner.ImplementationType!);
            return ActivatorUtilities.CreateInstance<TDecorator>(provider, instance);
        }, inner.Lifetime);
        return services;
    }
}
```

Тест проверяет, что `Decorate` дважды даёт `[[x]]`, а singleton остаётся одним объектом.

</details>

## 2. 🟢 Регистрация всех реализаций из сборки

**Задача:** `services.AddImplementationsOf<TService>(assembly, lifetime)` регистрирует все неабстрактные необобщённые классы сборки, реализующие `TService`, в детерминированном порядке.

<details><summary>Подсказка</summary>

`assembly.GetTypes()` с фильтром `IsClass && !IsAbstract && !IsGenericTypeDefinition && IsAssignableTo(typeof(TService))`, сортировка по `FullName`.

</details>

<details><summary>Решение</summary>

```csharp
public static class ScanExtensions
{
    public static IServiceCollection AddImplementationsOf<TService>(this IServiceCollection services,
        Assembly assembly, ServiceLifetime lifetime = ServiceLifetime.Transient)
    {
        var types = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false } && t.IsAssignableTo(typeof(TService)))
            .OrderBy(t => t.FullName, StringComparer.Ordinal);      // deterministic order

        foreach (var type in types)
            services.Add(new ServiceDescriptor(typeof(TService), type, lifetime));
        return services;
    }
}
```

</details>

## 3. 🟡 Маршрутизатор платежей на keyed-сервисах

**Задача:** `PaymentRouter.Charge(method, amount)` вызывает реализацию `IPaymentProvider`, зарегистрированную под ключом `method`. Неизвестный ключ — `ArgumentException`.

<details><summary>Подсказка</summary>

`IServiceProvider.GetKeyedService<IPaymentProvider>(method)` возвращает `null`, если ключа нет.

</details>

<details><summary>Решение</summary>

```csharp
public interface IPaymentProvider { string Charge(decimal amount); }

public sealed class CardPayments : IPaymentProvider { public string Charge(decimal amount) => $"card:{amount}"; }
public sealed class CashPayments : IPaymentProvider { public string Charge(decimal amount) => $"cash:{amount}"; }

public sealed class PaymentRouter(IServiceProvider services)
{
    public string Charge(string method, decimal amount)
    {
        var provider = services.GetKeyedService<IPaymentProvider>(method)
            ?? throw new ArgumentException($"Unknown payment method '{method}'.", nameof(method));
        return provider.Charge(amount);
    }

    public static IServiceCollection Register(IServiceCollection services) => services
        .AddKeyedSingleton<IPaymentProvider, CardPayments>("card")
        .AddKeyedSingleton<IPaymentProvider, CashPayments>("cash")
        .AddSingleton<PaymentRouter>();
}
```

Здесь `IServiceProvider` внедрён осознанно: ключ известен только в runtime.

</details>

## 4. 🟡 Свой провайдер конфигурации

**Задача:** `LinesSource(Func<string> read)` разбирает строки `ключ=значение` (комментарии `#`, `__` как `:`). Метод `Refresh` перечитывает данные и уведомляет подписчиков. Неверная строка — `FormatException`, при этом старые значения сохраняются.

<details><summary>Подсказка</summary>

Наследуйте `ConfigurationProvider`, собирайте новый словарь отдельно и присваивайте `Data` только после успешного разбора.

</details>

<details><summary>Решение</summary>

```csharp
public sealed class LinesSource(Func<string> read) : IConfigurationSource
{
    public LinesProvider? Provider { get; private set; }
    public IConfigurationProvider Build(IConfigurationBuilder builder) => Provider = new LinesProvider(read);
}

public sealed class LinesProvider(Func<string> read) : ConfigurationProvider
{
    public override void Load()
    {
        var data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in read().Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.StartsWith('#')) continue;
            var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
            if (parts.Length != 2) throw new FormatException($"Bad line: {line}");
            data[parts[0].Replace("__", ConfigurationPath.KeyDelimiter)] = parts[1];
        }
        Data = data;                     // swap the whole dictionary only after a successful parse
    }

    public void Refresh() { Load(); OnReload(); }
}
```

</details>

## 5. 🟡 Межполевая проверка

**Задача:** `PoolValidator : IValidateOptions<PoolOptions>` возвращает **все** ошибки сразу: `Min >= 0`, `Max >= 1`, `Min <= Max`, `Timeout > 0`.

<details><summary>Подсказка</summary>

`ValidateOptionsResultBuilder.AddError` и `Build`.

</details>

<details><summary>Решение</summary>

```csharp
public sealed class PoolOptions
{
    public int Min { get; set; }
    public int Max { get; set; } = 10;
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}

public sealed class PoolValidator : IValidateOptions<PoolOptions>
{
    public ValidateOptionsResult Validate(string? name, PoolOptions o)
    {
        var errors = new ValidateOptionsResultBuilder();
        if (o.Min < 0) errors.AddError("Min must not be negative.");
        if (o.Max < 1) errors.AddError("Max must be positive.");
        if (o.Min > o.Max) errors.AddError($"Min ({o.Min}) must not exceed Max ({o.Max}).");
        if (o.Timeout <= TimeSpan.Zero) errors.AddError("Timeout must be positive.");
        return errors.Build();
    }
}
```

</details>

## 6. 🔴 `OnChange` без повторов

**Задача:** расширение `monitor.OnDistinctChange(key, handler)` вызывает `handler`, только когда значение `key(options)` действительно изменилось (для имени по умолчанию), и возвращает `IDisposable` для отписки.

<details><summary>Подсказка</summary>

Запомните ключ при подписке, сравнивайте в обработчике под `Lock`: уведомления могут прийти из разных потоков.

</details>

<details><summary>Решение</summary>

```csharp
public static class MonitorExtensions
{
    // File watchers may report one edit several times; report only real value changes.
    public static IDisposable OnDistinctChange<TOptions, TKey>(this IOptionsMonitor<TOptions> monitor,
        Func<TOptions, TKey> key, Action<TOptions> changed)
    {
        var gate = new Lock();
        var last = key(monitor.CurrentValue);
        return monitor.OnChange((value, name) =>
        {
            if (name != Options.DefaultName) return;
            var next = key(value);
            lock (gate)
            {
                if (EqualityComparer<TKey>.Default.Equals(last, next)) return;
                last = next;
            }
            changed(value);
        })!;
    }
}
```

Тест задаёт `1 → 2 → 2 → 3` и получает `[2, 3]`. Настоящая причина повторов — наблюдатель за файлами, который сообщает об одной записи дважды ([подвох](expert.ru.md#onchange-может-прийти-дважды)).

</details>
