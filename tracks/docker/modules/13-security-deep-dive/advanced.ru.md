---
title: "Безопасность Docker: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Безопасность Docker: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## Не-root и привилегированные порты

```console
$ docker run --rm --user 10001 alpine:3.20 cat /proc/sys/net/ipv4/ip_unprivileged_port_start
0
$ docker run --rm --user 10001 --cap-drop ALL alpine:3.20 sh -c 'nc -l -p 80 -w 1; echo exit=$?'
nc: timeout
exit=1
$ docker run --rm --user 10001 alpine:3.20 sh -c 'id -u; touch /etc/x'
10001
touch: /etc/x: Permission denied
```

- В контейнерах Docker выставляет sysctl `net.ipv4.ip_unprivileged_port_start=0`, поэтому процесс с UID 10001 мог слушать порт 80 даже без capabilities (`nc` ждал соединения и завершился по таймауту, а не из-за отказа). Не нужно давать `NET_BIND_SERVICE` ради порта 80, но и рассчитывать на запрет не стоит.
- Не-root процесс не может изменить системные файлы: `touch /etc/x` вернул `Permission denied`.

## Что не отключает seccomp на этом окружении

```console
$ docker run --rm --security-opt seccomp=unconfined alpine:3.20 grep Seccomp: /proc/self/status
Seccomp:	2
$ docker run --rm --security-opt seccomp=unconfined alpine:3.20 unshare --pid --fork ps
unshare: unshare(0x20000000): Operation not permitted
```

> ⚠️ Проверить: в нашем Docker Desktop (WSL2) значение `Seccomp:` осталось `2` и при `seccomp=unconfined`; на обычном Linux-хосте ожидается `0`. Наблюдение, а не вывод о поведении Docker: проверяйте на целевой платформе.

`unshare` отклонён и без профиля: нужна ещё capability `CAP_SYS_ADMIN`. Защита слоёв независима: отключение одного не снимает остальные.

## Сокет Docker и привилегированный режим

Контейнер с доступом к `/var/run/docker.sock` может управлять демоном: запустить привилегированный контейнер с монтированием корня хоста — это эквивалент root на хосте. То же верно для `--privileged`. Не монтируйте сокет; если нужен API (CI), используйте изолированный демон (Docker-in-Docker, rootless, удалённый builder) и ограничивайте доступ.

## Секреты и цепочка поставки

- Секреты — через секреты сборки ([модуль 07](../07-multi-stage-and-buildkit/advanced.ru.md#секреты-сборки)) и файлы/хранилища во время запуска ([модуль 10](../10-runtime-configuration/overview.ru.md)).
- Базовые образы — из доверенных источников, закреплённые по дайджесту ([модуль 02](../02-images-and-registries/advanced.ru.md#закрепление-по-дайджесту)); регулярная пересборка.
- Подписи и аттестации (SBOM, provenance) — см. [модуль 15](../15-multi-platform-and-supply-chain/overview.ru.md).

## Лучшие практики

- Начинайте с «ничего нельзя» и добавляйте только нужное.
- Лимиты на память, процессы, CPU.
- Не монтируйте `docker.sock`, не используйте `--privileged`.
- Обновляйте ядро и Docker.

## Частые ошибки

- ❌ `--privileged` «на время отладки», забытый в production → ✅ узкие права.
- ❌ Сокет Docker внутри CI-контейнера без изоляции → ✅ отдельный демон или rootless.
- ❌ Секрет в слое образа → ✅ секреты сборки.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [Protect the Docker daemon socket — Docker Docs](https://docs.docker.com/engine/security/protect-access/)
- [Rootless mode — Docker Docs](https://docs.docker.com/engine/security/rootless/)
