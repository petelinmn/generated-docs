---
title: "Практикум: k9s: терминальный интерфейс кластера"
lang: ru
track: kubernetes
kind: library
doc: practice
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Практикум: k9s: терминальный интерфейс кластера

🌐 **Русский** · [English](practice.en.md)

В учебном пространстве имён есть рабочее приложение и сломанное. Сломанное нужно найти и починить, не выходя из k9s. Каждый шаг проверяется командой `kubectl` во втором терминале.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md).

k9s ставится на компьютер; в кластер он ничего не добавляет.

```bash
winget install Derailed.k9s                                  # Windows
brew install derailed/k9s/k9s                                # macOS, Linux
k9s version
```

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-k9s-try
kubectl -n learn-k9s-try create deployment web --image=nginx:1.29 --replicas=2
kubectl -n learn-k9s-try create deployment broken --image=nginx:1.29-no-such-tag
kubectl -n learn-k9s-try rollout status deployment/web --timeout=120s | tail -1
```

```text
Switched to context "kind-learn".
namespace/learn-k9s-try created
deployment.apps/web created
deployment.apps/broken created
deployment "web" successfully rolled out
```

## Часть 1. Запуск и навигация

```bash
k9s -n learn-k9s-try --context kind-learn
```

1. Введите `:deploy` и `Enter` — список Deployment. 2. Нажмите `Enter` на `web` — откроются его поды. 3. `Esc` возвращает назад. 4. `?` показывает клавиши текущего экрана. 5. `:q` закрывает программу.

Во втором терминале видны те же данные:

```bash
kubectl -n learn-k9s-try get deployments
```

```text
NAME     READY   UP-TO-DATE   AVAILABLE   AGE
broken   0/1     1            0           <age>
web      2/2     2            2           <age>
```

## Часть 2. Что сломано

1. Введите `:pod` — строка `broken-…` выделена цветом, `READY` равно `0/1`. 2. Нажмите на ней `d` (describe) и прокрутите до `Events`. 3. Вернитесь по `Esc`.

```bash
sleep 8
kubectl -n learn-k9s-try get pods
kubectl -n learn-k9s-try describe pod -l app=broken | grep -o 'nginx:1.29-no-such-tag: not found' | head -1
```

```text
NAME                      READY   STATUS         RESTARTS   AGE
broken-<hash>   0/1     ErrImagePull   0          <age>
web-<hash>      1/1     Running        0          <age>
web-<hash>      1/1     Running        0          <age>
nginx:1.29-no-such-tag: not found
```

**Проверка:** причина в событиях: образа с таким тегом нет.

## Часть 3. Исправление

1. Введите `:deploy`, встаньте на `broken`, нажмите `i` (set image). 2. Впишите `nginx:1.29` и подтвердите. То же делает команда:

```bash
kubectl -n learn-k9s-try set image deployment/broken nginx=nginx:1.29
kubectl -n learn-k9s-try rollout status deployment/broken --timeout=60s | tail -1
kubectl -n learn-k9s-try get pods
```

```text
deployment.apps/broken image updated
deployment "broken" successfully rolled out
NAME                      READY   STATUS        RESTARTS   AGE
broken-<hash>   1/1     Running       0          <age>
broken-<hash>   0/1     Terminating   0          <age>
web-<hash>      1/1     Running       0          <age>
web-<hash>      1/1     Running       0          <age>
```

## Часть 4. Логи и оболочка

На поде `web-…`: `l` — логи, `s` — оболочка в контейнере (выход — `exit`), `y` — YAML.

```bash
kubectl -n learn-k9s-try logs deploy/web --tail=2 | cut -d' ' -f3-
kubectl -n learn-k9s-try exec deploy/web -- nginx -v
```

```text
Found 2 pods, using pod/web-<hash>
[notice] 1#1: start worker process 52
[notice] 1#1: start worker process 53
nginx version: nginx/1.29.8
```

## Часть 5. Масштаб и удаление

1. В `:deploy` на `web` нажмите `s` (scale) и задайте 3. 2. В `:pod` удалите один под клавишами `Ctrl+D`. Deployment сразу создаёт новый:

```bash
kubectl -n learn-k9s-try scale deployment/web --replicas=3
kubectl -n learn-k9s-try rollout status deployment/web --timeout=60s | tail -1
kubectl -n learn-k9s-try delete "$(kubectl -n learn-k9s-try get pod -l app=web -o name | head -1)" >/dev/null
kubectl -n learn-k9s-try get pods -l app=web --no-headers | wc -l
```

```text
deployment.apps/web scaled
deployment "web" successfully rolled out
3
```

**Проверка:** подов снова три.

## Часть 6. Безопасный режим

Для чужого или рабочего кластера k9s запускают с `--readonly`: клавиши изменения и удаления отключены.

```bash
k9s --readonly --context kind-learn -A
```

> ⚠️ Проверить: клавиши и экраны k9s приведены по документации проекта; запуском проверены только команды `kubectl`.

## Убрать за собой

```bash
kubectl delete namespace learn-k9s-try
```

```text
namespace "learn-k9s-try" deleted
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
