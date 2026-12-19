---
title: "Практикум: Trivy"
lang: ru
track: kubernetes
kind: library
doc: practice
slug: trivy
part: 2
tags: [trivy, vulnerability-scanning, misconfiguration, secrets, practice]
versions: "Trivy 0.77.0, kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: Trivy

🌐 **Русский** · [English](practice.en.md)

Здесь все команды материала идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён. Число уязвимостей зависит от даты базы Trivy: у вас цифры будут другими, а смысл команд — тем же.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, интернет; для части 5 — кластер kind `learn` из [практикума модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md). Trivy и его кэш кладём во временную папку `/tmp/tv` (одна из двух команд):

```bash
mkdir -p /tmp/tv/bin && cd /tmp/tv
# Linux / WSL
curl -sSL https://github.com/aquasecurity/trivy/releases/download/v0.77.0/trivy_0.77.0_Linux-64bit.tar.gz | tar -xz -C /tmp/tv/bin trivy
# Git Bash on Windows
curl -sSL -o tv.zip https://github.com/aquasecurity/trivy/releases/download/v0.77.0/trivy_0.77.0_windows-64bit.zip && unzip -o -q tv.zip trivy.exe -d /tmp/tv/bin
```

```bash
export PATH=/tmp/tv/bin:$PATH          # only for this terminal
export TRIVY_CACHE_DIR=/tmp/tv/cache   # the vulnerability DB goes here, not into ~/.cache
trivy --version
```

```text
Version: 0.77.0
```

## Часть 1. Сканирование образа

Первый запуск скачивает базу уязвимостей (около 2 ГБ в кэше вместе с базой Java) — это минута-две:

```bash
trivy image --scanners vuln --severity HIGH,CRITICAL alpine:3.18.0
du -sh cache
```

```text
...
alpine:3.18.0 (alpine 3.18.0)
=============================
Total: 9 (HIGH: 6, CRITICAL: 3)

┌───────────────┬────────────────┬──────────┬────────┬───────────────────┬───────────────┬──────────────────────────────────────────────────────────┐
│    Library    │ Vulnerability  │ Severity │ Status │ Installed Version │ Fixed Version │                          Title                           │
├───────────────┼────────────────┼──────────┼────────┼───────────────────┼───────────────┼──────────────────────────────────────────────────────────┤
│ busybox       │ CVE-2022-48174 │ CRITICAL │ fixed  │ 1.36.0-r9         │ 1.36.1-r1     │ busybox: stack overflow vulnerability in ash.c leads to  │
...
│ libcrypto3    │ CVE-2023-5363  │ HIGH     │        │ 3.1.0-r4          │ 3.1.4-r0      │ openssl: Incorrect cipher key and IV length processing   │
...
│ musl          │ CVE-2025-26519 │          │        │ 1.2.4-r0          │ 1.2.4-r3      │ musl libc 0.9.13 through 1.2.5 before 1.2.6 has an       │
...
└───────────────┴────────────────┴──────────┴────────┴───────────────────┴───────────────┴──────────────────────────────────────────────────────────┘
1.9G	cache
```

Строки `INFO` (обнаружена ОС, число пакетов) идут в stderr; `--quiet` убирает их. Только итоги:

```bash
trivy image --quiet --scanners vuln alpine:3.18.0 | grep Total
trivy image --quiet --scanners vuln --severity HIGH,CRITICAL --ignore-unfixed alpine:3.18.0 | grep Total
trivy image --quiet --scanners vuln alpine:3.22 | grep Total
```

```text
Total: 49 (UNKNOWN: 0, LOW: 14, MEDIUM: 26, HIGH: 6, CRITICAL: 3)
Total: 9 (HIGH: 6, CRITICAL: 3)
Total: 43 (UNKNOWN: 0, LOW: 13, MEDIUM: 17, HIGH: 13, CRITICAL: 0)
```

Если образ уже есть в локальном Docker, Trivy сканирует локальную копию: у давно скачанного `alpine:3.22` результат хуже, чем у свежего.

## Часть 2. Порог для CI и исключения

`--exit-code 1` превращает находки в ненулевой код — так сборка падает:

```bash
trivy image --quiet --scanners vuln --severity CRITICAL --exit-code 1 alpine:3.18.0 > /dev/null; echo "exit=$?"
trivy image --quiet --scanners vuln --severity CRITICAL --exit-code 1 alpine:3.22 > /dev/null; echo "exit=$?"
```

```text
exit=1
exit=0
```

Исключение с объяснением — в `.trivyignore` в текущей папке:

