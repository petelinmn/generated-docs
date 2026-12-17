---
title: "03 · Образ фонового воркера"
lang: ru
track: docker
kind: code-review
doc: task
slug: 03-worker-image
part: 3
tags: [code-review]
versions: "Docker Engine 29, Compose 5, BuildKit"
status: draft
updated: 2026-12-16
---


# 03 · Образ фонового воркера 🔴

🌐 **Русский** · [English](03-worker-image.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Образ воркера: каждую секунду он сообщает, что жив. Скрипт воркера встроен в Dockerfile (heredoc `COPY <<EOF`), чтобы весь PR был в одном файле.

Требования:

- Сообщения воркера видны в `docker logs`.
- `docker stop` останавливает воркер сразу и корректно: код выхода `0`, сообщение `worker stopped`.
- Оркестратор видит состояние: у образа есть `HEALTHCHECK`, который становится `healthy`, пока воркер жив.
- Образ собирается минимальным числом слоёв.

## Код

`Dockerfile`:

```dockerfile
FROM alpine:3.22
COPY <<'EOF' /worker.sh
#!/bin/sh
echo "worker started"
while true; do
  date >> /data/heartbeat
  sleep 1
done
EOF
RUN chmod +x /worker.sh
CMD /worker.sh
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера, 2 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 4 · блокер · скрипт — PID 1 без обработчика `SIGTERM`**

Процесс с PID 1 в контейнере не получает действий по умолчанию для сигналов: без собственного обработчика `SIGTERM` он игнорируется. `docker stop` ждёт 10 секунд и убивает процесс `SIGKILL`, код выхода `137`, сообщения о завершении нет. Нужен `trap '...; exit 0' TERM INT`. А чтобы `trap` срабатывал сразу, а не после текущего `sleep`, ждут `sleep 1 & wait $!`: встроенная `wait` прерывается сигналом.

**Комментарий к PR:** «Добавь `trap` для `TERM` и `INT`»

</details>

<details><summary>Проблема 2</summary>

**Строка 6 · блокер · сообщение уходит в файл в несуществующем каталоге, а не в stdout**

Каталога `/data` в образе нет, поэтому `date >> /data/heartbeat` каждую секунду печатает «can't create ... nonexistent directory», а записи так и нет. Но и при существующем каталоге требование «видно в `docker logs`» не выполнено: `docker logs` показывает только stdout и stderr процесса, файлы внутри контейнера он не читает. Контейнерный процесс пишет логи в stdout: `echo "heartbeat $(date +%s)"`.

**Комментарий к PR:** «Блокер: пиши в stdout, а не в файл»

</details>

<details><summary>Проблема 3</summary>

**Строка 10 · мелочь · лишний слой ради `chmod`**

`RUN chmod` создаёт отдельный слой, а при `COPY` права проставляются бесплатно: `COPY --chmod=755 <<'EOF' /worker.sh`. Требование — минимум слоёв.

**Комментарий к PR:** «Используй `COPY --chmod`»

</details>

<details><summary>Проблема 4</summary>

**Строка 11 · важно · `CMD` в shell-форме**

`CMD /worker.sh` превращается в `/bin/sh -c /worker.sh`: PID 1 — оболочка, а скрипт — её дочерний процесс, и сигналы, отправленные контейнеру, получает оболочка, а не скрипт. Даже с `trap` в скрипте он не получил бы `SIGTERM`. Используй exec-форму (`ENTRYPOINT ["/worker.sh"]`), тогда скрипт сам становится PID 1.

**Комментарий к PR:** «Используй exec-форму»

</details>

<details><summary>Проблема 5</summary>

**Строка 11 · важно · нет `HEALTHCHECK`**

Для оркестратора процесс жив, пока он не завершился, даже если воркер завис. Требование — состояние `healthy` по признаку работы воркера: воркер обновляет файл `/tmp/alive`, а `HEALTHCHECK` проверяет, что файл свежий (`find /tmp/alive -mmin -1`).

**Комментарий к PR:** «Добавь `HEALTHCHECK` по свежести файла»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 5.** Бесконечный цикл — нормальная форма долгоживущего воркера, а не «зависший процесс»: остановка идёт по сигналу, как и должна. Замечание тут нужно только к тому, чем и как цикл прерывается.

</details>

<details><summary>Замечания вне счёта</summary>

Закрепление базы по дайджесту (`alpine:3.22@sha256:...`) стоит рассмотреть, но тег с минорной версией для воркера допустим.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/worker-image/Dockerfile](code/fixed/worker-image/Dockerfile), [code/tests/worker-image.bats](code/tests/worker-image.bats).

```bash
cd tracks/docker/code-review/code
bats tests/worker-image.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Dockerfile](../modules/03-dockerfile/overview.ru.md)
- [Конфигурация во время выполнения](../modules/10-runtime-configuration/overview.ru.md)
- [Внутреннее устройство Docker](../modules/12-internals/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Dockerfile reference: ENTRYPOINT (exec form and signals)](https://docs.docker.com/reference/dockerfile/#entrypoint)
- [Dockerfile reference: HEALTHCHECK](https://docs.docker.com/reference/dockerfile/#healthcheck)
- [docker stop](https://docs.docker.com/reference/cli/docker/container/stop/)
- [Dockerfile reference: COPY --chmod and heredocs](https://docs.docker.com/reference/dockerfile/#copy)

</details>
