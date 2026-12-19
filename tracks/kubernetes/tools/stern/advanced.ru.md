---
title: "stern: продвинутая теория"
lang: ru
track: kubernetes
kind: library
doc: advanced
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# stern: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Опирается на [базовую теорию](basics.ru.md). Кластер kind, Kubernetes 1.37.0.

## Фильтры строк

`-i` оставляет строки, подходящие под регулярное выражение, `-e` убирает. Их можно комбинировать и повторять:

```console
$ stern -n learn-stern web -c app -i ERROR --no-follow --tail 6 --only-log-lines | sort
web-59fd559978-c4qqh app ERROR request 12 failed
web-59fd559978-c4qqh app ERROR request 15 failed
web-59fd559978-qzvpr app ERROR request 12 failed
web-59fd559978-qzvpr app ERROR request 15 failed
$ stern -n learn-stern web -c app -i request -e ERROR --no-follow --tail 3 --only-log-lines | sort | head -4
web-59fd559978-c4qqh app INFO request 16 ok
web-59fd559978-c4qqh app INFO request 17 ok
web-59fd559978-qzvpr app INFO request 14 ok
web-59fd559978-qzvpr app INFO request 16 ok
```

Фильтр относится к тексту сообщения, а не к имени пода. Для выбора контейнеров используйте `-c`/`-E`, для подов — выражение и `--exclude-pod`.

## Форматы вывода

```console
$ stern -n learn-stern api --no-follow --tail 1 -o raw
api tick 17
+ api-<hash>-ts7qr › app
- api-<hash>-ts7qr › app
$ stern -n learn-stern api --no-follow --tail 1 -o json
{"message":"api tick 17","nodeName":"learn-k8s-1-control-plane","namespace":"learn-stern","podName":"api-<hash>-<id>","containerName":"app","labels":{"app":"api","pod-template-hash":"5f4d99fcf4"},"annotations":null}
+ api-<hash>-ts7qr › app
- api-<hash>-ts7qr › app
$ stern -n learn-stern api --no-follow --tail 1 --template '{{.PodName}}/{{.ContainerName}}: {{.Message}}{{"\n"}}'
api-<hash>-ts7qr/app: api tick 17
+ api-<hash>-ts7qr › app
- api-<hash>-ts7qr › app
```

`raw` печатает только сообщение, `json` — объект с полями `message`, `namespace`, `podName`, `containerName`, `nodeName`. `--template` принимает Go-шаблон: `{{.PodName}}`, `{{.ContainerName}}`, `{{.Message}}` и другие поля.

## Время

`--since` ограничивает чтение интервалом, `--tail N` — последними N строками (значение по умолчанию `-1` — вся история):

