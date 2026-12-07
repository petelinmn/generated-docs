---
title: "k9s: продвинутая теория"
lang: ru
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

# k9s: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

> ⚠️ Проверить: настройки и плагины ниже взяты из README v0.51.0; k9s с ними здесь не запускался.

## Где лежат настройки

`k9s info` показывает пути (вывод реальный, с временным каталогом конфигурации):

```console
$ k9s info 2>&1 | sed 's/\x1b\[[0-9;]*m//g' | grep -E '^(Config|Aliases|Hotkeys|Plugins|Logs|Skins):'
Config:            <config-dir>/k9s/config.yaml
Plugins:           <config-dir>/k9s/plugins.yaml
Hotkeys:           <config-dir>/k9s/hotkeys.yaml
Aliases:           <config-dir>/k9s/aliases.yaml
Skins:             <config-dir>/k9s/skins
Logs:              <config-dir>/k9s/k9s.log
```

На Windows по умолчанию это `%LOCALAPPDATA%\k9s`, на Linux `~/.config/k9s`; переменная `K9S_CONFIG_DIR` задаёт другой каталог.

## Только чтение

`k9s --readonly` отключает изменяющие команды; `--write` перекрывает настройку. Постоянно — в `config.yaml`:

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

Это защита от нажатия клавиши, а не механизм безопасности: права задаёт RBAC (см. [модуль 10](../../modules/10-namespaces-and-rbac/overview.ru.md)).

## Алиасы

```yaml
# aliases.yaml
aliases:
  pp: v1/pods
  crb: rbac.authorization.k8s.io/v1/clusterrolebindings
  fred: pod fred app=blee   # pods of namespace fred with label app=blee
```

После этого `:pp`, `:crb` и `:fred` открывают соответствующие виды.

## Горячие клавиши

```yaml
# hotkeys.yaml
hotKeys:
  shift-1:
    shortCut: Shift-1
    description: View deployments
    command: dp
```

Свои клавиши не должны конфликтовать со стандартными (если не задано `override: true`).

## Плагины

Плагин запускает внешнюю команду с переменными выбранной строки:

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

Поле `dangerous: true` отключает плагин в режиме только для чтения, `confirm: true` просит подтверждения.

## Массовые действия

`space` отмечает строки, `ctrl-d` удаляет с подтверждением, `ctrl-k` убивает без диалога (как `kubectl delete --now`). `ctrl-z` показывает только проблемные ресурсы.

## Частые ошибки

- **Нажать `ctrl-k` вместо `ctrl-d`:** подтверждения не будет.
- **Не заметить контекст:** название контекста видно в заголовке; для продакшена задайте отдельный skin и `readOnly`.
- **Редактировать `e` в GitOps-кластере:** контроллер вернёт состояние из Git.
- **Считать `--readonly` защитой доступа:** это настройка клиента.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [10 · Пространства имён и RBAC](../../modules/10-namespaces-and-rbac/overview.ru.md)
- [20 · GitOps](../../modules/20-gitops/overview.ru.md)

## Источники

- [k9s: K9s Configuration](https://github.com/derailed/k9s/blob/v0.51.0/README.md#k9s-configuration)
- [k9s: Plugins](https://github.com/derailed/k9s/blob/v0.51.0/README.md#plugins)
- [k9s: HotKey Support](https://github.com/derailed/k9s/blob/v0.51.0/README.md#hotkey-support)
