---
title: "kubeconform: продвинутая теория"
lang: ru
track: kubernetes
kind: library
doc: advanced
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubeconform: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Опирается на [базовую теорию](basics.ru.md). Примеры выполнены с kubeconform 0.8.0; сервер — kind, Kubernetes 1.37.0.

## Строгий режим

Без `-strict` схема допускает неизвестные поля, и опечатка проходит молча:

```console
$ kubeconform typo.yaml; echo "exit=$?"
exit=0
$ kubeconform -strict typo.yaml; echo "exit=$?"
typo.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone-strict/deployment-apps-v1.json#' - at '/spec/template/spec/containers/0': additional properties 'imagePullPolcy' not allowed
exit=1
```

Первая проверка завершилась `exit=0`, хотя `imagePullPolcy` — опечатка и Kubernetes такое поле проигнорирует (или отвергнет при `--validate=strict`). `-strict` использует схемы с запретом лишних свойств и ловит ошибку. В CI почти всегда включайте `-strict`.

## Версия Kubernetes

По умолчанию берётся ветка `master` схем. Привяжите проверку к версии вашего кластера:

```console
$ kubeconform -kubernetes-version 1.37.0 -summary good.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubeconform -kubernetes-version 1.37.0 -strict -summary good.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

Так вы заметите использование API, которых нет в целевой версии (например, удалённые `apiVersion`).

## Ресурсы с CRD

Схемы по умолчанию покрывают только встроенные ресурсы. Для `Certificate` из cert-manager:

```console
$ kubeconform cert.yaml; echo "exit=$?"
cert.yaml - Certificate web failed validation: could not find schema for Certificate
exit=1
$ kubeconform -ignore-missing-schemas -summary cert.yaml
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 0, Errors: 0, Skipped: 1
$ kubeconform -summary -schema-location default -schema-location 'https://raw.githubusercontent.com/datreeio/CRDs-catalog/main/{{.Group}}/{{.ResourceKind}}_{{.ResourceAPIVersion}}.json' cert.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

Три выхода: пропустить неизвестное (`-ignore-missing-schemas`), добавить каталог схем CRD (`-schema-location` — здесь каталог datreeio/CRDs-catalog; ключевое слово `default` сохраняет схемы Kubernetes) или сгенерировать схемы из CRD своими силами (скрипт `openapi2jsonschema.py` из репозитория kubeconform).

## Что пропускать и что запрещать

```console
$ kubeconform -skip Certificate -summary mixed.yaml
Summary: 2 resources found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 1
$ kubeconform -reject Deployment -summary mixed.yaml; echo "exit=$?"
mixed.yaml - Deployment web failed validation: prohibited resource kind Deployment
mixed.yaml - Certificate web failed validation: could not find schema for Certificate
Summary: 2 resources found in 1 file - Valid: 0, Invalid: 0, Errors: 2, Skipped: 0
exit=1
```

`-skip` пропускает kind (счётчик `Skipped`), `-reject` делает kind запрещённым — это ошибка (`Errors: 1`). `-ignore-filename-pattern` исключает файлы по регулярному выражению:

```console
$ kubeconform -ignore-filename-pattern 'legacy' -summary .
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

## Форматы вывода

Формат выбирает `-output`: `text` (по умолчанию), `json`, `junit`, `pretty`, `tap`.

```console
$ kubeconform -output json badtype.yaml; echo "exit=$?"
{
  "resources": [
    {
      "filename": "badtype.yaml",
      "kind": "Deployment",
      "name": "web",
      "version": "apps/v1",
      "status": "statusInvalid",
      "msg": "problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer",
      "validationErrors": [
        {
          "path": "/spec/replicas",
          "msg": "got string, want null or integer"
        }
      ]
    }
  ]
}
exit=1
```

JSON содержит `validationErrors` с путём и сообщением — удобно разбирать скриптом. `junit` подходит для отчётов CI, `tap` — для Test Anything Protocol:

```console
$ kubeconform -output tap good.yaml
TAP version 13
ok 1 - good.yaml (apps/v1/Deployment//web)
1..1
```

## Остановка на первой ошибке

```console
$ kubeconform -summary badtype.yaml typo.yaml
badtype.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubuserc…
Summary: 2 resources found in 2 files - Valid: 1, Invalid: 1, Errors: 0, Skipped: 0
$ kubeconform -strict -exit-on-error -summary badtype.yaml typo.yaml
typo.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercont…
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 1, Errors: 0, Skipped: 0
```

Длинные сообщения здесь обрезаны для читаемости. По умолчанию проверяются все файлы; `-exit-on-error` останавливается на первой ошибке.

## Кэш схем

```console
$ mkdir -p cache
$ kubeconform -cache ./cache good.yaml; ls cache | wc -l
1
```

`-cache` принимает **существующий** каталог: файлы схем сохраняются под хэш-именами. В CI кэшируйте этот каталог между запусками и ускорите проверку.

## Использование в CI

```yaml
# .github/workflows/manifests.yml (fragment; not executed here)
jobs:
  validate:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Validate manifests
        run: |
          kubeconform -strict -summary \
            -kubernetes-version 1.37.0 \
            -ignore-missing-schemas \
            k8s/
```

Фрагмент показывает только форму шага (не запускался): `kubeconform` должен быть установлен на раннере заранее.

## Чего kubeconform не делает

```console
$ kubeconform -summary mismatch.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubectl apply --dry-run=server -f mismatch.yaml; echo "exit=$?"
exit=1
The Deployment "web" is invalid: spec.template.metadata.labels: Invalid value: {"app":"web"}: `selector` does not match template `labels`
```

Схема не знает, что `selector` должен совпадать с метками шаблона: kubeconform выдал `Valid: 1`. Это проверка бизнес-правил API-сервера. Её даёт `kubectl apply --dry-run=server` (нужен кластер).

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [14 · Kustomize](../../modules/14-kustomize/overview.ru.md), [13 · Helm](../../modules/13-helm/overview.ru.md)
- [cert-manager](../cert-manager/overview.ru.md)

## Источники

- [kubeconform: Usage](https://github.com/yannh/kubeconform#usage)
- [kubeconform: Customizing the schema location](https://github.com/yannh/kubeconform#customizing-the-schema-location-with---schema-location)
- [kubectl apply: dry-run](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_apply/)
