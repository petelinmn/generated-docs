---
title: "Безопасность контейнеров: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
versions: "Ubuntu 24.04 (WSL2), Python 3.14; Docker/OCI (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Безопасность контейнеров: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Профили и запуск

Рекомендуемый запуск (описание, не запускалось): `--user 10001`, `--cap-drop=ALL`, `--security-opt no-new-privileges`, `--read-only`, ограничения памяти и ЦП, свой профиль seccomp. Запрещены `--privileged`, `--pid=host`, `--network=host` и монтирование `/var/run/docker.sock`: сокет даёт полный контроль над хостом.

## Образы

- Минимальная база уменьшает поверхность атаки и число уязвимостей.
- Многоэтапная сборка: компилятор и инструменты не попадают в итоговый образ.
- Закрепление по digest защищает от подмены тега ([цепочка поставок](../09-supply-chain-and-artifacts/overview.ru.md)).
- Сканирование образов на известные уязвимости при сборке и регулярно после ([управление уязвимостями](../10-vulnerability-management/overview.ru.md)).
- Секреты передаются при запуске, а не зашиваются в слои образа ([секреты](../04-secrets-management/basics.ru.md)).

## Rootless и пользовательские пространства имён

В rootless-режиме демон и контейнеры работают от обычного пользователя; root внутри контейнера отображается на непривилегированный UID хоста (как показано через `unshare -U -r`). Побег из контейнера даёт права обычного пользователя, а не root.

## Когда контейнера мало

Контейнеры делят ядро: уязвимость ядра — общий риск. Для недоверенного кода используют песочницы с отдельным ядром или лёгкой виртуализацией (gVisor, Kata Containers). Для привычных сервисов хватает контейнера с урезанными правами.

## Ошибки

- Запуск от root «по умолчанию».
- Тег `latest` и необновляемые образы.
- Монтирование каталогов хоста с записью.
- Отсутствие лимитов — один контейнер съедает хост.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [Docker: Security](https://docs.docker.com/engine/security/)
- [Docker: Dockerfile best practices](https://docs.docker.com/build/building/best-practices/)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [seccomp(2)](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [CIS Docker Benchmark](https://www.cisecurity.org/benchmark/docker)
