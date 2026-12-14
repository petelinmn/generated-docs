---
title: "Рецепт: вход с ASP.NET Core Identity"
lang: ru
track: blazor
kind: recipe
doc: overview
slug: identity-auth
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Рецепт: вход с ASP.NET Core Identity

🌐 **Русский** · [English](overview.en.md)

## Коротко

Регистрация, вход, выход, роли и защищённые страницы в Blazor Web App. Пользователей и пароли хранит ASP.NET Core Identity, вход держится на cookie, а страницы входа рисуются статическим серверным рендерингом (static SSR), потому что только там можно записать cookie в HTTP-ответ.

## Ключевые идеи

- `UserManager` управляет учётными записями, `SignInManager` — входом.
- `[Authorize]` закрывает страницу, `AuthorizeView` — часть разметки.
- Роли записаны в cookie: после изменения прав обновляют метку безопасности (security stamp).
- Адрес возврата после входа обязательно проверяют.

## Минимальный пример

```razor
@page "/profile"
@attribute [Authorize]

<AuthorizeView Roles="Admin">
    <p>Only administrators see this.</p>
</AuthorizeView>
```

## Когда применять, а когда нет

- ✅ Приложение само хранит пользователей.
- ✅ Нужны роли, блокировка после неудачных попыток, свои правила паролей.
- ❌ Вход уже есть у организации: используйте OpenID Connect и внешний провайдер.
- ❌ Клиент — отдельное приложение, которому нужны токены для многих API.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальное рабочее решение |
| [2. Продвинутая теория](advanced.ru.md) | вход, выход, интерактивные страницы |
| [3. Экспертная теория](expert.ru.md) | эксплуатация и подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | приложение и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor identity-auth level 6` |

## Связанные материалы

- [12 · Аутентификация и авторизация](../../modules/12-authentication/overview.ru.md)
- [18 · Безопасность](../../modules/18-security/overview.ru.md)
- [Хранение паролей](../../../cryptography/modules/04-password-storage/overview.ru.md)
- Безопасность приложений: [Контроль доступа](../../../application-security/modules/05-access-control/overview.ru.md)
