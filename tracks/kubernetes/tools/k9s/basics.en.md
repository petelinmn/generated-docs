---
title: "k9s: basic theory"
lang: en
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

# k9s: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

For a first acquaintance. The source of the keys is the README of k9s v0.51.0.

> ⚠️ Check: the keys and screen behaviour were not run — only checked against the README.

## Installation and start

GitHub releases, `brew install derailed/k9s/k9s`, `winget`, `choco`, `go install`. Command-line options (real output):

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

## Navigation

| Action | Command |
|---|---|
| Keyboard help | `?` |
| All resource aliases | `ctrl-a` |
| A resource view | `:pod` ⏎ (singular, plural, short name) |
| In a namespace | `:pod ns-x` ⏎ |
| By labels | `:pod app=fred,env=dev` ⏎ |
| Namespaces, contexts | `:ns` ⏎, `:ctx` ⏎ |
| Back | `esc` |
| The previous command | `-` |
| Quit | `:q`, `:quit`, `ctrl-c` |

## Filters

| Action | Command |
|---|---|
| A regular expression | `/fred\|blee` ⏎ |
| An inverse filter | `/!fred` ⏎ |
| By labels | `/-l app=web` ⏎ |
| Fuzzy find | `/-f fred` ⏎ |

## Actions on a row

| Key | Action |
|---|---|
| `d` | describe |
| `y` | YAML |
| `l` | logs (`p` for the previous container) |
| `s` | shell in a container (pods) |
| `e` | edit |
| `shift-f` | port forwarding |

## The same in kubectl

Everything k9s shows is the Kubernetes API. The same data from `kubectl`:

```console
$ kubectl -n learn-k9s get pods -l app=web -o name | sed 's/-[a-z0-9]*-[a-z0-9]*$/-<hash>/'
pod/web-<hash>
pod/web-<hash>
$ kubectl -n learn-k9s get deploy web
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    2/2     2            2           <age>
```

## Related materials

- [Advanced theory](advanced.en.md)
- [21 · Troubleshooting](../../modules/21-troubleshooting/overview.en.md)

## Sources

- [k9s: README v0.51.0](https://github.com/derailed/k9s/blob/v0.51.0/README.md#key-bindings)
- [k9s: documentation](https://k9scli.io/topics/commands/)