```bash
printf '# busybox ash: our image never runs untrusted shell scripts\nCVE-2022-48174\n' > .trivyignore
trivy image --quiet --scanners vuln --severity HIGH,CRITICAL alpine:3.18.0 | grep Total
trivy image --quiet --scanners vuln --severity CRITICAL --exit-code 1 alpine:3.18.0 > /dev/null; echo "exit=$?"
trivy image --quiet --scanners vuln --severity HIGH,CRITICAL --format json alpine:3.18.0 > r.json
node -e 'const r=require("./r.json");for(const x of r.Results)for(const v of x.Vulnerabilities||[])console.log(v.PkgName,v.VulnerabilityID,v.Severity,v.FixedVersion)'
rm .trivyignore
```

```text
Total: 6 (HIGH: 6, CRITICAL: 0)
exit=0
libcrypto3 CVE-2023-5363 HIGH 3.1.4-r0
libcrypto3 CVE-2024-6119 HIGH 3.1.7-r0
libssl3 CVE-2023-5363 HIGH 3.1.4-r0
libssl3 CVE-2024-6119 HIGH 3.1.7-r0
musl CVE-2025-26519 HIGH 1.2.4-r3
musl-utils CVE-2025-26519 HIGH 1.2.4-r3
```

Один CVE убрал три строки: `busybox`, `busybox-binsh` и `ssl_client` — пакеты из одного исходника. JSON удобен для своих отчётов (здесь он разобран `node`; подойдёт и `jq`).

## Часть 3. Каталог проекта: зависимости, конфигурации, секреты

Проект со старыми зависимостями Python, рискованным подом, Dockerfile и токеном в файле настроек (токен выдуманный):

```bash
mkdir -p /tmp/tv/proj/k8s && cd /tmp/tv/proj
printf 'requests==2.19.0\nflask==0.12\n' > requirements.txt
printf 'GITHUB_TOKEN=ghp_%s\n' "abcdefghijklmnopqrstuvwxyz0123456789" > settings.env
cat > k8s/pod.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: risky}
spec:
  containers:
  - name: app
    image: nginx:latest
    securityContext: {privileged: true}
EOF
cat > Dockerfile <<'EOF'
FROM python:3.12-alpine
COPY . /app
CMD ["python", "/app/main.py"]
EOF
trivy fs --quiet . | grep -E 'Total|^=|\((pip|secrets)\)'          # default: vuln and secret
trivy fs --quiet --scanners vuln,misconfig,secret . | sed -n '/Report Summary/,/Legend/p'
```

```text
requirements.txt (pip)
======================
Total: 9 (UNKNOWN: 0, LOW: 1, MEDIUM: 4, HIGH: 4, CRITICAL: 0)
settings.env (secrets)
======================
Total: 1 (UNKNOWN: 0, LOW: 0, MEDIUM: 0, HIGH: 0, CRITICAL: 1)
Report Summary

┌──────────────────┬────────────┬─────────────────┬───────────────────┬─────────┐
│      Target      │    Type    │ Vulnerabilities │ Misconfigurations │ Secrets │
├──────────────────┼────────────┼─────────────────┼───────────────────┼─────────┤
│ requirements.txt │    pip     │        9        │         -         │    -    │
├──────────────────┼────────────┼─────────────────┼───────────────────┼─────────┤
│ Dockerfile       │ dockerfile │        -        │         2         │    -    │
├──────────────────┼────────────┼─────────────────┼───────────────────┼─────────┤
│ k8s/pod.yaml     │ kubernetes │        -        │        18         │    -    │
├──────────────────┼────────────┼─────────────────┼───────────────────┼─────────┤
│ settings.env     │    text    │        -        │         -         │    1    │
└──────────────────┴────────────┴─────────────────┴───────────────────┴─────────┘
Legend:
```

Сам секрет в отчёте замаскирован:

```bash
trivy fs --quiet --scanners secret . | grep -A7 'CRITICAL: GitHub'
```

```text
CRITICAL: GitHub (github-pat)
════════════════════════════════════════
GitHub Personal Access Token
────────────────────────────────────────
 settings.env:1 (offset: 13 bytes)
────────────────────────────────────────
   1 [ GITHUB_TOKEN=****************************************
   2
────────────────────────────────────────
```

Подвох: файлы с «example» в имени считаются образцами и пропускаются. Тот же токен в `sample.env.example` не найден:

```bash
cp settings.env sample.env.example
trivy fs --quiet --scanners secret . | grep '(secrets)'
rm sample.env.example
```

```text
settings.env (secrets)
```

## Часть 4. Ошибки конфигурации

```bash
trivy config --quiet k8s | grep -E 'Failures|KSV'
trivy config --quiet Dockerfile | grep -E 'Failures|^DS'
```

