---
title: "Вход с Identity — эксплуатация и крайние случаи"
lang: ru
track: blazor
kind: recipe
doc: expert
slug: identity-auth
part: 2
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Вход с Identity — эксплуатация и крайние случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

При входе `SignInManager` строит `ClaimsPrincipal` из пользователя, его утверждений (claims) и ролей. Обработчик cookie шифрует его ключами Data Protection и кладёт в cookie. На следующих запросах сервер расшифровывает cookie и не обращается к базе, пока не подошло время проверить метку безопасности.

Отсюда два следствия: несколько экземпляров приложения должны разделять ключи Data Protection, а изменения прав доходят до пользователя с задержкой.

## Справочник

| Задача | Средство |
|---|---|
| создать пользователя | `UserManager.CreateAsync` |
| войти по паролю | `SignInManager.PasswordSignInAsync` |
| войти без пароля после регистрации | `SignInManager.SignInAsync` |
| выйти | `SignInManager.SignOutAsync` |
| роль | `AddRoles`, `AddToRoleAsync`, `RoleManager` |
| закрыть страницу | `[Authorize]`, `Roles`, `Policy` |
| закрыть разметку | `AuthorizeView` |
| проверить в коде | `IAuthorizationService.AuthorizeAsync` |
| завершить сессии | `UpdateSecurityStampAsync` |
| правило пароля | `PasswordOptions`, `IPasswordValidator<T>` |
| двухфакторный вход, ключи доступа (passkeys) | страницы шаблона `--auth Individual` |

## Подвохи

### Подвох: `AddToRoleAsync` не меняет метку

Роль добавлена, а открытые сессии о ней не знают и метка не изменилась. Чтобы старые cookie перепроверились, вызовите `UpdateSecurityStampAsync`; чтобы пользователь сразу увидел новую роль в своей сессии — `RefreshSignInAsync` или повторный вход.

### Подвох: выход не отзывает украденный cookie

`SignOutAsync` удаляет cookie в браузере пользователя. Копия cookie остаётся действительной, пока не сменится метка или не истечёт срок.

### Подвох: ключи Data Protection

Если ключи не сохраняются между перезапусками или не общие для экземпляров, пользователей «выкидывает», а формы падают с ошибкой защиты от подделки.

### Подвох: страницы входа в интерактивном режиме

Если всё приложение интерактивное, страницам учётной записи всё равно нужен статический рендеринг: в .NET для этого есть `[ExcludeFromInteractiveRouting]`.

### Подвох: `EnsureCreated`

Удобно для примера, но не умеет изменять схему. В настоящем приложении используйте миграции.

## Компромиссы и альтернативы

- **Identity или внешний провайдер.** С OpenID Connect пароли и многофакторный вход не ваша забота, зато появляется зависимость.
- **Cookie или токены.** Для браузерного приложения на том же сайте cookie проще и безопаснее хранения токенов в JavaScript.
- **Роли или политики.** Политика выражает правило («оплаченный тариф»), роли — только принадлежность к группе.

## Вопросы с собеседований

**1. Чем аутентификация отличается от авторизации?**

<details><summary>Ответ</summary>

Первая выясняет, кто пользователь, вторая — что ему можно.

</details>

**2. Почему вход делают в static SSR?**

<details><summary>Ответ</summary>

Cookie записывается в HTTP-ответ, а в интерактивном соединении ответа нет.

</details>

**3. Что такое метка безопасности?**

<details><summary>Ответ</summary>

Значение пользователя, копия которого лежит в cookie; смена значения делает старые cookie недействительными при проверке.

</details>

**4. Изменили роль. Когда она подействует?**

<details><summary>Ответ</summary>

После нового входа или обновления cookie; без смены метки старая сессия живёт со старыми правами.

</details>

**5. Зачем общий ключ Data Protection?**

<details><summary>Ответ</summary>

Чтобы любой экземпляр мог расшифровать cookie.

</details>

**6. Защищает ли `AuthorizeView` данные?**

<details><summary>Ответ</summary>

Только не рисует их; сервис всё равно должен проверять права.

</details>

**7. Что такое открытое перенаправление?**

<details><summary>Ответ</summary>

Переход по адресу из запроса на чужой сайт.

</details>

**8. Почему одно сообщение для двух ошибок входа?**

<details><summary>Ответ</summary>

Чтобы не раскрывать, какие учётные записи существуют.

</details>

**9. Как Identity хранит пароли?**

<details><summary>Ответ</summary>

Как солёный медленный хеш (PBKDF2), не в открытом виде.

</details>

**10. Зачем выход методом POST?**

<details><summary>Ответ</summary>

Чтобы чужая страница не могла разлогинить пользователя ссылкой или картинкой; POST защищён токеном.

</details>

## Связанные материалы

- [12 · Аутентификация и авторизация](../../modules/12-authentication/expert.ru.md)
- [Дорожная карта](../../overview.ru.md)

## Источники

- [Data Protection configuration](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-11.0)
- [Cookie authentication](https://learn.microsoft.com/aspnet/core/security/authentication/cookie?view=aspnetcore-11.0)
- [Blazor interactive server-side rendering security](https://learn.microsoft.com/aspnet/core/blazor/security/interactive-server-side-rendering?view=aspnetcore-11.0)
- [Passkeys](https://learn.microsoft.com/aspnet/core/security/authentication/passkeys/?view=aspnetcore-11.0)
