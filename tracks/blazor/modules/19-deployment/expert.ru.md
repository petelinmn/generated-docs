---
title: "Blazor: развёртывание — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 19-deployment
part: 3
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Blazor: развёртывание — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

При публикации SDK собирает манифест статических файлов, а `MapStaticAssets` раздаёт по нему заранее сжатые файлы с отпечатками в именах и заголовками кеширования. Скрипт `blazor.web.js` попадает в приложение тем же путём — как статический ресурс из пакета платформы.

## Проверки состояния

`AddHealthChecks` и `MapHealthChecks("/healthz")` дают адрес для балансировщика или Kubernetes. Различайте:

- liveness — процесс жив; иначе перезапустить;
- readiness — можно ли слать новых клиентов; перед остановкой экземпляр отвечает отказом (см. [упражнение 1](exercises.ru.md)).

Остановка экземпляра обрывает его circuit-ы: планируйте плавную замену и сохраняйте важное состояние вне памяти.

## Статический хостинг WebAssembly

Серверу нужно отдавать `index.html` на любой внутренний адрес, правильные типы файлов и сжатые копии — см. [упражнение 3](exercises.ru.md).

## Справочник

| Что | Зачем |
|---|---|
| `dotnet publish -c Release` | готовый каталог |
| `RequiresAspNetWebAssets` | гарантировать скрипт Blazor в результате |
| `ASPNETCORE_ENVIRONMENT` | окружение, по умолчанию `Production` |
| `ASPNETCORE_HTTP_PORTS` | порты; в образе — 8080 |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | доверять заголовкам прокси |
| `UsePathBase`, `<BasePath />` | работа под подпутём |
| `PersistKeysToFileSystem`, `SetApplicationName` | общие ключи |
| `MapHealthChecks` | проверка состояния |
| Azure SignalR Service | вынести соединения из приложения |

## Подвохи

### Подвох: страница открывается, но «мёртвая»

Так выглядят сразу несколько ошибок: не загрузился `blazor.web.js`, прокси не пропускает WebSocket, неверный `base href`. Консоль браузера показывает, какая именно.

### Подвох: ключи без шифрования

При сохранении в папку Data Protection предупреждает, что ключи лежат незашифрованными. Ограничьте доступ к тому или добавьте `ProtectKeysWith…`.

### Подвох: таймаут прокси короче keep-alive

Прокси закрывает «молчащее» соединение, и клиент постоянно переподключается. `proxy_read_timeout` должен быть больше интервала keep-alive.

### Подвох: Git Bash меняет аргументы

`--PathBase=/shop` в Git Bash на Windows превращается в путь Windows. Задайте `MSYS_NO_PATHCONV=1`.

## Компромиссы и альтернативы

- **Один большой экземпляр или несколько.** Несколько переживают сбой, но требуют привязки и общих ключей.
- **Свой SignalR или Azure SignalR Service.** Сервис снимает соединения с приложения, но это внешняя зависимость.
- **Образ из SDK без Dockerfile** (`dotnet publish /t:PublishContainer`) проще, но даёт меньше контроля.

## Вопросы с собеседований

**1. Что нужно прокси для Interactive Server?**

<details><summary>Ответ</summary>

Пропускать WebSocket, передавать заголовки и держать привязку сессии.

</details>

**2. Зачем общие ключи Data Protection?**

<details><summary>Ответ</summary>

Чтобы любой экземпляр мог расшифровать то, что зашифровал другой.

</details>

**3. Как разместить standalone WebAssembly?**

<details><summary>Ответ</summary>

Как статические файлы с перенаправлением внутренних адресов на `index.html`.

</details>

**4. Что делает `UsePathBase`?**

<details><summary>Ответ</summary>

Отделяет префикс пути, чтобы маршрутизация работала без него.

</details>

**5. Почему опасно доверять forwarded-заголовкам от всех?**

<details><summary>Ответ</summary>

Клиент может подделать свой адрес и схему.

</details>

**6. Чем liveness отличается от readiness?**

<details><summary>Ответ</summary>

Первая решает, перезапускать ли, вторая — слать ли трафик.

</details>

**7. Что происходит с circuit-ами при обновлении приложения?**

<details><summary>Ответ</summary>

Они обрываются вместе со старым экземпляром.

</details>

**8. Почему приложение в контейнере не слушает 80?**

<details><summary>Ответ</summary>

Образы ASP.NET Core по умолчанию используют 8080 и непривилегированного пользователя.

</details>

**9. Зачем многоступенчатый `Dockerfile`?**

<details><summary>Ответ</summary>

В итоговом образе нет SDK и исходников.

</details>

**10. Страница открылась, а кнопки не работают. С чего начать?**

<details><summary>Ответ</summary>

С консоли и вкладки сети браузера: скрипт и WebSocket.

</details>

## Связанные материалы

- Дальше: [20 · Архитектура приложения](../20-architecture/expert.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Host and deploy Blazor WebAssembly](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/webassembly/?view=aspnetcore-11.0)
- [Health checks](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-11.0)
- [Map static assets](https://learn.microsoft.com/aspnet/core/fundamentals/static-files?view=aspnetcore-11.0)
