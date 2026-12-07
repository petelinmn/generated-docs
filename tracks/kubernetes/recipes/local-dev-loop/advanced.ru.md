---
title: "Цикл разработки: продвинутая теория"
lang: ru
track: kubernetes
kind: recipe
doc: advanced
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2026-12-07
---

# Цикл разработки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Доступ с машины разработчика

```console
$ (kubectl -n learn-rdev port-forward svc/web 18161:80 > pf.log 2>&1 & echo $! > pf.pid); sleep 4; curl -s localhost:18161; kill $(cat pf.pid) 2>/dev/null; true
v3
```

`port-forward` держит туннель до одного пода; после перезапуска подов его нужно запустить заново.

## Копирование файлов без пересборки

`kubectl cp` кладёт файл в работающий контейнер, но процесс не перечитывает код сам:

```console
$ sleep 40
$ POD=$(kubectl -n learn-rdev get pod -l app=web -o jsonpath='{.items[0].metadata.name}'); sed 's/"v3"/"v4"/' app.py > patched.py; kubectl -n learn-rdev cp patched.py $POD:/tmp/app.py && echo copied
copied
$ kubectl -n learn-rdev exec deploy/web -- grep VERSION /tmp/app.py | head -1
VERSION = "v4"
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v3
```

Пауза `sleep 40` нужна, чтобы под прежней версии успел завершиться и обе команды попали в один под. Файл в контейнере есть, а ответ не изменился. Чтобы синхронизация имела смысл, приложению нужна перезагрузка кода (как в [Docker-рецепте](../../../docker/recipes/hot-reload-dev/overview.ru.md)), и изменения пропадут при пересоздании пода. `kubectl cp` требует `tar` в образе.

## Skaffold и Tilt

Оба следят за файлами, собирают образ, загружают его в локальный кластер и обновляют манифесты; умеют синхронизировать файлы без пересборки и пробрасывать порты. Минимальная конфигурация Skaffold:

```yaml
apiVersion: skaffold/v4beta11
kind: Config
build:
  artifacts:
    - image: learn/dev-web
manifests:
  rawYaml:
    - k8s.yaml
```

Команда `skaffold dev` запускает цикл, а при выходе удаляет созданные ресурсы.

> ⚠️ Проверить: Skaffold и Tilt не установлены и не запускались; конфигурация и их поведение — по документации.

## Частые ошибки

- **Тег `latest`:** по умолчанию для него `imagePullPolicy: Always`, и кластер пойдёт в реестр.
- **Забыть `kind load`:** `ImagePullBackOff` или `ErrImagePull`.
- **Тот же тег** и ожидание обновления.
- **Копить образы на узле:** периодически удаляйте старые.
- **Запустить цикл в чужом контексте:** фиксируйте `--context` в скрипте.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [21 · Диагностика](../../modules/21-troubleshooting/overview.ru.md)

## Источники

- [Kubernetes: port-forward](https://kubernetes.io/docs/tasks/access-application-cluster/port-forward-access-application-cluster/)
- [Skaffold: Getting started](https://skaffold.dev/docs/quickstart/)
- [Tilt: Tutorial](https://docs.tilt.dev/tutorial/index.html)
