---
title: "kubeconform: экспертная теория"
lang: ru
track: kubernetes
kind: library
doc: expert
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubeconform: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). kubeconform 0.8.0.

## Справочник флагов

| Флаг | Значение | По умолчанию |
|---|---|---|
| `-strict` | запретить лишние и дублирующиеся поля | выключен |
| `-kubernetes-version` | версия схем (`1.37.0`) | `master` |
| `-schema-location` | шаблон пути к схемам (можно повторять; `default` — схемы Kubernetes) | схемы yannh/kubernetes-json-schema |
| `-ignore-missing-schemas` | пропускать ресурсы без схемы | выключен |
| `-skip` | список kind или GVK через запятую, которые пропустить | — |
| `-reject` | список kind или GVK, которые запретить | — |
| `-ignore-filename-pattern` | регулярное выражение путей для исключения (повторяемый) | — |
| `-output` | `text`, `json`, `junit`, `pretty`, `tap` | `text` |
| `-summary` | итоговая строка | выключен |
| `-verbose` | результат для каждого ресурса | выключен |
| `-cache` | существующий каталог кэша схем | без кэша |
| `-n` | число параллельных проверок | 4 |
| `-exit-on-error` | остановиться на первой ошибке | выключен |
| `-insecure-skip-tls-verify` | не проверять TLS-сертификат при загрузке схем | выключен |
| `-debug` | отладочный вывод | выключен |

Коды возврата, проверенные запуском: `0` — все ресурсы корректны (или пропущены), `1` — есть невалидный ресурс или ошибка (нет схемы, запрещённый kind, ошибка разбора).

## Внутреннее устройство

- **Обнаружение.** Файлы читаются как поток YAML-документов; из каждого берутся `apiVersion` и `kind`. Документ без `apiVersion` — ошибка разбора (`missing 'apiVersion' key`).
- **Схема.** Шаблон пути по умолчанию строится из версии Kubernetes, суффикса `-strict` и kind: файлы вида `…/master-standalone-strict/deployment-apps-v1.json` в репозитории yannh/kubernetes-json-schema (см. сообщение об ошибке выше). «Standalone» — схемы без внешних `$ref`, их можно проверять без загрузки зависимостей.
- **Проверка.** Документ приводится к JSON и проверяется библиотекой JSON Schema. Кластер не нужен, поэтому нет авторизации, admission-контроллеров и значений по умолчанию.
- **Параллелизм.** Ресурсы проверяются несколькими горутинами (`-n`); порядок вывода не гарантирован.
- **Кэш.** Скачанные схемы кладутся в `-cache` под именем-хэшем адреса.

## Подвохи

- **Без `-strict` опечатки проходят** (см. выше) — но и с `-strict` смысл манифеста не проверяется:

```console
$ kubeconform -summary mismatch.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubectl apply --dry-run=server -f mismatch.yaml; echo "exit=$?"
exit=1
The Deployment "web" is invalid: spec.template.metadata.labels: Invalid value: {"app":"web"}: `selector` does not match template `labels`
```
- **Неизвестный kind — ошибка**, а не пропуск: для CRD всегда нужен `-schema-location` или `-ignore-missing-schemas`. Но `-ignore-missing-schemas` скрывает и **опечатки в kind** (`Deploymnt` просто будет пропущен), поэтому лучше добавить схемы.
- **`-cache` не создаёт каталог**: `failed opening cache folder` при отсутствующем.
- **Схемы `master` меняются**: проверка сегодня и через год может отличаться; фиксируйте `-kubernetes-version`.
- **Сеть.** Первая проверка скачивает схемы с GitHub; в закрытом контуре нужен свой `-schema-location` (зеркало или локальный каталог).
- **Пути на Windows** выводятся с обратными слешами.
- **Пустой документ** (`---` без содержимого) пропускается без ошибки.

## Компромиссы и альтернативы

