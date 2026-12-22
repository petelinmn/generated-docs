---
title: "Квиз: справочник DI, Options и Configuration"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, service-lifetime, configuration, options-pattern, options-validation]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# Квиз: справочник DI, Options и Configuration

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Интерфейс `IStep` зарегистрирован дважды: `Validate`, затем `Save`. Что вернёт `GetRequiredService<IStep>()`?

- A. `Validate`
- B. `Save`
- C. исключение о двух регистрациях
- D. оба объекта

<details><summary>Ответ</summary>

**B.** Один запрос получает последнюю регистрацию; обе вернёт `GetServices<IStep>()`, причём в порядке регистрации. → [Базовая теория](basics.ru.md#несколько-регистраций-одного-интерфейса)

</details>

## 2. 🟢 Что выведет код?

```csharp
var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Mail:Host"] = "a" })
    .AddInMemoryCollection(new Dictionary<string, string?> { ["MAIL:HOST"] = "b" })
    .Build();
Console.WriteLine(config["mail:host"]);
```

<details><summary>Ответ</summary>

**`b`.** Ключи не чувствительны к регистру, а поздний источник перекрывает ранний. → [Базовая теория](basics.ru.md#конфигурация)

</details>

## 3. 🟢 Какой переменной окружения задать `Mail:Port`?

- A. `Mail:Port`
- B. `Mail__Port`
- C. `Mail.Port`
- D. `Mail_Port`

<details><summary>Ответ</summary>

**B.** Двойное подчёркивание заменяется на `:`; двоеточие в именах переменных не на всех системах допустимо. → [Базовая теория](basics.ru.md#какие-источники-бывают)

</details>

## 4. 🟢 Сервис должен читать настройки, которые меняются без перезапуска, и сам живёт всё время приложения. Что внедрять?

- A. `IOptions<T>`
- B. `IOptionsSnapshot<T>`
- C. `IOptionsMonitor<T>`
- D. `IConfiguration` и читать каждый раз строки

<details><summary>Ответ</summary>

**C.** `IOptions` не обновляется, `IOptionsSnapshot` scoped и в singleton не внедряется, D теряет типы и проверку. → [Базовая теория](basics.ru.md#шаблон-options)

</details>

## 5. 🟢 Что вернёт `monitor.Get("primray")`, если настроены только `"primary"` и `"backup"`?

<details><summary>Ответ</summary>

Объект со значениями по умолчанию, **без ошибки**. Именно поэтому имена настроек стоит держать в константах. → [Базовая теория](basics.ru.md#именованные-настройки)

</details>

## 6. 🟡 В каком порядке выполнятся настройщики?

```csharp
services.PostConfigure<Mail>(_ => Console.Write("post "));
services.Configure<Mail>(_ => Console.Write("first "));
services.Configure<Mail>(_ => Console.Write("second "));
_ = sp.GetRequiredService<IOptions<Mail>>().Value;
```

<details><summary>Ответ</summary>

**`first second post`.** Все `Configure` выполняются в порядке регистрации, а `PostConfigure` — после них, даже если зарегистрирован первым. → [Продвинутая теория](advanced.ru.md#options-порядок-настройки)

</details>

## 7. 🟡 Найдите ошибку

```csharp
services.AddScoped<AppDbContext>();
services.AddSingleton<PriceCache>();        // PriceCache(AppDbContext db)
```

<details><summary>Ответ</summary>

Захваченная зависимость: `PriceCache` держит один контекст базы всю жизнь приложения. `ValidateScopes` и `ValidateOnBuild` сообщат `Cannot consume scoped service … from singleton …`. Нужен `IServiceScopeFactory`. → [Продвинутая теория](advanced.ru.md#захваченная-зависимость)

</details>

## 8. 🟡 Какие утверждения об освобождении верны? (несколько ответов)

- A. контейнер освобождает созданные им сервисы в порядке, обратном созданию
- B. объект, переданный в `AddSingleton(instance)`, контейнер освободит
- C. транзиентный `IDisposable` из корневого провайдера освободится только с провайдером
- D. сервис только с `IAsyncDisposable` можно освободить синхронным `Dispose` области

<details><summary>Ответ</summary>

**A, C.** Готовый экземпляр принадлежит вам (B неверно). D бросает `InvalidOperationException`: нужен `DisposeAsync`. → [Продвинутая теория](advanced.ru.md#освобождение)

</details>

## 9. 🟡 Асинхронная проверка `Validate(async (o, ct) => …)` зарегистрирована без `ValidateOnStart`. Что будет на `IOptions<T>.Value`?

<details><summary>Ответ</summary>

`OptionsValidationException`: асинхронная проверка не выполняется на синхронном пути. С `ValidateOnStart` она запустится при старте хоста. → [Продвинутая теория](advanced.ru.md#асинхронная-проверка-net-11)

</details>

## 10. 🟡 Что выведет код?

```csharp
var holder = new Holder();   // Holder { List<string> Tags = ["default"] }
new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Tags:0"] = "x" })
    .Build().Bind(holder);
Console.WriteLine(string.Join(",", holder.Tags));
```

<details><summary>Ответ</summary>

**`default,x`.** Привязка дополняет список, а не заменяет. → [Экспертная теория](expert.ru.md#списки-дополняются-а-не-заменяются)

</details>

## 11. 🔴 Singleton зарегистрирован фабрикой, которая разрешает scoped-сервис из `sp`. Поймает ли это `ValidateOnBuild`?

<details><summary>Ответ</summary>

Нет: фабрики не анализируются, `ValidateOnBuild` строит планы только по конструкторам. Ошибка появится при первом разрешении (с `ValidateScopes`), а без проверок объект молча станет вечным. → [Экспертная теория](expert.ru.md#вопросы-с-собеседований)

</details>

## 12. 🔴 Почему `IOptionsSnapshot<T>` дорог на высоконагруженном сервисе?

- A. он блокирует все потоки
- B. он заново проходит все настройщики и привязку конфигурации в каждой области
- C. он читает файл с диска на каждый запрос
- D. он перекомпилирует тип

<details><summary>Ответ</summary>

**B.** Значение создаётся в каждой области, то есть на каждый запрос; в замере — 28 мкс и 3,3 КБ против десятков наносекунд у `IOptions`. Файл не читается: берутся данные провайдера в памяти. → [Экспертная теория](expert.ru.md#стоимость)

</details>

## 13. 🔴 Что сделает монитор, если после изменения файла настройки не проходят проверку?

<details><summary>Ответ</summary>

`OnChange` не вызывается, а следующее обращение к `CurrentValue` бросает `OptionsValidationException`. Приложение не падает само по себе. → [Экспертная теория](expert.ru.md#неверная-перезагрузка)

</details>
