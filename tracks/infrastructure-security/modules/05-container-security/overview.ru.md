---
title: "Безопасность контейнеров"
lang: ru
track: infrastructure-security
kind: module
doc: overview
slug: 05-container-security
part: 1
levels: [1, 2, 3, 4]
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
versions: "Ubuntu 24.04 (WSL2), Python 3.14; Docker/OCI (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Безопасность контейнеров

🌐 **Русский** · [English](overview.en.md)

## Коротко

Контейнер — не виртуальная машина, а процесс на общем ядре, изолированный пространствами имён (namespaces), ограниченный cgroups, урезанный по возможностям (capabilities) и фильтру системных вызовов (seccomp). Безопасность контейнеров — это безопасный образ (минимальный, закреплённый, без секретов, проверенный сканером), запуск не от root с минимальными правами и защита самого хоста.

## Ключевые идеи

- Изоляция ядра: пространства имён (PID, сеть, пользователи, монтирования) создают «свой» вид системы.
- Привилегии делятся на возможности (capabilities); контейнеру оставляют минимум.
- `no_new_privs` и seccomp не дают получить лишние права и вызывать лишние системные вызовы.
- Не запускать от root: непривилегированный пользователь внутри контейнера.
- Образ: минимальная база, закреплённая по digest, без секретов, с проверкой сканером.
- Файловая система только для чтения, лимиты ресурсов, без `--privileged` и без сокета Docker.
- Rootless-режим: даже вырвавшийся процесс — не root на хосте.

## Минимальный пример

```bash
unshare -U -r grep CapEff /proc/self/status
unshare -U -r capsh --drop=all -- -c 'grep CapEff /proc/self/status'
```

```text
CapEff:	000001ffffffffff
CapEff:	0000000000000000
```

## Когда применять, а когда нет

- ✅ Любые контейнеры в production, особенно с доступом из сети.
- ✅ Сборка образов в CI: сканирование и проверка Dockerfile.
- ❌ Считать контейнер надёжной границей для недоверенного кода: ядро общее.
- ❌ `--privileged` и монтирование сокета Docker «чтобы заработало».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | пространства имён, возможности, no_new_privs |
| [2. Продвинутая](advanced.ru.md) | образ и Dockerfile, пользователь, сканирование |
| [3. Экспертная](expert.ru.md) | seccomp, rootless, побеги, подвохи, чек-лист |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: управление секретами](../04-secrets-management/overview.ru.md)
- [Следующий модуль: безопасность Kubernetes](../06-kubernetes-security/overview.ru.md)
- [Docker: безопасность](../../../docker/overview.ru.md)
- [Linux: пространства имён и cgroups](../../../linux/overview.ru.md)
- [Усиление хоста](../02-host-hardening/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
