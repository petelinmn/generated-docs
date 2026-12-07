---
title: "Упражнения: stern"
lang: ru
track: kubernetes
kind: library
doc: exercises
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Упражнения: stern

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Логи одного приложения

**Задача:** покажите последнюю строку каждого контейнера пода `api`.

**Ожидаемый результат:** одна строка `api tick N` с префиксом.

<details><summary>Подсказка</summary>

`--no-follow --tail 1`.

</details>

<details><summary>Решение</summary>

```console
$ stern -n learn-stern api --no-follow --tail 1 2>/dev/null
api-<hash>-wjn67 app api tick 1
```

</details>

## 2. 🟡 Только ошибки

**Задача:** выведите строки `ERROR` контейнера `app` подов `web`, без строк sidecar и без префиксов.

**Ожидаемый результат:** только строки `ERROR request … failed`.

<details><summary>Подсказка</summary>

`-c app -i ERROR --only-log-lines`.

</details>

<details><summary>Решение</summary>

```console
$ stern -n learn-stern web -c app -i ERROR --no-follow --tail 6 --only-log-lines | sort | head -3
web-59fd559978-c4qqh app ERROR request 45 failed
web-59fd559978-c4qqh app ERROR request 48 failed
web-59fd559978-qzvpr app ERROR request 45 failed
```

</details>

## 3. 🟡 JSON для скрипта

**Задача:** получите сообщение и имя контейнера пода `api` в одной строке через шаблон.

**Ожидаемый результат:** строка вида `app: api tick N`.

<details><summary>Подсказка</summary>

`--template` с `{{.ContainerName}}` и `{{.Message}}`.

</details>

<details><summary>Решение</summary>

```console
$ stern -n learn-stern api --no-follow --tail 1 --template '{{.ContainerName}}: {{.Message}}{{"\n"}}'
app: api tick 1
+ api-5f4d99fcf4-wjn67 › app
- api-5f4d99fcf4-wjn67 › app
```

</details>

## 4. 🔴 Очистка

**Задача:** удалите пространство имён `learn-stern` и убедитесь, что stern больше не находит поды.

**Ожидаемый результат:** stern завершается без вывода.

<details><summary>Подсказка</summary>

`kubectl delete ns`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl delete ns learn-stern --wait=true
namespace "learn-stern" deleted
$ stern -n learn-stern api --no-follow; echo "exit=$?"
exit=0
```

</details>
