---
title: "Безопасность контейнеров: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
versions: "Ubuntu 24.04 (WSL2), Python 3.14; Docker/OCI (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Безопасность контейнеров: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [усиление хоста](../02-host-hardening/basics.ru.md), [Docker](../../../docker/overview.ru.md) · **Время:** ~2 ч

Механизмы ядра запущены в Ubuntu 24.04 (WSL2); Dockerfile-проверка — на Python 3.14. Вывод скопирован из запуска.

## Что изолирует контейнер

Контейнер — обычный процесс Linux. Изоляцию создаёт ядро:

| Механизм | Что ограничивает |
|---|---|
| пространства имён (namespaces) | что процесс «видит»: PID, сеть, монтирования, пользователи |
| cgroups | сколько ресурсов (ЦП, память) |
| возможности (capabilities) | какие привилегированные операции доступны |
| seccomp | какие системные вызовы разрешены |
| `no_new_privs` | запрет получать права через setuid и файловые возможности |

Попробуем механизмы напрямую, без Docker:

```bash
unshare -U -r id -u
unshare -U -r grep CapEff /proc/self/status
unshare -U -r capsh --drop=all -- -c 'grep CapEff /proc/self/status'
setpriv --no-new-privs grep NoNewPrivs /proc/self/status
unshare -U -r -p -f --mount-proc sh -c 'echo pid=$$'
unshare -U -r -n sh -c 'cat /proc/net/dev | tail -n +3 | cut -d: -f1 | tr -d " "'
```

```text
0
CapEff:	000001ffffffffff
CapEff:	0000000000000000
NoNewPrivs:	1
pid=1
lo
```

- `unshare -U -r id -u` → `0`: в пользовательском пространстве имён процесс «root», но лишь внутри него;
- `CapEff` с полным набором, затем `capsh --drop=all` → `0000000000000000`: возможности сброшены;
- `NoNewPrivs: 1` — флаг включён;
- в новом PID-пространстве процесс видит себя как `pid=1`;
- в новом сетевом пространстве есть только интерфейс `lo`.

## Возможности

Root разбит на отдельные возможности. Docker по умолчанию оставляет урезанный набор; маска расшифровывается так:

```bash
capsh --decode=00000000a80425fb
```

```text
0x00000000a80425fb=cap_chown,cap_dac_override,cap_fowner,cap_fsetid,cap_kill,cap_setgid,cap_setuid,cap_setpcap,cap_net_bind_service,cap_net_raw,cap_sys_chroot,cap_mknod,cap_audit_write,cap_setfcap
```

Лишние возможности убирают (`--cap-drop=ALL`) и добавляют только нужные, например `NET_BIND_SERVICE`.

## Образ и Dockerfile

Хороший образ: минимальная база (slim, distroless), версия закреплена по digest, пользователь не root, без секретов. Простая проверка Dockerfile:

```dockerfile
FROM ubuntu:latest
ADD https://example.com/tool.sh /tool.sh
RUN curl -s https://example.com/install | sh
ENV API_TOKEN=abc123
COPY . /app
CMD ["/app/run"]
```

```dockerfile
FROM python:3.13-slim@sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef
RUN useradd --system --uid 10001 app
COPY --chown=app app/ /app/
USER 10001
CMD ["python", "/app/main.py"]
```

```python
def lint(text):
    out = []
    lines = [l.strip() for l in text.splitlines() if l.strip() and not l.startswith("#")]
    for l in lines:
        ins, _, arg = l.partition(" ")
        ins = ins.upper()
        if ins == "FROM":
            img = arg.split()[0]
            if img.endswith(":latest") or (":" not in img and "@" not in img):
                out.append(f"unpinned base image: {img}")
            elif "@sha256:" not in img:
                out.append(f"tag without digest: {img}")
        if ins == "ADD" and re.match(r"https?://", arg):
            out.append("ADD from URL (use COPY or verify checksum)")
        if ins == "RUN" and re.search(r"curl[^|]*\|\s*(sh|bash)", arg):
            out.append("pipe to shell")
        if ins == "ENV" and re.search(r"(?i)(token|password|secret|key)\s*=", arg):
            out.append("secret in ENV")
    users = [l for l in lines if l.upper().startswith("USER ")]
    if not users or users[-1].split()[1] in ("root", "0"):
        out.append("runs as root (no non-root USER)")
    return out
```

```text
bad -> ['unpinned base image: ubuntu:latest', 'ADD from URL (use COPY or verify checksum)', 'pipe to shell', 'secret in ENV', 'runs as root (no non-root USER)']
good -> no findings
```

Плохой Dockerfile даёт пять замечаний; хороший — ни одного.

> ⚠️ Проверить: `docker run`, образы, `docker scan`/Trivy, профили seccomp и AppArmor не запускались: Docker-демона в тестовой среде нет. Проверены только механизмы ядра (пространства имён, возможности, `no_new_privs`) через `unshare`/`capsh`/`setpriv` в WSL2. Значение маски `a80425fb` как набора возможностей Docker по умолчанию и флаги `docker run` сверьте с документацией Docker.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [Docker: Security](https://docs.docker.com/engine/security/)
- [Docker: Dockerfile best practices](https://docs.docker.com/build/building/best-practices/)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [seccomp(2)](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [CIS Docker Benchmark](https://www.cisecurity.org/benchmark/docker)
