---
title: "Практикум: Контейнеризация ASP.NET Core"
lang: ru
track: docker
kind: recipe
doc: practice
slug: containerize-dotnet-app
part: 2
tags: [docker,dotnet,aspnet-core,multi-stage-build,dockerfile,non-root,nuget]
versions: "Docker 29.6, .NET SDK 10.0.302, ASP.NET Core runtime 10.0.10"
status: draft
updated: 2027-01-02
---

# Практикум: Контейнеризация ASP.NET Core

🌐 **Русский** · [English](practice.en.md)

Приложение ASP.NET Core собирается в SDK-образе, затем переносится в маленький runtime-образ. Дальше проверяются кэш NuGet, пользователь, чтение настроек из окружения и остановка.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен только Docker: .NET SDK на компьютере не понадобится. Образы SDK и runtime вместе занимают больше гигабайта. Порт 18141 должен быть свободен.

```bash
docker pull -q mcr.microsoft.com/dotnet/sdk:10.0
docker pull -q mcr.microsoft.com/dotnet/aspnet:10.0
mkdir -p /tmp/dr-dotnet && cd /tmp/dr-dotnet
cat > Web.csproj <<'EOT'
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
EOT
cat > Program.cs <<'EOT'
var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/", (IConfiguration config) => new { message = config["Greeting"] ?? "hello", user = Environment.UserName });

app.Run();
EOT
printf 'bin/\nobj/\n.git\n' > .dockerignore
ls -A
```

```text
mcr.microsoft.com/dotnet/sdk:10.0
mcr.microsoft.com/dotnet/aspnet:10.0
.dockerignore
Program.cs
Web.csproj
```

## Часть 1. Один этап: SDK в итоговом образе

```bash
cat > Dockerfile.single <<'EOT'
FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app
ENTRYPOINT ["dotnet", "/app/Web.dll"]
EOT
docker build -q -f Dockerfile.single -t learn/dn:single .
docker run --rm --entrypoint sh learn/dn:single -c 'dotnet --list-sdks; ls /src'
```

```text
sha256:<id>
10.0.405 [/usr/share/dotnet/sdk]
Dockerfile.single
Program.cs
Web.csproj
bin
obj
```

**Проверка:** в образе лежат SDK и исходники — для работы приложения не нужно ни то ни другое.

## Часть 2. Два этапа

```bash
cat > Dockerfile <<'EOT'
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Web.csproj .
RUN dotnet restore
COPY Program.cs .
RUN dotnet publish -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Web.dll"]
EOT
docker build -q -t learn/dn:multi .
docker image ls learn/dn --format 'table {{.Tag}}\t{{.Size}}'
docker run --rm --entrypoint sh learn/dn:multi -c 'dotnet --list-sdks; echo "sdks listed above"; ls /app'
```

```text
sha256:<id>
TAG       SIZE
multi     342MB
single    1.3GB
sdks listed above
Web
Web.deps.json
Web.dll
Web.pdb
Web.runtimeconfig.json
Web.staticwebassets.endpoints.json
web.config
```

**Проверка:** список SDK пуст, в `/app` только результат публикации, образ меньше в несколько раз.

## Часть 3. Запуск

Базовые образы .NET 8 и новее слушают порт 8080, а не 80: порт ниже 1024 обычно требует прав root.

```bash
docker run -d --name learn-dn -p 18141:8080 learn/dn:multi >/dev/null
for i in $(seq 1 40); do curl -sf localhost:18141/ >/dev/null && break; sleep 0.5; done
curl -s localhost:18141/; echo
docker exec learn-dn id
docker logs learn-dn 2>&1 | grep listening
```

```text
{"message":"hello","user":"app"}
uid=1654(app) gid=1654(app) groups=1654(app)
      Now listening on: http://[::]:8080
```

**Проверка:** приложение отвечает, процесс работает от пользователя `app`.

## Часть 4. Кэш пакетов

```bash
sed -i 's/?? "hello"/?? "hello again"/' Program.cs
docker build --progress=plain -t learn/dn:multi . 2>&1 | grep -E '\[build [3-6]/6\]|CACHED' | sort -V -s
```

```text
#8 CACHED
#9 CACHED
#9 [build 3/6] COPY Web.csproj .
#10 CACHED
#10 [build 4/6] RUN dotnet restore
#11 [build 5/6] COPY Program.cs .
#12 [build 6/6] RUN dotnet publish -c Release --no-restore -o /app
#13 CACHED
```

**Проверка:** у `dotnet restore` стоит `CACHED`, заново выполнены только `COPY Program.cs` и `dotnet publish`.

## Часть 5. Настройки из окружения

Один образ работает в разных средах: значения приходят из переменных окружения, пересборка не нужна.

```bash
docker rm -f learn-dn >/dev/null
docker run -d --name learn-dn -p 18141:9000 -e ASPNETCORE_HTTP_PORTS=9000 -e Greeting="hello from env" learn/dn:multi >/dev/null
for i in $(seq 1 40); do curl -sf localhost:18141/ >/dev/null && break; sleep 0.5; done
curl -s localhost:18141/; echo
```

```text
{"message":"hello from env","user":"app"}
```

## Часть 6. Остановка

```bash
docker stop learn-dn >/dev/null
docker logs learn-dn 2>&1 | grep -i 'shutting down'
docker inspect -f 'exit code {{.State.ExitCode}}' learn-dn
```

```text
      Application is shutting down...
exit code 0
```

**Проверка:** приложение получило `SIGTERM` и завершилось само, не дожидаясь принудительной остановки.

## Убрать за собой

Образы `sdk` и `aspnet` остаются: они пригодятся для следующих сборок. Удалить их можно командой `docker image rm`.

```bash
docker rm -f learn-dn
docker image rm learn/dn:single learn/dn:multi >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/dr-dotnet
```

```text
learn-dn
images removed
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
