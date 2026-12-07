---
title: "k9s: advanced theory"
lang: en
track: kubernetes
kind: library
doc: advanced
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# k9s: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

> ⚠️ Check: the settings and plugins below are taken from the README of v0.51.0; k9s was not run with them here.

## Where the settings live

`k9s info` shows the paths (real output, with a temporary configuration directory):

```console
$ k9s info 2>&1 | sed 's/\x1b\[[0-9;]*m//g' | grep -E '^(Config|Aliases|Hotkeys|Plugins|Logs|Skins):'
Config:            <config-dir>/k9s/config.yaml
Plugins:           <config-dir>/k9s/plugins.yaml
Hotkeys:           <config-dir>/k9s/hotkeys.yaml
Aliases:           <config-dir>/k9s/aliases.yaml
Skins:             <config-dir>/k9s/skins
Logs:              <config-dir>/k9s/k9s.log
```

On Windows the default is `%LOCALAPPDATA%\k9s`, on Linux `~/.config/k9s`; the `K9S_CONFIG_DIR` variable sets another directory.

## Read-only

`k9s --readonly` disables modifying commands; `--write` overrides the setting. Permanently — in `config.yaml`:

```yaml
# config.yaml (path: see `k9s info`)
k9s:
  refreshRate: 2        # seconds; values below 2 are raised to 2
  readOnly: true        # disables delete/kill/edit
  noExitOnCtrlC: true   # leave only with :quit
  ui:
    enableMouse: false
    headless: false
```

This protects against a key press, it is not a security mechanism: permissions are set by RBAC (see [module 10](../../modules/10-namespaces-and-rbac/overview.en.md)).

## Aliases

```yaml
# aliases.yaml
aliases:
  pp: v1/pods
  crb: rbac.authorization.k8s.io/v1/clusterrolebindings
  fred: pod fred app=blee   # pods of namespace fred with label app=blee
```

After that `:pp`, `:crb` and `:fred` open the corresponding views.

## Hotkeys

```yaml
# hotkeys.yaml
hotKeys:
  shift-1:
    shortCut: Shift-1
    description: View deployments
    command: dp
```

Your keys must not clash with the standard ones (unless `override: true` is set).

## Plugins

A plugin runs an external command with variables of the selected row:

```yaml
# plugins.yaml
plugins:
  stern:
    shortCut: Ctrl-L
    description: Logs via stern
    scopes: [deployments]
    command: stern
    background: false
    args: [--tail, "50", $NAME, -n, $NAMESPACE, --context, $CONTEXT]
```

The `dangerous: true` field disables the plugin in read-only mode, `confirm: true` asks for confirmation.

## Bulk actions

`space` marks rows, `ctrl-d` deletes with a confirmation, `ctrl-k` kills without a dialog (like `kubectl delete --now`). `ctrl-z` shows only faulty resources.

## Common mistakes

- **Pressing `ctrl-k` instead of `ctrl-d`:** there is no confirmation.
- **Not noticing the context:** the context name is in the header; for production set a separate skin and `readOnly`.
- **Editing with `e` in a GitOps cluster:** the controller restores the state from Git.
- **Treating `--readonly` as access protection:** it is a client setting.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [10 · Namespaces and RBAC](../../modules/10-namespaces-and-rbac/overview.en.md)
- [20 · GitOps](../../modules/20-gitops/overview.en.md)

## Sources

- [k9s: K9s Configuration](https://github.com/derailed/k9s/blob/v0.51.0/README.md#k9s-configuration)
- [k9s: Plugins](https://github.com/derailed/k9s/blob/v0.51.0/README.md#plugins)
- [k9s: HotKey Support](https://github.com/derailed/k9s/blob/v0.51.0/README.md#hotkey-support)
