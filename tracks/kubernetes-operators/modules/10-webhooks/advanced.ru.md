---
title: "10 · Вебхуки и версии API: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 10 · Вебхуки и версии API: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Доступность вебхука

| Настройка | По умолчанию | Совет |
|---|---|---|
| `failurePolicy` | `Fail` | `Fail` для правил безопасности, `Ignore` для удобств |
| `timeoutSeconds` | 10 | 2–5: время добавляется к каждому запросу |
| `namespaceSelector`, `objectSelector` | все | исключить пространство имён самого оператора и `kube-system` |
| `matchConditions` | нет | условие CEL, чтобы не звать вебхук зря |

Опасная петля: вебхук с `Fail` следит за Pod, единственный Pod вебхука упал, а новый не создаётся, потому что вебхук не отвечает. Исключайте своё пространство имён и держите не меньше двух реплик.

## Изменяющий вебхук

- Он обязан быть идемпотентным: сервер может вызвать его повторно (`reinvocationPolicy: IfNeeded`), а порядок вебхуков не определён.
- Не изменяйте то, что задал пользователь: инструменты GitOps увидят вечное расхождение с манифестом.
- Постоянное значение по умолчанию задавайте в схеме маркером `default`: вебхук нужен только для вычисляемого.

## Потери при преобразовании

Функции должны пройти круг `v1 → v2 → v1` без потерь. Проверка трёх образов:

```go
package main

import (
	"context"
	"fmt"

	shopv1 "example.com/teashop/api/v1"
	shopv2 "example.com/teashop/api/v2"
	webhookv2 "example.com/teashop/internal/webhook/v2"
)

func main() {
	ctx := context.Background()
	for _, image := range []string{"tea-shop:1.0", "localhost:5000/tea-shop", "tea-shop@sha256:0a1b"} {
		before := &shopv1.TeaShop{Spec: shopv1.TeaShopSpec{Image: image}}
		var middle shopv2.TeaShop
		var after shopv1.TeaShop
		_ = webhookv2.V1ToV2(ctx, before, &middle)
		_ = webhookv2.V2ToV1(ctx, &middle, &after)
		fmt.Println(image, "->", after.Spec.Image, before.Spec.Image == after.Spec.Image)
	}
}
```

```text
tea-shop:1.0 -> tea-shop:1.0 true
localhost:5000/tea-shop -> localhost:5000/tea-shop:latest false
tea-shop@sha256:0a1b -> tea-shop@sha256:0a1b true
```

Второй образ получил тег `latest`, которого пользователь не писал: чтение и запись в `v2` изменят объект в `v1`. Третий уцелел случайно. В `v2` он выглядит как `repository: tea-shop@sha256` и `tag: 0a1b`, и тот, кто поменяет в `v2` тег, получит несуществующий образ.

Способы не терять:

1. добавить в `v2` место для всего, что умеет `v1` (`digest`, необязательный `tag`);
2. сохранить исходное значение в аннотации и вернуть его при обратном переводе;
3. отказать с ошибкой — хуже всего: объект перестанет читаться.

## Смена хранимой версии

1. Выпустить `v2` с `served: true`, хранить по-прежнему `v1`.
2. Перевести пользователей, пометить `v1` как устаревшую: `+kubebuilder:deprecatedversion`.
3. Сделать хранимой `v2`. Старые объекты остаются в `v1`, пока их не перезапишут.
4. Перезаписать все объекты и убрать `v1` из `status.storedVersions`.
5. Только теперь перестать отдавать и удалить `v1`.

Шаг 4 разобран в [модуле 12](../12-delivery/overview.ru.md).

## Связанные материалы

- [Свои ресурсы (CRD)](../03-custom-resources/overview.ru.md)
- [Тестирование операторов](../09-testing/overview.ru.md)
- [cert-manager](../../../kubernetes/tools/cert-manager/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [Admission webhook good practices](https://kubernetes.io/docs/concepts/cluster-administration/admission-webhooks-good-practices/)
- [Hubs, spokes, and other wheel metaphors](https://book.kubebuilder.io/multiversion-tutorial/conversion-concepts.html)
- [webhook/conversion](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/webhook/conversion)
