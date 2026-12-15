---
title: "Безопасность контейнеров: экспертная теория"
lang: ru
track: infrastructure-security
kind: module
doc: expert
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
versions: "Ubuntu 24.04 (WSL2), Python 3.14; Docker/OCI (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Безопасность контейнеров: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Пространства имён.** Ядро поддерживает пространства для PID, сети, монтирования, UTS, IPC, пользователей и cgroup. В примере: в новом PID-пространстве процесс получает PID 1 (и видит несколько процессов вместо всех), в новом сетевом — только `lo` (проверено).

**Пользовательское пространство.** `unshare -U -r` сопоставляет внутренний UID 0 с внешним непривилегированным; внутри доступен полный набор возможностей (`000001ffffffffff`), но действуют они только над ресурсами этого пространства. Поэтому «root в контейнере» без `--privileged` и без rootless-режима опаснее, чем в пользовательском пространстве.

**Возможности.** Набор в `/proc/<pid>/status`: `CapEff` — эффективные. `capsh --drop=all` обнуляет их (проверено). Маска `a80425fb` расшифрована в 14 возможностей.

**`no_new_privs`.** Однажды включённый флаг наследуется и запрещает `execve` повышать права через setuid и файловые возможности (проверено: `NoNewPrivs: 1`).

**seccomp.** Фильтр системных вызовов на BPF: `Seccomp: 2` — режим фильтра (в обычном процессе без контейнера `0`, как показано в [усилении хоста](../02-host-hardening/expert.ru.md)).

**Побеги.** Типичные пути: привилегированный режим, доступ к сокету Docker, чувствительные монтирования хоста, уязвимости ядра и рантайма.

> ⚠️ Проверить: `docker run`, образы, `docker scan`/Trivy, профили seccomp и AppArmor не запускались: Docker-демона в тестовой среде нет. Проверены только механизмы ядра (пространства имён, возможности, `no_new_privs`) через `unshare`/`capsh`/`setpriv` в WSL2. Значение маски `a80425fb` как набора возможностей Docker по умолчанию и флаги `docker run` сверьте с документацией Docker.

## Справочник

| Механизм | Назначение | Проверка |
|---|---|---|
| namespaces | изоляция видимости | `unshare` |
| cgroups | лимиты ресурсов | `--memory`, `--cpus` |
| capabilities | дробные привилегии | `capsh --decode`, `CapEff` |
| `no_new_privs` | запрет повышения прав | `NoNewPrivs` |
| seccomp | фильтр системных вызовов | `Seccomp` |
| rootless | демон не от root | пользовательское пространство |
| `USER` | не root в образе | линтер Dockerfile |
| digest | неизменяемая ссылка на образ | `@sha256:` |

## Подвохи

### Подвох 1. Root внутри контейнера

`id -u` = 0 внутри пространства имён ещё не значит root хоста (проверено), но без rootless/ограничений это риск побега.

### Подвох 2. Сокет Docker

Монтирование `/var/run/docker.sock` равносильно root на хосте.

### Подвох 3. `latest` и теги

Тег изменяемый; линтер ловит `latest` и отсутствие digest (проверено).

### Подвох 4. Секрет в слое образа

Удаление в следующем слое не убирает его из предыдущего; `ENV` с токеном — ещё и виден всем.

### Подвох 5. `USER` не задан

По умолчанию root: линтер даёт `runs as root` (проверено).

### Подвох 6. Контейнер ≠ ВМ

Общее ядро: для недоверенного кода нужна песочница.

## Чек-лист code review

- [ ] Образ минимальный, закреплён по digest, собирается из проверенного Dockerfile.
- [ ] `USER` не root, `--cap-drop=ALL` и только нужные возможности.
- [ ] `no-new-privileges`, свой/стандартный seccomp, `--read-only`.
- [ ] Нет `--privileged`, host-режимов и сокета Docker.
- [ ] Заданы лимиты ресурсов.
- [ ] Образы сканируются при сборке и регулярно; секретов в слоях нет.
- [ ] Хост усилен и обновляется (общее ядро).

## Вопросы с собеседований

**1. Чем контейнер отличается от виртуальной машины?**

<details><summary>Ответ</summary>

Это процесс на общем ядре, изолированный namespaces/cgroups/capabilities/seccomp.

</details>

**2. (Подвох) (Подвох) `id -u` показывает 0 в `unshare -U -r`. Это root хоста?**

<details><summary>Ответ</summary>

Нет: внутреннее отображение на непривилегированного пользователя (проверено).

</details>

**3. Что делает `--cap-drop=ALL`?**

<details><summary>Ответ</summary>

Сбрасывает все возможности (`CapEff` становится нулём, проверено через `capsh --drop=all`).

</details>

**4. Что значит `NoNewPrivs: 1`?**

<details><summary>Ответ</summary>

Процесс и потомки не могут повысить права через setuid и файловые возможности.

</details>

**5. (Подвох) (Подвох) Почему опасно монтировать сокет Docker?**

<details><summary>Ответ</summary>

Он даёт управление демоном, а значит root-доступ к хосту.

</details>

**6. Почему `FROM ubuntu:latest` плох?**

<details><summary>Ответ</summary>

Тег изменяемый: сборка невоспроизводима; закрепляйте по digest.

</details>

**7. Зачем многоэтапная сборка?**

<details><summary>Ответ</summary>

Инструменты сборки не попадают в итоговый образ: меньше поверхность атаки.

</details>

**8. (Подвох) (Подвох) Секрет удалили в следующем слое Dockerfile. Он исчез?**

<details><summary>Ответ</summary>

Нет: остался в предыдущем слое образа.

</details>

**9. Когда контейнера недостаточно?**

<details><summary>Ответ</summary>

Для недоверенного кода: нужна песочница с отдельным ядром (gVisor, Kata).

</details>

**10. Что даёт rootless-режим?**

<details><summary>Ответ</summary>

Побег даёт права обычного пользователя, а не root хоста.

</details>

## Шпаргалка

```text
namespaces + cgroups + caps + seccomp + no_new_privs
USER не root   --cap-drop=ALL   read-only
без --privileged и docker.sock
образ: slim, digest, скан, без секретов
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [Docker: Security](https://docs.docker.com/engine/security/)
- [Docker: Dockerfile best practices](https://docs.docker.com/build/building/best-practices/)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [seccomp(2)](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [CIS Docker Benchmark](https://www.cisecurity.org/benchmark/docker)
