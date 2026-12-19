---
title: "kubectx и kubens: экспертная теория"
lang: ru
track: kubernetes
kind: library
doc: expert
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubectx и kubens: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник команд

| Команда | Действие | Эквивалент kubectl |
|---|---|---|
| `kubectx` | список контекстов | `kubectl config get-contexts -o name` |
| `kubectx NAME` | переключить | `kubectl config use-context NAME` |
| `kubectx -` | предыдущий | — |
| `kubectx -c` | текущий | `kubectl config current-context` |
| `kubectx -u` | сбросить текущий | `kubectl config unset current-context` |
| `kubectx NEW=OLD`, `NEW=.` | переименовать | `kubectl config rename-context` |
| `kubectx -d NAME…` | удалить контекст | `kubectl config delete-context` |
| `kubectx -s NAME`, `-r NAME` | shell с одним контекстом / только чтение | — |
| `kubens` | список пространств имён | `kubectl get ns` |
| `kubens NAME` | выбрать | `kubectl config set-context --current --namespace=NAME` |
| `kubens NAME -f` | выбрать без проверки | то же |
| `kubens -` | предыдущее | — |
| `kubens -c` | текущее | `kubectl config view --minify` |
| `kubens -u` | вернуть `default` | — |
| `-V`, `-h` | версия и справка | — |

## Внутреннее устройство

Обе программы читают и переписывают kubeconfig (путь из `KUBECONFIG`, иначе `~/.kube/config`). «Предыдущее значение» для `-` они хранят в собственных файлах в каталоге `~/.kube`. Для `kubens` без `--force` и для списка пространств имён выполняется запрос к API-серверу, поэтому нужны права на чтение пространств имён; `kubectx` с сервером не разговаривает.

> ⚠️ Проверить: расположение файлов состояния и поведение при нескольких файлах в `KUBECONFIG` — по исходному коду и документации; здесь не проверялись.

## Подвохи

- **Общее состояние:** параллельные терминалы и инструменты (в том числе CI на той же машине) увидят новое значение.
- **`-d` оставляет пользователя и кластер** в файле (проверено выше).
- **Имя контекста не доказывает, куда он указывает:** переименованный `dev` может смотреть в продакшен.
- **`kubens` меняет пространство имён только текущего контекста.**
- **Копия kubeconfig содержит те же учётные данные:** храните её так же бережно.

## Компромиссы и альтернативы

- **Только `kubectl`:** без установки, но длиннее.
- **Отдельные файлы и `KUBECONFIG`:** надёжная изоляция, больше ручной работы.
- **Подсказка shell с контекстом и пространством имён (kube-ps1):** снижает риск ошибки.
- **k9s:** переключение внутри интерфейса.

> ⚠️ Проверить: kube-ps1 и подобные расширения подсказки не запускались.

## Вопросы с собеседований

<details><summary>1. Что такое контекст в kubeconfig?</summary>

Именованное сочетание кластера, пользователя и (необязательно) пространства имён.

→ [basics](basics.ru.md#подготовка-контекстов)

</details>

<details><summary>2. Что именно меняет `kubectx`?</summary>

Поле `current-context` в файле kubeconfig, поэтому изменение видят все процессы с этим файлом.

→ [advanced](advanced.ru.md#изоляция-терминала)

</details>

<details><summary>3. Чем `kubens` отличается от `kubectx`?</summary>

`kubens` меняет пространство имён текущего контекста, `kubectx` — сам контекст.

→ [basics](basics.ru.md#пространства-имён)

</details>

<details><summary>4. Как вернуться к предыдущему контексту?</summary>

`kubectx -` (для пространств имён — `kubens -`).

→ [basics](basics.ru.md#список-и-переключение)

</details>

<details><summary>5. Что будет при `kubens no-such-ns`?</summary>

Ошибка и ненулевой код; `--force` запишет имя без проверки.

→ [advanced](advanced.ru.md#несуществующие-значения)

</details>

<details><summary>6. Удаляет ли `kubectx -d` учётные данные?</summary>

Нет, только запись контекста.

→ [advanced](advanced.ru.md#удаление)

</details>

<details><summary>7. Как выполнить одну команду в другом кластере?</summary>

`kubectl --context <имя> -n <ns> …` без переключения.

→ [advanced](advanced.ru.md#без-переключения)

</details>

<details><summary>8. Как изолировать два терминала?</summary>

Каждому свой файл через `KUBECONFIG` или `kubectx -s`.

→ [advanced](advanced.ru.md#изоляция-терминала)

</details>

<details><summary>9. Почему в скриптах не переключают контекст?</summary>

Результат зависит от внешнего состояния и меняет его для других; нужен явный `--context`.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>

<details><summary>10. Каким из двух инструментов нужен доступ к API-серверу?</summary>

`kubens` (проверка и список пространств имён); `kubectx` работает только с файлом.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>11. Как снизить риск команды в продакшене?</summary>

Отдельный kubeconfig, `kubectx -u` после работы, подсказка shell с контекстом, права только на чтение.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Пространства имён и RBAC](../../modules/10-namespaces-and-rbac/overview.ru.md)
- [17 · Безопасность](../../modules/17-security/overview.ru.md)

## Источники

- [kubectx: README](https://github.com/ahmetb/kubectx#readme)
- [Kubernetes: Configure access to multiple clusters](https://kubernetes.io/docs/tasks/access-application-cluster/configure-access-multiple-clusters/)
