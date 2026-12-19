---
title: "Practicum: Trivy"
lang: en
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

# Practicum: Trivy

🌐 [Русский](practice.ru.md) · **English**

Here all the material's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed. The number of vulnerabilities depends on the date of the Trivy database: your numbers will differ, while the meaning of the commands stays the same.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, internet access; for part 5, the kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md). Trivy and its cache go into the temporary folder `/tmp/tv` (one of the two commands):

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

## Part 1. Scanning an image

The first run downloads the vulnerability database (about 2 GB in the cache together with the Java database), which takes a minute or two:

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

The `INFO` lines (the detected OS, the number of packages) go to stderr; `--quiet` removes them. Only the totals:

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

If the image is already in the local Docker, Trivy scans the local copy: an `alpine:3.22` pulled long ago scores worse than a fresh one.

## Part 2. A CI threshold and exceptions

`--exit-code 1` turns findings into a non-zero exit code, and that is how a build fails:

```bash
trivy image --quiet --scanners vuln --severity CRITICAL --exit-code 1 alpine:3.18.0 > /dev/null; echo "exit=$?"
trivy image --quiet --scanners vuln --severity CRITICAL --exit-code 1 alpine:3.22 > /dev/null; echo "exit=$?"
```

```text
exit=1
exit=0
```

An exception with its reason goes into `.trivyignore` in the current folder:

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

One CVE removed three lines: `busybox`, `busybox-binsh` and `ssl_client` are packages built from one source. JSON is handy for your own reports (here `node` parses it; `jq` works as well).

## Part 3. A project folder: dependencies, configuration, secrets

A project with old Python dependencies, a risky pod, a Dockerfile and a token in a settings file (the token is made up):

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

The secret itself is masked in the report:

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

The gotcha: files with "example" in the name count as samples and are skipped. The same token in `sample.env.example` is not found:

```bash
cp settings.env sample.env.example
trivy fs --quiet --scanners secret . | grep '(secrets)'
rm sample.env.example
```

```text
settings.env (secrets)
```

## Part 4. Misconfigurations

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

`KSV-0013` is about `nginx:latest`: Trivy treats the `latest` tag as no tag.

## Part 5. Scanning the cluster

The same objects in the `learn-trivy` namespace:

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

On Linux and WSL run `trivy k8s --include-namespaces learn-trivy --skip-images --disable-node-collector --report summary`. The Windows build (0.77.0) returned empty tables without a single error in this experiment, so here the Linux Trivy runs in a container on the `kind` network with the internal kubeconfig:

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

`--skip-images` skips pulling and scanning images (otherwise the vulnerability database is downloaded again inside the container and the scan is long), `--disable-node-collector` does not start the node-checking Job in the `trivy-temp` namespace. Even a "default" Deployment gets 16 findings: it has no `securityContext` and no resources.

## Cleaning up

```bash
kubectl delete namespace learn-trivy
docker rmi aquasec/trivy:0.77.0 | tail -1
cd ~ && rm -rf /tmp/tv                  # the tool, the 2 GB cache, the project and the kubeconfig copy
```

```text
namespace "learn-trivy" deleted
Deleted: sha256:6c905f47039ccead7e05e9c452b9a880e02d5a410d7eb6b70fa71fd9f7f54a36
```

A new terminal brings back the old `PATH` and `TRIVY_CACHE_DIR`.

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- `securityContext` and Pod Security Admission: [module 17 practicum](../../modules/17-security/practice.en.md)
