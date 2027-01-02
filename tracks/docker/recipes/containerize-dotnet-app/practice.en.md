---
title: "Practicum: Containerizing ASP.NET Core"
lang: en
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

# Practicum: Containerizing ASP.NET Core

🌐 [Русский](practice.ru.md) · **English**

An ASP.NET Core application is built in the SDK image and then moved to a small runtime image. After that come the NuGet cache, the user, settings from the environment and the shutdown.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Only Docker is needed: no .NET SDK on the computer. The SDK and runtime images together take over a gigabyte. Port 18141 must be free.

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

## Part 1. A single stage: the SDK in the final image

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

**Check:** the image holds the SDK and the sources; the running application needs neither.

## Part 2. Two stages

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

**Check:** the SDK list is empty, `/app` holds only the publish output, and the image is several times smaller.

## Part 3. Running

Base images of .NET 8 and later listen on port 8080, not 80: a port below 1024 usually needs root.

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

**Check:** the application answers, and the process runs as the `app` user.

## Part 4. The package cache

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

**Check:** `dotnet restore` is `CACHED`; only `COPY Program.cs` and `dotnet publish` ran again.

## Part 5. Settings from the environment

One image works in different environments: values come from environment variables, with no rebuild.

```bash
docker rm -f learn-dn >/dev/null
docker run -d --name learn-dn -p 18141:9000 -e ASPNETCORE_HTTP_PORTS=9000 -e Greeting="hello from env" learn/dn:multi >/dev/null
for i in $(seq 1 40); do curl -sf localhost:18141/ >/dev/null && break; sleep 0.5; done
curl -s localhost:18141/; echo
```

```text
{"message":"hello from env","user":"app"}
```

## Part 6. Stopping

```bash
docker stop learn-dn >/dev/null
docker logs learn-dn 2>&1 | grep -i 'shutting down'
docker inspect -f 'exit code {{.State.ExitCode}}' learn-dn
```

```text
      Application is shutting down...
exit code 0
```

**Check:** the application received `SIGTERM` and exited by itself, without a forced kill.

## Cleaning up

The `sdk` and `aspnet` images stay: the next builds will use them. Remove them with `docker image rm` if they are not needed.

```bash
docker rm -f learn-dn
docker image rm learn/dn:single learn/dn:multi >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/dr-dotnet
```

```text
learn-dn
images removed
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
