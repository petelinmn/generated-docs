---
title: "Безопасность архитектуры: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 15-security-architecture
part: 3
tags: [system-design, security, threat-modeling, stride, authorization, password-hashing, zero-trust]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Безопасность архитектуры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Проектирование API](../05-api-design/basics.ru.md), [11 · Архитектурные стили](../11-architecture-styles/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Предыдущие модули добавляли системе части: сервисы, очереди, кэши, реплики. Каждая часть и каждая связь между ними — место, где может появиться уязвимость. Исправить небезопасную архитектуру после инцидента намного дороже, чем задать вопросы заранее. Этот модуль даёт способ задавать такие вопросы (моделирование угроз) и разбирает две ошибки, которые встречаются чаще всего: проверка прав без учёта конкретного объекта и неправильное хранение паролей.

**Модель угроз** — описание того, что и от кого защищается, где проходят границы доверия и что может пойти не так. Модуль отвечает на вопросы:

1. **Как систематически искать угрозы** (STRIDE).
2. **Почему мало проверить, что пользователь вошёл**, и как проверять доступ к конкретному объекту.
3. **Как хранить пароли**, чтобы утечка базы не раскрыла их.

После модуля можно разобрать архитектуру по схеме STRIDE, написать проверку доступа с учётом арендатора (tenant) и владельца и хэшировать пароли без типичных ошибок. Подробнее об атаках и защите кода — в треках [Безопасность приложений](../../../application-security/overview.ru.md), [Криптография](../../../cryptography/overview.ru.md) и [Идентификация](../../../identity/overview.ru.md).

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект:

```bash
dotnet new console -o security
cd security
```

Файлы `Ex01_Passwords.cs` и `Ex03_ObjectAuthorization.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Дополнительные пакеты не нужны. Сквозной пример — многоарендное (multi-tenant) приложение с документами: у каждой организации-арендатора свои пользователи и документы.

## Границы доверия и STRIDE

Аналогия: здание с пропусками. Входная дверь проверяет пропуск, но этого мало: нужно знать, в какие комнаты пускают владельца пропуска, кто следит за журналом входов и что будет, если пропуск потеряют. Модель угроз — обход здания с вопросом «что тут может пойти не так?».

Начать нужно с **границ доверия**: линий, на которых данные переходят из менее доверенной области в более доверенную. Браузер пользователя, внешнее API, соседний сервис, база данных — всё это разные области. Данные, пришедшие через границу, не считаются безопасными, пока их не проверили.

```mermaid
flowchart LR
    U[Браузер пользователя] -- граница доверия: интернет --> G[Шлюз API]
    G -- граница: внутренняя сеть --> S[Сервис заказов]
    S --> D[(База данных)]
    P[Внешний платёжный API] -- граница доверия --> S
```

На каждой границе и в каждом компоненте задают шесть вопросов по схеме **STRIDE**, названной по первым буквам угроз:

| Угроза | Суть | Типичная защита |
|---|---|---|
| Spoofing (подмена) | выдать себя за другого | аутентификация |
| Tampering (изменение) | изменить данные в пути или на хранении | подписи, права доступа, TLS |
| Repudiation (отказ от действия) | отрицать, что действие было совершено | журнал аудита |
| Information disclosure (раскрытие) | получить данные, не предназначенные для себя | шифрование, авторизация |
| Denial of service (отказ в обслуживании) | сделать систему недоступной | лимиты, [rate limiting](../09-reliability-patterns/basics.ru.md) |
| Elevation of privilege (повышение прав) | получить больше прав, чем положено | минимальные привилегии |

Пример: для связи «Шлюз API → Сервис заказов» по STRIDE получается: подмена (любой ли в сети может вызвать сервис?), изменение (шифруется ли канал?), отказ (записывается ли, кто вызвал?), раскрытие (что попадает в логи?), отказ в обслуживании (есть ли лимиты?), повышение прав (может ли сервис делать только нужное?). Для найденных угроз выбирают защиту, исходя из цены ущерба и цены защиты; остальные принимают осознанно. Аутентификация между сервисами и принцип «нулевого доверия» разобраны в [продвинутой теории](advanced.ru.md#между-сервисами).

## Авторизация на уровне объекта

**Аутентификация** отвечает на вопрос «кто это?», **авторизация** — «что ему разрешено?». Частая ошибка — проверить только факт входа: пользователь авторизован в системе, значит, может запросить `GET /documents/42`. Но он может подставить чужой идентификатор, и если сервер не проверяет, чей это документ, он отдаст чужие данные. Такая уязвимость называется **BOLA** (broken object level authorization) и стоит первой в списке OWASP API Security Top 10.

Правило: доступ проверяется для каждой пары «пользователь — объект» на сервере, по умолчанию запрещено всё, что явно не разрешено. Файл `Ex03_ObjectAuthorization.cs`:

```csharp
// Example: object level authorization: check the object, not only the login.
// Module: system-design/15-security-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Authorization"
namespace SecurityDesign.Examples;

public sealed record User(string Id, string Tenant, bool IsAdmin = false);
public sealed record Document(int Id, string Tenant, string OwnerId);

public static class DocumentAccess
{
    // Deny by default: access exists only where a rule grants it.
    public static bool CanRead(User user, Document document) =>
        user.Tenant == document.Tenant && (user.Id == document.OwnerId || user.IsAdmin);

    // "Not found" for a forbidden object does not reveal that it exists.
    public static Document? Find(User user, int id, IReadOnlyDictionary<int, Document> documents) =>
        documents.TryGetValue(id, out Document? d) && CanRead(user, d) ? d : null;
}
```

`CanRead` разрешает доступ, только если пользователь из того же арендатора и либо владелец, либо администратор. Метод `Find` возвращает документ или `null`: для запрещённого и для несуществующего объекта ответ одинаков, поэтому злоумышленник не узнает, что объект существует. Начало `Program.cs`:

```csharp
using SecurityDesign.Examples;

// Object-level authorization.
var docs = new Dictionary<int, Document>
{
    [1] = new(1, "acme", "alice"),
    [2] = new(2, "acme", "bob"),
    [3] = new(3, "globex", "carol"),
};
var alice = new User("alice", "acme");
var adminAcme = new User("root", "acme", IsAdmin: true);
var adminGlobex = new User("root2", "globex", IsAdmin: true);
Console.WriteLine($"alice reads own #1: {DocumentAccess.Find(alice, 1, docs) is not null}");
Console.WriteLine($"alice reads bob's #2: {DocumentAccess.Find(alice, 2, docs) is not null}");
Console.WriteLine($"alice reads other tenant #3: {DocumentAccess.Find(alice, 3, docs) is not null}");
Console.WriteLine($"admin of acme reads #2: {DocumentAccess.Find(adminAcme, 2, docs) is not null}");
Console.WriteLine($"admin of acme reads #3: {DocumentAccess.Find(adminAcme, 3, docs) is not null}");
Console.WriteLine($"admin of globex reads #2: {DocumentAccess.Find(adminGlobex, 2, docs) is not null}");
Console.WriteLine($"missing #99 and forbidden #3 look the same: {DocumentAccess.Find(alice, 99, docs) == DocumentAccess.Find(alice, 3, docs)}");
```

```text
alice reads own #1: True
alice reads bob's #2: False
alice reads other tenant #3: False
admin of acme reads #2: True
admin of acme reads #3: False
admin of globex reads #2: False
missing #99 and forbidden #3 look the same: True
```

Разбор. Алиса читает свой документ, но не чужой (`#2` принадлежит Бобу) и не документ другой организации (`#3`). Администратор организации `acme` читает любые документы своей организации (`#2`), но не чужой (`#3`): права администратора ограничены арендатором. Администратор `globex` не видит `#2`. Последняя строка: запрос несуществующего `#99` и запрещённого `#3` даёт одинаковый результат `null`, поэтому по ответу нельзя перебирать, какие идентификаторы заняты. В веб-API такой результат превращается в 404, а не в 403. Проверка выполняется на сервере: скрытая кнопка в интерфейсе защитой не является.

## Хранение паролей

Если база утекла, пароли в открытом виде раскрыты полностью, а хэш без соли (`SHA256(password)`) подбирается по готовым таблицам и перебирается миллиардами вариантов в секунду. Хранят не пароль, а результат **медленной** функции выработки ключа с **солью**:

- **соль** — случайная строка, уникальная для каждого пароля: одинаковые пароли дают разные записи, и готовые таблицы бесполезны;
- **медленная функция** (PBKDF2, scrypt, Argon2id) настраивается так, чтобы одна проверка занимала доли секунды: для пользователя это незаметно, а для перебора миллиардов вариантов — непосильная цена;
- **параметры хранятся вместе с хэшем**, чтобы их можно было повысить позже;
- сравнение выполняется за **постоянное время** (`CryptographicOperations.FixedTimeEquals`), иначе по времени ответа можно угадывать байты.

Файл `Ex01_Passwords.cs` реализует это на PBKDF2 из стандартной библиотеки .NET:

```csharp
// Example: password hashing with PBKDF2, a random salt and a constant-time comparison.
// Module: system-design/15-security-architecture (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Password"
// In an ASP.NET Core application use ASP.NET Core Identity instead of your own code.
using System.Security.Cryptography;

namespace SecurityDesign.Examples;

public static class Passwords
{
    private const int Iterations = 600_000; // OWASP recommendation for PBKDF2-HMAC-SHA256

    public static string Hash(string password, int iterations = Iterations)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);

        // The parameters are stored with the hash, so they can be raised later.
        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public static bool Verify(string password, string stored)
    {
        string[] parts = stored.Split('.');
        byte[] expected = Convert.FromBase64String(parts[2]);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
            password, Convert.FromBase64String(parts[1]), int.Parse(parts[0]), HashAlgorithmName.SHA256, expected.Length);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
```

Это учебный пример: в ASP.NET Core используйте Identity, который делает то же самое и умеет обновлять параметры. Продолжение `Program.cs`:

```csharp
// Hashing: the same password gives different records; the parameters travel with the hash.
string h1 = Passwords.Hash("correct horse");
string h2 = Passwords.Hash("correct horse");
Console.WriteLine($"same password, same record: {h1 == h2}");
string[] parts = h1.Split('.');
Console.WriteLine($"iterations: {parts[0]}, salt bytes: {Convert.FromBase64String(parts[1]).Length}, key bytes: {Convert.FromBase64String(parts[2]).Length}");
Console.WriteLine($"verify right: {Passwords.Verify("correct horse", h1)}, wrong: {Passwords.Verify("battery staple", h1)}");
```

```text
same password, same record: False
iterations: 600000, salt bytes: 16, key bytes: 32
verify right: True, wrong: False
```

Разбор. Один и тот же пароль дал две разные записи (`False`): соль случайна. Запись состоит из трёх частей, `600000.<соль>.<ключ>`: число итераций, 16 байт соли и 32 байта ключа. Проверка верного пароля проходит, неверного нет. Если когда-нибудь потребуется больше итераций, новые записи будут создаваться с новым числом, а старые продолжат проверяться по сохранённому.

| Алгоритм (рекомендации OWASP) | Параметры |
|---|---|
| Argon2id (предпочтительно) | минимум 19 МиБ памяти, 2 итерации, 1 поток |
| scrypt | N=2^17, r=8, p=1 |
| PBKDF2-HMAC-SHA256 (когда нужен FIPS) | 600 000 итераций |

## Когда использовать

| Ситуация | Что выбрать |
|---|---|
| Проектирование новой системы или крупного изменения | моделирование угроз по STRIDE на схеме с границами доверия |
| Любой доступ к объекту по идентификатору из запроса | проверка прав на объект на сервере |
| Многоарендное приложение | идентификатор арендатора в каждой проверке и запросе |
| Хранение паролей собственной системой | Argon2id или PBKDF2 с солью; лучше готовая подсистема (Identity) |
| Пользователи входят через внешнего провайдера | не хранить пароли вовсе: OIDC ([Идентификация](../../../identity/overview.ru.md)) |
| Секреты (ключи, строки подключения) | хранилище секретов, не репозиторий |

| Подход | Сильные стороны | Слабые стороны |
|---|---|---|
| Проверка при каждом запросе к объекту | точна, учитывает владельца | нужно не забыть в каждом месте |
| Проверка только входа | просто | BOLA: доступ к чужим данным |
| Права по роли без объекта | компактно | роль «админ» видит всё, включая чужие организации |
| Централизованная политика (например, middleware, фильтры) | единое место | сложнее выразить правила по объектам |
| Собственная реализация хэширования | контроль | высокий риск ошибок |
| Готовая подсистема (ASP.NET Core Identity, внешний провайдер) | проверена, обновляется | зависимость и настройка |

См. также [Безопасность приложений](../../../application-security/overview.ru.md) и [JWT-аутентификация в ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что произойдёт с результатом для <code>adminAcme</code> и документа #3, если убрать из <code>CanRead</code> сравнение арендаторов?</summary>

Администратор организации `acme` начнёт читать документ организации `globex`: условие `user.IsAdmin` дало бы доступ к любому документу. Это типичная утечка между арендаторами; сравнение арендатора ставят первым и обязательным условием.

</details>

<details>
<summary>2. Почему <code>Find</code> возвращает <code>null</code> и для запрещённого, и для несуществующего объекта, а не разные результаты?</summary>

Разные ответы («нет доступа» и «не найдено») позволяют перебором идентификаторов выяснить, какие объекты существуют. Одинаковый ответ не раскрывает этого. Цена: диагностика для легитимного пользователя менее понятна, поэтому причину пишут в журнал, а клиенту не показывают.

</details>

<details>
<summary>3. Что изменится, если сохранять в записи только хэш, но не число итераций?</summary>

Число итераций станет константой в коде. Стоит изменить её, и все старые записи перестанут проверяться: придётся навсегда оставить старое значение или сбрасывать пароли. Параметры в записи позволяют создавать новые записи с большим числом итераций, а старые проверять по сохранённому.

</details>

## Типичные ошибки новичков

- ❌ `SHA256(password)` → ✅ медленная функция с уникальной солью.
- ❌ Проверять только факт входа → ✅ проверять права на объект при каждом обращении.
- ❌ Секрет в репозитории → ✅ хранилище секретов и переменные окружения.
- ❌ Скрывать кнопку вместо проверки на сервере → ✅ проверять на сервере.
- ❌ Права администратора без границ арендатора → ✅ арендатор в каждом условии.
- ❌ Разные ответы «запрещено» и «не найдено» → ✅ одинаковый ответ для обоих случаев.
- ❌ Свой алгоритм шифрования или хэширования → ✅ проверенные библиотеки.

## Итоги

- Модель угроз начинается с границ доверия; схема STRIDE задаёт шесть вопросов к каждому компоненту и связи.
- Аутентификация отвечает «кто это», авторизация — «что ему можно»; проверять нужно каждую пару «пользователь — объект» на сервере.
- По умолчанию доступ запрещён; ответ для запрещённого и несуществующего объекта одинаков.
- Пароли хранят как результат медленной функции с уникальной солью, параметры лежат рядом с хэшем, сравнение выполняется за постоянное время.
- Секреты не хранят в репозитории, а готовые подсистемы (Identity, внешний провайдер) надёжнее своих.

**Дальше:** все предыдущие модули относились к одному региону. Что делать, если регион недоступен целиком, разбирает [мультирегиональность и аварийное восстановление](../16-multi-region-and-dr/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — между сервисами, подпись запросов, zero trust, SSRF
- До этого: [14 · Наблюдаемость и SLO](../14-observability-and-slo/basics.ru.md)
- Следующий модуль: [16 · Мультирегиональность и DR](../16-multi-region-and-dr/basics.ru.md)
- Аналог: [Безопасность приложений](../../../application-security/overview.ru.md)
- Аналог: [Криптография](../../../cryptography/overview.ru.md)
- Аналог: [JWT-аутентификация](../../../csharp/recipes/jwt-auth/overview.ru.md)

## Источники

- [OWASP: Password Storage](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [STRIDE](https://learn.microsoft.com/azure/security/develop/threat-modeling-tool-threats)
- [OWASP API Security Top 10: BOLA](https://owasp.org/API-Security/editions/2023/en/0xa1-broken-object-level-authorization/)