```text
Failures: 18 (UNKNOWN: 0, LOW: 11, MEDIUM: 4, HIGH: 3, CRITICAL: 0)
KSV-0001 (MEDIUM): Container 'app' of Pod 'risky' should set 'securityContext.allowPrivilegeEscalation' to false
KSV-0003 (LOW): Container 'app' of Pod 'risky' should add 'ALL' to 'securityContext.capabilities.drop'
...
KSV-0013 (MEDIUM): Container 'app' of Pod 'risky' should specify an image tag
KSV-0014 (HIGH): Container 'app' of Pod 'risky' should set 'securityContext.readOnlyRootFilesystem' to true
...
KSV-0017 (HIGH): Container 'app' of Pod 'risky' should set 'securityContext.privileged' to false
...
KSV-0118 (HIGH): pod risky in default namespace is using the default security context, which allows root privileges
Failures: 2 (UNKNOWN: 0, LOW: 1, MEDIUM: 0, HIGH: 1, CRITICAL: 0)
DS-0002 (HIGH): Specify at least 1 USER command in Dockerfile with non-root user as argument
DS-0026 (LOW): Add HEALTHCHECK instruction in your Dockerfile
```

`KSV-0013` — это `nginx:latest`: тег `latest` Trivy считает отсутствием тега.

## Часть 5. Сканирование кластера

Те же объекты в namespace `learn-trivy`:

```bash
kubectl config use-context kind-learn
kubectl create namespace learn-trivy
kubectl -n learn-trivy apply -f k8s/pod.yaml
kubectl -n learn-trivy create deployment web --image=nginx:1.29
kubectl -n learn-trivy rollout status deploy/web --timeout=120s
kubectl -n learn-trivy wait --for=condition=Ready pod/risky --timeout=120s
```

```text
Switched to context "kind-learn".
namespace/learn-trivy created
pod/risky created
deployment.apps/web created
deployment "web" successfully rolled out
pod/risky condition met
```

В Linux и WSL запустите `trivy k8s --include-namespaces learn-trivy --skip-images --disable-node-collector --report summary`. Сборка для Windows (0.77.0) в этом опыте вернула пустые таблицы без единой ошибки, поэтому здесь Trivy для Linux запускается в контейнере в сети `kind` с внутренним kubeconfig:

```bash
mkdir -p /tmp/tv/kc
kind get kubeconfig --name learn --internal > /tmp/tv/kc/config    # https://learn-control-plane:6443
MSYS_NO_PATHCONV=1 docker run --rm --network kind -v "$(cd /tmp/tv/kc && pwd -W 2>/dev/null || pwd)":/kc -e KUBECONFIG=/kc/config \
  aquasec/trivy:0.77.0 k8s --include-namespaces learn-trivy --skip-images --disable-node-collector --report summary --quiet | sed -n '/Workload/,/Severities/p'
```

```text
Workload Assessment
┌─────────────┬────────────────┬───────────────────┬────────────────────┬───────────────────┐
│  Namespace  │    Resource    │  Vulnerabilities  │ Misconfigurations  │      Secrets      │
│             │                ├───┬───┬───┬───┬───┼───┬───┬───┬────┬───┼───┬───┬───┬───┬───┤
│             │                │ C │ H │ M │ L │ U │ C │ H │ M │ L  │ U │ C │ H │ M │ L │ U │
├─────────────┼────────────────┼───┼───┼───┼───┼───┼───┼───┼───┼────┼───┼───┼───┼───┼───┼───┤
│ learn-trivy │ Deployment/web │   │   │   │   │   │   │ 3 │ 3 │ 10 │   │   │   │   │   │   │
│ learn-trivy │ Pod/risky      │   │   │   │   │   │   │ 3 │ 5 │ 10 │   │   │   │   │   │   │
└─────────────┴────────────────┴───┴───┴───┴───┴───┴───┴───┴───┴────┴───┴───┴───┴───┴───┴───┘
Severities: C=CRITICAL H=HIGH M=MEDIUM L=LOW U=UNKNOWN
```

`--skip-images` пропускает скачивание и сканирование образов (иначе — база уязвимостей ещё раз внутри контейнера и долгий скан), `--disable-node-collector` не запускает Job проверки нод в namespace `trivy-temp`. Даже Deployment «по умолчанию» получает 16 замечаний: у него нет `securityContext` и ресурсов.

## Убрать за собой

```bash
kubectl delete namespace learn-trivy
docker rmi aquasec/trivy:0.77.0 | tail -1
cd ~ && rm -rf /tmp/tv                  # the tool, the 2 GB cache, the project and the kubeconfig copy
```

```text
namespace "learn-trivy" deleted
Deleted: sha256:6c905f47039ccead7e05e9c452b9a880e02d5a410d7eb6b70fa71fd9f7f54a36
```

Новый терминал вернёт прежние `PATH` и `TRIVY_CACHE_DIR`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- `securityContext` и Pod Security Admission: [практикум модуля 17](../../modules/17-security/practice.ru.md)
