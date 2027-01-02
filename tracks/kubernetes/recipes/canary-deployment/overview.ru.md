---
title: "Canary и blue-green"
lang: ru
track: kubernetes
kind: recipe
doc: overview
slug: canary-deployment
part: 2
levels: [1, 2, 3, 4]
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2027-01-02
---

# Canary и blue-green

🌐 **Русский** · [English](overview.en.md)

> Рецепт: постепенный выпуск новой версии средствами самого Kubernetes — canary долей реплик и blue-green переключением селектора Service.

## Коротко

Service отправляет трафик во все поды, подходящие под его селектор. Если у двух Deployment (старый и новый) общая метка `app`, трафик делится между ними примерно пропорционально числу подов — это **canary** «репликами». Если в селектор добавить метку версии и переключать её, получится **blue-green**: весь трафик разом переходит на новую версию и так же разом возвращается. Точное деление (например 1% трафика) требует Gateway API, Ingress-контроллера или service mesh. Проверено в kind, Kubernetes 1.37.0.

## Ключевые идеи

- Два Deployment с разными метками `track` и общей меткой `app`.
- Доля canary = доля подов canary, и только приближённо.
- Blue-green: переключение селектора Service, обе версии запущены.
- Откат canary — `scale --replicas=0`; blue-green — вернуть селектор.
- Балансировка идёт по соединениям, а не по запросам.

## Минимальный пример

```console
$ kubectl -n learn-rcan apply -f stable.yaml -f service.yaml -f client.yaml > /dev/null
$ kubectl -n learn-rcan rollout status deployment/web-stable --timeout=180s > /dev/null
$ kubectl -n learn-rcan wait --for=condition=ready pod/client --timeout=60s > /dev/null
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
```

```console
$ kubectl -n learn-rcan apply -f canary.yaml > /dev/null
$ kubectl -n learn-rcan rollout status deployment/web-canary --timeout=180s > /dev/null
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    154 v1
     46 v2
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Простая проверка новой версии | canary репликами |
| Мгновенное переключение и откат | blue-green |
| Точные проценты, маршрутизация по заголовкам | [Gateway API](../../modules/09-ingress-and-gateway-api/overview.ru.md) или mesh |
| Версии несовместимы по данным | ни один: нужен план миграции |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | canary долей реплик, blue-green переключением селектора |
| [2. Продвинутая теория](advanced.ru.md) | ограничения долей реплик, точное деление трафика, откат |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes recipes/canary-deployment level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes recipes/canary-deployment level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [06 · Services](../../modules/06-services/overview.ru.md)
- [05 · Deployment и ReplicaSet](../../modules/05-deployments/overview.ru.md)
- [09 · Ingress и Gateway API](../../modules/09-ingress-and-gateway-api/overview.ru.md)
- [Деплой без простоя](../zero-downtime-deploy/overview.ru.md)
