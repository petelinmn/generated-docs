---
title: "Безопасность API: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# Безопасность API: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Лимиты

```csharp
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("per-user", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Request.Headers["X-User"].ToString(),
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 3, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
app.UseRateLimiter();
app.MapGet("/items", (int? size) => $"size={Math.Clamp(size ?? 20, 1, 100)}").RequireRateLimiting("per-user");
```

Пять запросов подряд:

```text
alice /items?size=1000000: 200 size=100
alice /items?size=-5: 200 size=1
alice /items: 200 size=20
alice /items: 429
bob /items: 200 size=20
```

Заголовок `X-User` здесь только для демонстрации: клиент присылает что угодно и обходит лимит. В настоящем приложении ключ берут из проверенной личности, а для анонимных — из адреса с учётом прокси.

Кроме частоты ограничивают: размер тела, длину списков и строк, глубину вложенности, время выполнения, число одновременных запросов и расходы на платные внешние услуги.

## Функции администратора

Не полагайся на то, что адрес `/admin/users` никому не известен. Права на функцию проверяются так же, как на объект, и по умолчанию запрещают.

## Чужие API

Ответ партнёра — такой же внешний ввод: проверяй схему и размер, ставь тайм-аут, не следуй за перенаправлениями вслепую и кодируй значения перед выводом.

## Инвентаризация

Список конечных точек, версий и хостов, владелец у каждого. Старая `/v1` без новых проверок и тестовый стенд с настоящими данными — частые точки входа. Спецификацию OpenAPI удобно использовать как инвентарь, но в рабочей среде решай, кому она доступна.

## Лучшие практики

- Один шлюз для входа, лимитов и логов, но права на объекты — в сервисе.
- Постраничная выдача везде, где есть списки.
- `Cache-Control: no-store` для личных данных.
- Одинаковые ответы на «нет пользователя» и «неверный пароль».

## Частые ошибки

- ❌ Лимит только по IP: общие адреса наказывают многих, а ботнет его обходит.
- ❌ Счётчик лимита в памяти при нескольких экземплярах → ✅ общий или делённый лимит.
- ❌ Доверять `X-Forwarded-For` от кого угодно → ✅ только от своего прокси.

## Связанные материалы

- [Распределённый rate limiter](../../../system-design/recipes/distributed-rate-limiter/overview.ru.md)

## Источники

- [ASP.NET Core: Rate limiting middleware](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- [OWASP API4:2023](https://api-security.owasp.org/editions/2023/en/0xa4-unrestricted-resource-consumption)
