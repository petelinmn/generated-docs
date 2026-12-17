---
title: "06 · Публикация магазина: Ingress и NetworkPolicy"
lang: ru
track: kubernetes
kind: code-review
doc: task
slug: 06-shop-ingress-networkpolicy
part: 3
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 06 · Публикация магазина: Ingress и NetworkPolicy 🔴

🌐 **Русский** · [English](06-shop-ingress-networkpolicy.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Публикуем магазин наружу и ограничиваем сетевой доступ к API. Сервисы `shop-web` (порт `80`) и `shop-api` (порт `8080`) уже есть в манифесте.

Требования:

- `https://shop.example.com/` ведёт на `shop-web`, `https://shop.example.com/api` — на `shop-api`. Сертификат — в Secret `shop-tls`, контроллер — класс `nginx`.
- К подам `shop-api` разрешён входящий трафик **только** от подов `shop-web` и только на порт `8080`.
- Исходящий трафик подов `shop-api` — только к базе (`app: postgres`, порт `5432`) и к DNS кластера.

## Код

`manifest.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata:
  name: shop-web
spec:
  selector:
    app: shop-web
  ports:
    - name: http
      port: 80
      targetPort: 8080
---
apiVersion: v1
kind: Service
metadata:
  name: shop-api
spec:
  selector:
    app: shop-api
  ports:
    - name: http
      port: 8080
      targetPort: 8080
---
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: shop
spec:
  tls:
    - hosts: ["www.example.com"]
      secretName: shop-tls
  rules:
    - host: shop.example.com
      http:
        paths:
          - path: /api
            pathType: Prefix
            backend:
              service:
                name: shop-api
                port:
                  number: 8080
          - path: /
            pathType: Prefix
            backend:
              service:
                name: shop-web
                port:
                  number: 8080
---
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata:
  name: shop-api
spec:
  podSelector:
    matchLabels:
      app: shop-api
  policyTypes: ["Ingress", "Egress"]
  ingress:
    - from:
        - podSelector: {}
      ports:
        - protocol: TCP
          port: 8080
  egress:
    - to:
        - podSelector:
            matchLabels:
              app: postgres
      ports:
        - protocol: TCP
          port: 5432
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 3 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 26 · важно · не задан `ingressClassName`**

Без класса Ingress обрабатывает контроллер, помеченный как класс по умолчанию, а если такого нет, не обрабатывает никто: ресурс создан, адреса у него нет, и ничего не работает. Требование — класс `nginx`, его указывают явно полем `spec.ingressClassName` (аннотация `kubernetes.io/ingress.class` устарела).

**Комментарий к PR:** «Задай `ingressClassName: nginx`»

</details>

<details><summary>Проблема 2</summary>

**Строка 31 · важно · сертификат для другого имени хоста**

В `tls.hosts` указан `www.example.com`, а правило обслуживает `shop.example.com`. Контроллер не подставит сертификат `shop-tls` для запросов к `shop.example.com` и отдаст свой сертификат по умолчанию, поэтому браузер показывает предупреждение. Хосты в `tls` и в правилах должны совпадать (и сертификат должен их покрывать).

**Комментарий к PR:** «Поставь хост `shop.example.com` в `tls.hosts`»

</details>

<details><summary>Проблема 3</summary>

**Строка 50 · блокер · backend указывает на порт, которого нет у Service**

Service `shop-web` слушает порт `80` (а на под перенаправляет на `8080`), но Ingress обращается к `shop-web:8080`. Порта `8080` у Service нет, контроллер не находит backend, и главная страница отвечает `503`. В backend указывают порт **Service**, а не контейнера; чтобы не путать числа, у портов Service задают имена и ссылаются на `port.name`.

**Комментарий к PR:** «Блокер: у `shop-web` порт Service — `80`»

</details>

<details><summary>Проблема 4</summary>

**Строка 63 · блокер · входящий трафик разрешён от любых подов**

Пустой `podSelector: {}` выбирает все поды пространства имён. Значит, API доступен любому скомпрометированному поду рядом, что нарушает требование принимать трафик только от `shop-web`. Источник нужно задать меткой: `matchLabels: { app: shop-web }`.

**Комментарий к PR:** «Блокер: разреши только поды `app: shop-web`»

</details>

<details><summary>Проблема 5</summary>

**Строка 74 · блокер · исходящий трафик закрыт для DNS**

Политика ограничивает исходящий трафик (`Egress`) одной базой. DNS-запросы к `kube-dns` тоже исходящие, и они теперь блокируются: приложение не может превратить имя `postgres` в адрес и отказывает при каждом запросе, хотя сама политика формально разрешает порт `5432`. Нужно добавить правило для `kube-dns` в `kube-system` на порт `53` по UDP и TCP.

**Комментарий к PR:** «Блокер: добавь egress к `kube-dns` на порт 53»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 37.** `/api` стоит в списке раньше `/`, но порядок не важен: при `pathType: Prefix` побеждает самый длинный совпавший путь, так что `/api/orders` уйдёт в `shop-api`. Порт `8080` у `shop-api` тоже верный: у этого Service порт Service равен порту контейнера.

</details>

<details><summary>Замечания вне счёта</summary>

NetworkPolicy работает только при сетевом плагине, который её поддерживает (Calico, Cilium и другие); иначе объект создаётся, но ничего не ограничивает. Хорошо бы добавить политику `default-deny` для всего пространства имён.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/shop-ingress-networkpolicy/manifest.yaml](code/fixed/shop-ingress-networkpolicy/manifest.yaml), [code/tests/shop-ingress-networkpolicy.bats](code/tests/shop-ingress-networkpolicy.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/shop-ingress-networkpolicy.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Ingress и Gateway API](../modules/09-ingress-and-gateway-api/overview.ru.md)
- [Service и сеть](../modules/06-services/overview.ru.md)
- [Безопасность подов и сети](../modules/17-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Kubernetes: Ingress](https://kubernetes.io/docs/concepts/services-networking/ingress/)
- [Kubernetes: Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Kubernetes: Ingress TLS](https://kubernetes.io/docs/concepts/services-networking/ingress/#tls)
- [Kubernetes: DNS for Services and Pods](https://kubernetes.io/docs/concepts/services-networking/dns-pod-service/)

</details>
