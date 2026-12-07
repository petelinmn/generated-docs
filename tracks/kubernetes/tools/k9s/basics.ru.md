---
title: "k9s: базовая теория"
lang: ru
track: kubernetes
kind: library
doc: basics
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# k9s: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Для первого знакомства. Источник клавиш — README k9s v0.51.0.

> ⚠️ Проверить: клавиши и поведение экранов не запускались — только сверены с README.

## Установка и запуск

Релизы GitHub, `brew install derailed/k9s/k9s`, `winget`, `choco`, `go install`. Параметры командной строки (вывод реальный):

```console
$ k9s help 2>&1 | grep -E '^\s+(-n|-c|-A|-r|--context|--readonly|--write|--headless|--kubeconfig|-l)\b'
  -A, --all-namespaces                 Launch K9s in all namespaces
  -c, --command string                 Overrides the default resource to load when the application launches
      --context string                 The name of the kubeconfig context to use
      --headless                       Turn K9s header off
      --kubeconfig string              Path to the kubeconfig file to use for CLI requests
  -l, --logLevel string                Specify a log level (error, warn, info, debug) (default "info")
  -n, --namespace string               If present, the namespace scope for this CLI request
      --readonly                       Sets readOnly mode by overriding readOnly configuration setting
  -r, --refresh float32                Specify the default refresh rate as a float (sec) (default 2)
      --write                          Sets write mode by overriding the readOnly configuration setting
```

## Навигация

| Действие | Команда |
|---|---|
| Справка по клавишам | `?` |
| Все алиасы ресурсов | `ctrl-a` |
| Вид ресурса | `:pod` ⏎ (имя, множественное число, сокращение) |
| В пространстве имён | `:pod ns-x` ⏎ |
| По меткам | `:pod app=fred,env=dev` ⏎ |
| Пространства имён, контексты | `:ns` ⏎, `:ctx` ⏎ |
| Назад | `esc` |
| Предыдущая команда | `-` |
| Выход | `:q`, `:quit`, `ctrl-c` |

## Фильтры

| Действие | Команда |
|---|---|
| Регулярное выражение | `/fred\|blee` ⏎ |
| Обратный фильтр | `/!fred` ⏎ |
| По меткам | `/-l app=web` ⏎ |
| Нечёткий поиск | `/-f fred` ⏎ |

## Действия над строкой

| Клавиша | Действие |
|---|---|
| `d` | describe |
| `y` | YAML |
| `l` | логи (`p` — предыдущего контейнера) |
| `s` | shell в контейнере (поды) |
| `e` | редактировать |
| `shift-f` | проброс порта |

## То же в kubectl

Всё, что показывает k9s, это API Kubernetes. Те же данные из `kubectl`:

```console
$ kubectl -n learn-k9s get pods -l app=web -o name | sed 's/-[a-z0-9]*-[a-z0-9]*$/-<hash>/'
pod/web-<hash>
pod/web-<hash>
$ kubectl -n learn-k9s get deploy web
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    2/2     2            2           <age>
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [21 · Диагностика](../../modules/21-troubleshooting/overview.ru.md)

## Источники

- [k9s: README v0.51.0](https://github.com/derailed/k9s/blob/v0.51.0/README.md#key-bindings)
- [k9s: документация](https://k9scli.io/topics/commands/)