| Инструмент | Что делает | Когда выбрать |
|---|---|---|
| kubeconform | схема, офлайн, очень быстро | шлюз в CI и pre-commit |
| `kubectl apply --dry-run=server` | реальная проверка API-сервером, admission, значения по умолчанию | есть кластер; ловит смысловые ошибки |
| `kubectl apply --dry-run=client` | локальная проверка без сервера | быстрый черновик, слабее схемы |
| kubeval | предшественник | не развивается, замените kubeconform |
| kube-linter, Kyverno CLI, conftest | политики и лучшие практики | требования безопасности и стиля |
| Trivy `config` | мисконфигурации, в том числе IaC | единый сканер образов и манифестов |

## Вопросы с собеседований

<details><summary>1. Что проверяет kubeconform и чего не проверяет?</summary>

Соответствие каждого ресурса JSON-схеме его `apiVersion`/`kind`: типы, обязательные поля, при `-strict` — лишние поля. Он не проверяет смысл (селектор против меток), политики, значения по умолчанию и admission: для этого `kubectl apply --dry-run=server`.

→ [advanced](advanced.ru.md#чего-kubeconform-не-делает)

</details>

<details><summary>2. Зачем нужен `-strict`?</summary>

Без него схема допускает неизвестные поля, и опечатка (`imagePullPolcy`) проходит с кодом `0`. С `-strict` лишние и дублирующиеся поля — ошибка.

→ [advanced](advanced.ru.md#строгий-режим)

</details>

<details><summary>3. Как проверить манифесты с CRD?</summary>

Добавить `-schema-location` с каталогом схем CRD (с `default`, чтобы сохранить схемы Kubernetes) или пропустить через `-ignore-missing-schemas`. Без этого неизвестный kind — ошибка.

→ [advanced](advanced.ru.md#ресурсы-с-crd)

</details>

<details><summary>4. Чем `-skip` отличается от `-reject`?</summary>

`-skip` молча пропускает kind (счётчик `Skipped`), `-reject` запрещает его: ресурс считается ошибкой.

→ [advanced](advanced.ru.md#что-пропускать-и-что-запрещать)

</details>

<details><summary>5. Как проверить результат `helm template` или `kustomize`?</summary>

Передать через stdin: `kubectl kustomize . | kubeconform -summary -`.

→ [basics](basics.ru.md#ввод-из-stdin)

</details>

<details><summary>6. Какой код возврата у kubeconform при ошибках?</summary>

`1` при невалидном ресурсе или ошибке (нет схемы, запрещённый kind, ошибка разбора), `0` — если всё корректно. По нему CI останавливает конвейер.

→ [basics](basics.ru.md#что-считается-ошибкой)

</details>

<details><summary>7. Почему стоит указывать `-kubernetes-version`?</summary>

По умолчанию берётся `master`: проверка может измениться со временем и не совпасть с версией кластера. Фиксированная версия ловит API, которых нет в целевой версии.

→ [advanced](advanced.ru.md#версия-kubernetes)

</details>

<details><summary>8. Что делает `-cache` и какая у него ловушка?</summary>

Сохраняет скачанные схемы в каталог для повторного использования. Каталог должен существовать — иначе `failed opening cache folder`.

→ [advanced](advanced.ru.md#кэш-схем)

</details>

<details><summary>9. Чем kubeconform лучше `kubectl apply --dry-run=server`?</summary>

Работает офлайн и без кластера, очень быстро и подходит для pre-commit. Но слабее: не знает admission и смысловые правила API-сервера.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>10. Чем опасен `-ignore-missing-schemas`?</summary>

Он скрывает и опечатки в `kind`: `Deploymnt` просто пропускается. Лучше подключить схемы CRD.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>11. Откуда берутся схемы по умолчанию?</summary>

Из репозитория yannh/kubernetes-json-schema по шаблону, зависящему от версии, суффикса `-strict` и kind; скачиваются по сети.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Trivy](../trivy/overview.ru.md)
- [CI/CD · Контроль качества](../../../cicd/modules/09-quality-gates/overview.ru.md)

## Источники

- [kubeconform: README](https://github.com/yannh/kubeconform#readme)
- [kubernetes-json-schema](https://github.com/yannh/kubernetes-json-schema)
- [kubectl: dry-run](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_apply/)