```console
$ stern -n learn-stern api --no-follow --since 3s --only-log-lines | wc -l | tr -d ' '
3
$ stern -n learn-stern api --no-follow --tail 0 --only-log-lines | wc -l | tr -d ' '
0
Error: --no-follow cannot be used with --tail=0
Usage:
  stern pod-query [flags]

Flags:
  -A, --all-namespaces                  If present, tail across all namespaces. A specific namespace is ignored even if specified with --namespace.
      --burst int                       Maximum burst for throttle to the Kubernetes API server. Defaults to 0 (use client-go default). Ignored when --qps=-1.
      --color string                    Force set color output. 'auto':  colorize if tty attached, 'always': always colorize, 'never': never colorize. (default "auto")
      --completion string               Output stern command-line completion code for the specified shell. Can be 'bash', 'zsh' or 'fish'.
      --condition string                The condition to filter on: [condition-name[=condition-value]. The default condition-value is true. Match is case-insensitive. Currently only supported with --tail=0 or --no-follow.
      --config string                   Path to the stern config file (default "~/.config/stern/config.yaml")
  -c, --container string                Container name when multiple containers in pod. (regular expression) (default ".*")
      --container-colors strings        Specifies the colors used to highlight container names. Use the same format as --pod-colors. Defaults to the values of --pod-colors if omitted, and must match its length.
      --container-state strings         Tail containers with state in running, waiting, terminated, or all. 'all' matches all container states. To specify multiple states, repeat this or set comma-separated value. (default [all])
      --context string                  The name of the kubeconfig context to use
  -d, --diff-container                  Display different colors for different containers.
      --ephemeral-containers            Include or exclude ephemeral containers. (default true)
  -e, --exclude stringArray             Log lines to exclude. (regular expression)
  -E, --exclude-container stringArray   Container name to exclude when multiple containers in pod. (regular expression)
      --exclude-pod stringArray         Pod name to exclude. (regular expression)
      --field-selector string           Selector (field query) to filter on. If present, default to ".*" for the pod-query.
  -h, --help                            help for stern
  -H, --highlight stringArray           Log lines to highlight. (regular expression)
  -i, --include stringArray             Log lines to include. (regular expression)
      --init-containers                 Include or exclude init containers. (default true)
      --kubeconfig string               Path to the kubeconfig file to use for CLI requests.
      --max-log-requests int            Maximum number of concurrent logs to request. Defaults to 50, but 5 when specifying --no-follow (default -1)
  -n, --namespace strings               Kubernetes namespace to use. Default to namespace configured in kubernetes context. To specify multiple namespaces, repeat this or set comma-separated value.
      --no-follow                       Exit when all logs have been shown.
      --node string                     Node name to filter on.
      --only-log-lines                  Print only log lines
  -o, --output string                   Specify predefined template. Currently support: [default, raw, json, extjson, ppextjson] (default "default")
      --pager string                    Command to pipe stern's output into (e.g. 'less'). It is used only when the standard output is a terminal, and colors are preserved without specifying --color=always.
      --pod-colors strings              Specifies the colors used to highlight pod names. Provide colors as a comma-separated list using SGR (Select Graphic Rendition) sequences, e.g., "91,92,93,94,95,96".
  -p, --prompt                          Toggle interactive prompt for selecting 'app.kubernetes.io/instance' label values.
      --qps float32                     Maximum QPS to the Kubernetes API server. Defaults to 0 (use client-go default). Use -1 to disable client-side throttling.
  -l, --selector string                 Selector (label query) to filter on. If present, default to ".*" for the pod-query.
      --show-hidden-options             Print a list of hidden options.
  -s, --since duration                  Return logs newer than a relative duration like 5s, 2m, or 3h. (default 48h0m0s)
      --stdin                           Parse logs from stdin. All Kubernetes related flags are ignored when it is set.
      --tail int                        The number of lines from the end of the logs to show. Defaults to -1, showing all logs. (default -1)
      --template string                 Template to use for log lines, leave empty to use --output flag.
  -T, --template-file string            Path to template to use for log lines, leave empty to use --output flag. It overrides --template option.
  -t, --timestamps string[="default"]   Print timestamps with the specified format. One of 'default' or 'short' in the form '--timestamps=format' ('=' cannot be omitted). If specified but without value, 'default' is used.
      --timezone string                 Set timestamps to specific timezone. (default "Local")
      --verbosity int                   Number of the log level verbosity
  -v, --version                         Print the version and exit.

Use "stern --show-hidden-options" for a list of hidden command-line options.
```

## Несколько пространств имён

`-n` повторяется или принимает список через запятую; `-A` читает все:

```console
$ stern -A api --no-follow --tail 1 2>&1 | grep -v '^[+-]'
learn-stern api-<hash>-ts7qr app api tick 17
kube-system kube-apiserver-learn-k8s-1-control-plane kube-apiserver I1205 19:31:05.238757       1 controller.go:667] quota admission added evaluator for: namespaces
```

## Что происходит, когда подов нет

```console
$ stern -n learn-stern nothing --no-follow; echo "exit=$?"
exit=0
```

Если ни один под не подходит, stern не ругается и завершает работу с кодом `0` в режиме `--no-follow`. Не используйте его код возврата как проверку наличия подов.

```console
$ kubectl -n learn-stern scale deploy/api --replicas=0
deployment.apps/api scaled
$ kubectl -n learn-stern wait --for=delete pod -l app=api --timeout=60s
pod/pod condition met
$ stern -n learn-stern api --no-follow --tail 1; echo "exit=$?"
exit=0
$ kubectl -n learn-stern scale deploy/api --replicas=1
deployment.apps/api scaled
$ kubectl -n learn-stern rollout status deploy/api --timeout=120s
deployment "api" successfully rolled out
```

## Частые ошибки

- **Ждать, что stern завершится:** без `--no-follow` он читает бесконечно.
- **Забыть про `-n`:** без флага берётся пространство имён текущего контекста.
- **Путать `-i`/`-e` (строки) и `-c`/`-E` (контейнеры).**
- **Шаблон, совпадающий с лишними подами:** выражение — подстрока, `api` совпадёт и с `my-api-2`; ограничивайте `^api-`.
- **Разбирать вывод без `--only-log-lines`/`-o json`:** префиксы с цветом и служебные строки мешают.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [16 · Наблюдаемость](../../modules/16-observability/overview.ru.md)
- [21 · Диагностика](../../modules/21-troubleshooting/overview.ru.md)

## Источники

- [stern: Usage](https://github.com/stern/stern#usage)
- [kubectl logs](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_logs/)
