---
title: "Практикум: Ingress и Gateway API"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 09-ingress-and-gateway-api
part: 2
tags: [kubernetes, ingress, ingress-nginx, gateway-api, httproute, envoy-gateway, tls, practice]
versions: "kind v0.30, Kubernetes 1.34.0, ingress-nginx 1.15.1, Envoy Gateway 1.7.4, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: Ingress и Gateway API

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; IP-адреса, имена подов и возраст у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md), `openssl` для сертификата. Нужен интернет: контроллеры ставятся манифестами с GitHub.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-09       # namespace for this module
mkdir -p /tmp/k8s09 && cd /tmp/k8s09    # all files below go here
```

```text
namespace/learn-09 created
```

**Проверка:** namespace создан. Контроллеры (части 1 и 5) ставятся на весь кластер и удаляются в разделе «Убрать за собой».

## Часть 1. Контроллер Ingress

Объект Ingress без контроллера ничего не делает. Ставим ingress-nginx (манифест для kind, версия 1.15.1):

> ⚠️ Проект ingress-nginx сообщества выведен из поддержки (подробности — в [базовой теории](basics.ru.md)). Здесь он нужен только для опытов.

```bash
kubectl apply -f https://raw.githubusercontent.com/kubernetes/ingress-nginx/controller-v1.15.1/deploy/static/provider/kind/deploy.yaml
kubectl -n ingress-nginx rollout status deploy/ingress-nginx-controller --timeout=300s
kubectl get ingressclass
kubectl -n ingress-nginx get svc ingress-nginx-controller
```

```text
ingressclass.networking.k8s.io/nginx created
deployment "ingress-nginx-controller" successfully rolled out
NAME    CONTROLLER             PARAMETERS   AGE
nginx   k8s.io/ingress-nginx   <none>       56s
NAME                       TYPE           CLUSTER-IP      EXTERNAL-IP   PORT(S)                      AGE
ingress-nginx-controller   LoadBalancer   10.96.162.247   <pending>     80:30938/TCP,443:30108/TCP   56s
```

Внешнего адреса в kind нет (`<pending>`), поэтому запросы пойдут на ClusterIP контроллера изнутри кластера.

## Часть 2. Приложение и правило Ingress

Две версии веб-сервера: `web-v1` отвечает на `/` и `/api/`, `web-v2` — на `/`. И под с `curl`.

```bash
cat > apps.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web-v1}
spec:
  replicas: 2
  selector: {matchLabels: {app: web-v1}}
  template:
    metadata: {labels: {app: web-v1}}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
          command: ["sh", "-c", "mkdir -p /usr/share/nginx/html/api; echo \"v1 from $(hostname)\" > /usr/share/nginx/html/index.html; echo \"v1 api from $(hostname)\" > /usr/share/nginx/html/api/index.html; exec nginx -g 'daemon off;'"]
---
apiVersion: apps/v1
kind: Deployment
metadata: {name: web-v2}
spec:
  replicas: 2
  selector: {matchLabels: {app: web-v2}}
  template:
    metadata: {labels: {app: web-v2}}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
          command: ["sh", "-c", "echo \"v2 from $(hostname)\" > /usr/share/nginx/html/index.html; exec nginx -g 'daemon off;'"]
---
apiVersion: v1
kind: Service
metadata: {name: web-v1}
spec:
  selector: {app: web-v1}
  ports: [{port: 80}]
---
apiVersion: v1
kind: Service
metadata: {name: web-v2}
spec:
  selector: {app: web-v2}
  ports: [{port: 80}]
---
apiVersion: v1
kind: Pod
metadata: {name: curl}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - {name: c, image: "curlimages/curl:8.17.0", command: ["sleep", "3600"]}
EOF
kubectl -n learn-09 apply -f apps.yaml
kubectl -n learn-09 rollout status deploy/web-v1 --timeout=90s
kubectl -n learn-09 rollout status deploy/web-v2 --timeout=90s
kubectl -n learn-09 wait --for=condition=Ready pod/curl --timeout=120s
```

Правило: хост `ing.example.test`, `/api` — в `web-v1`, остальное — в `web-v2`.

```bash
cat > ing.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata: {name: web-ing}
spec:
  ingressClassName: nginx
  rules:
    - host: ing.example.test
      http:
        paths:
          - {path: /api, pathType: Prefix, backend: {service: {name: web-v1, port: {number: 80}}}}
          - {path: /, pathType: Prefix, backend: {service: {name: web-v2, port: {number: 80}}}}
EOF
kubectl -n learn-09 apply -f ing.yaml
sleep 15                                                       # the controller reloads nginx
kubectl -n learn-09 get ingress web-ing
kubectl -n learn-09 describe ingress web-ing | sed -n '/^Rules/,/^Annotations/p'
```

```text
ingress.networking.k8s.io/web-ing created
NAME      CLASS   HOSTS              ADDRESS   PORTS   AGE
web-ing   nginx   ing.example.test             80      15s
Rules:
  Host              Path  Backends
  ----              ----  --------
  ing.example.test
                    /api   web-v1:80 (10.244.0.104:80,10.244.0.105:80)
                    /      web-v2:80 (10.244.0.106:80,10.244.0.107:80)
Annotations:        <none>
```

Запросы с заголовком `Host`: домен выбирает правило именно по нему.

```bash
ING=$(kubectl -n ingress-nginx get svc ingress-nginx-controller -o jsonpath='{.spec.clusterIP}')
kubectl -n learn-09 exec curl -- curl -s -H 'Host: ing.example.test' http://$ING/
kubectl -n learn-09 exec curl -- curl -s -H 'Host: ing.example.test' http://$ING/api/
kubectl -n learn-09 exec curl -- curl -s -o /dev/null -w 'wronghost=%{http_code}\n' -H 'Host: x.test' http://$ING/
```

```text
v2 from web-v2-5cbd5dfd4-j9lnm
v1 api from web-v1-678b7598d8-dgnxb
wronghost=404
```

**Проверка:** `/` → `web-v2`, `/api/` → `web-v1`, чужой `Host` → `404`.

## Часть 3. pathType, TLS, аннотации, Ingress без класса

Без `pathType` API отклоняет объект:

```bash
cat > nopt.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata: {name: nopt}
spec:
  ingressClassName: nginx
  rules:
    - host: nopt.test
      http:
        paths:
          - {path: /, backend: {service: {name: web-v2, port: {number: 80}}}}
EOF
kubectl -n learn-09 apply -f nopt.yaml
```

```text
The Ingress "nopt" is invalid: spec.rules[0].http.paths[0].pathType: Required value: pathType must be specified
```

Самоподписанный сертификат в Secret типа `kubernetes.io/tls` (он же понадобится Gateway в части 7) и три Ingress: с TLS, с аннотацией перезаписи пути и без `ingressClassName`:

```bash
MSYS_NO_PATHCONV=1 openssl req -x509 -newkey rsa:2048 -nodes -keyout tls.key -out tls.crt -days 1 \
  -subj "/CN=app.example.test" -addext "subjectAltName=DNS:app.example.test" 2>/dev/null
kubectl -n learn-09 create secret tls app-tls --cert=tls.crt --key=tls.key
cat > ing-more.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata: {name: tls-ing}
spec:
  ingressClassName: nginx
  tls: [{hosts: [app.example.test], secretName: app-tls}]
  rules: [{host: app.example.test, http: {paths: [{path: /, pathType: Prefix, backend: {service: {name: web-v2, port: {number: 80}}}}]}}]
---
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: rewrite
  annotations: {nginx.ingress.kubernetes.io/rewrite-target: /api/$1}
spec:
  ingressClassName: nginx
  rules:
    - host: rw.test
      http:
        paths:
          - {path: /shop/(.*), pathType: ImplementationSpecific, backend: {service: {name: web-v1, port: {number: 80}}}}
---
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata: {name: noclass}
spec:
  rules: [{host: noclass.test, http: {paths: [{path: /, pathType: Prefix, backend: {service: {name: web-v2, port: {number: 80}}}}]}}]
EOF
kubectl -n learn-09 apply -f ing-more.yaml
sleep 15
kubectl -n learn-09 exec curl -- curl -sk --resolve app.example.test:443:$ING https://app.example.test/        # -k: self-signed
kubectl -n learn-09 exec curl -- curl -sk -o /dev/null -w "http->%{http_code} redirect=%{redirect_url}\n" -H 'Host: app.example.test' http://$ING/
kubectl -n learn-09 exec curl -- curl -s -H 'Host: rw.test' http://$ING/shop/        # rewritten to /api/
kubectl -n learn-09 exec curl -- curl -s -o /dev/null -w 'noclass=%{http_code}\n' -H 'Host: noclass.test' http://$ING/
kubectl -n learn-09 get ingress
```

```text
secret/app-tls created
ingress.networking.k8s.io/tls-ing created
ingress.networking.k8s.io/rewrite created
ingress.networking.k8s.io/noclass created
v2 from web-v2-5cbd5dfd4-j9lnm
http->308 redirect=https://app.example.test/
v1 api from web-v1-678b7598d8-dgnxb
noclass=200
NAME      CLASS    HOSTS              ADDRESS     PORTS     AGE
noclass   <none>   noclass.test                   80        18s
rewrite   nginx    rw.test                        80        18s
tls-ing   nginx    app.example.test               80, 443   18s
web-ing   nginx    ing.example.test   localhost   80        45s
```

- HTTP на хост с TLS ingress-nginx перенаправляет на HTTPS кодом `308` — это поведение контроллера.
- Аннотация `rewrite-target` и регулярное выражение в `path` работают только в ingress-nginx.
- `noclass` обслужен, потому что контроллер запущен с `--watch-ingress-without-class=true`. Не полагайтесь на это: указывайте `ingressClassName`.
- `ADDRESS localhost` у `web-ing` — так манифест для kind сообщает адрес; это не адрес, по которому идут запросы.

## Часть 4. Envoy Gateway и CRD Gateway API

```bash
kubectl apply --server-side -f https://github.com/envoyproxy/gateway/releases/download/v1.7.4/install.yaml
kubectl -n envoy-gateway-system rollout status deploy/envoy-gateway --timeout=300s
kubectl get crd -o name | grep gateway.networking.k8s.io | sed 's#.*/##; s/.gateway.networking.k8s.io//' | tr '\n' ' '; echo
```

```text
deployment "envoy-gateway" successfully rolled out
backendtlspolicies gatewayclasses gateways grpcroutes httproutes referencegrants tcproutes tlsroutes udproutes
```

`--server-side` нужен из-за размера CRD: обычный `apply` не помещает их в аннотацию. Предупреждения `unrecognized format "int32"` при установке безвредны.

## Часть 5. GatewayClass, Gateway и HTTPRoute

```bash
cat > gw.yaml <<'EOF'
apiVersion: gateway.networking.k8s.io/v1
kind: GatewayClass
metadata: {name: eg}
spec:
  controllerName: gateway.envoyproxy.io/gatewayclass-controller
---
apiVersion: gateway.networking.k8s.io/v1
kind: Gateway
metadata: {name: main-gw}
spec:
  gatewayClassName: eg
  listeners:
    - name: http
      protocol: HTTP
      port: 80
      allowedRoutes: {namespaces: {from: Same}}
EOF
kubectl -n learn-09 apply -f gw.yaml
sleep 30
kubectl get gatewayclass
kubectl -n learn-09 get gateway
kubectl -n learn-09 get gateway main-gw -o jsonpath='{range .status.conditions[*]}{.type}={.status} ({.reason}){"\n"}{end}'
```

```text
gatewayclass.gateway.networking.k8s.io/eg created
gateway.gateway.networking.k8s.io/main-gw created
NAME   CONTROLLER                                      ACCEPTED   AGE
eg     gateway.envoyproxy.io/gatewayclass-controller   True       30s
NAME      CLASS   ADDRESS   PROGRAMMED   AGE
main-gw   eg                False        31s
Accepted=True (Accepted)
Programmed=False (AddressNotAssigned)
```

`Programmed=False (AddressNotAssigned)`: контроллер создал Service типа `LoadBalancer`, а адрес ему в kind выдать некому. Прокси при этом работает. Маршрут:

```bash
cat > route.yaml <<'EOF'
apiVersion: gateway.networking.k8s.io/v1
kind: HTTPRoute
metadata: {name: web-route}
spec:
  parentRefs: [{name: main-gw}]
  hostnames: ["app.example.test"]
  rules:
    - matches: [{path: {type: PathPrefix, value: /api}}]
      backendRefs: [{name: web-v1, port: 80}]
    - matches: [{path: {type: PathPrefix, value: /}}]
      backendRefs: [{name: web-v2, port: 80}]
EOF
kubectl -n learn-09 apply -f route.yaml
sleep 10
kubectl -n learn-09 get httproute web-route -o jsonpath='{range .status.parents[0].conditions[*]}{.type}={.status} ({.reason}){"\n"}{end}'
kubectl -n envoy-gateway-system get svc -l gateway.envoyproxy.io/owning-gateway-name=main-gw    # the proxy of this Gateway
```

```text
httproute.gateway.networking.k8s.io/web-route created
Accepted=True (Accepted)
ResolvedRefs=True (ResolvedRefs)
NAME                              TYPE           CLUSTER-IP      EXTERNAL-IP   PORT(S)        AGE
envoy-learn-09-main-gw-2dc8f82a   LoadBalancer   10.96.126.155   <pending>     80:31039/TCP   40s
```

```bash
GW=$(kubectl -n envoy-gateway-system get svc -l gateway.envoyproxy.io/owning-gateway-name=main-gw -o jsonpath='{.items[0].spec.clusterIP}')
kubectl -n learn-09 exec curl -- curl -s -H "Host: app.example.test" http://$GW/
kubectl -n learn-09 exec curl -- curl -s -H "Host: app.example.test" http://$GW/api/
kubectl -n learn-09 exec curl -- curl -s -o /dev/null -w 'other=%{http_code}\n' -H "Host: other.test" http://$GW/
```

```text
v2 from web-v2-5cbd5dfd4-wkhr6
v1 api from web-v1-678b7598d8-dgnxb
other=404
```

**Проверка:** то же поведение, что у Ingress в части 2, но через стандартные объекты Gateway API.

## Часть 6. Веса, заголовки, редирект

Маршрут с четырьмя правилами заменяет прежний:

```bash
cat > route2.yaml <<'EOF'
apiVersion: gateway.networking.k8s.io/v1
kind: HTTPRoute
metadata: {name: web-route}
spec:
  parentRefs: [{name: main-gw}]
  hostnames: ["app.example.test"]
  rules:
    - matches: [{path: {type: PathPrefix, value: /canary}}]
      filters:
        - type: URLRewrite
          urlRewrite: {path: {type: ReplacePrefixMatch, replacePrefixMatch: /}}
      backendRefs:
        - {name: web-v1, port: 80, weight: 80}
        - {name: web-v2, port: 80, weight: 20}
    - matches: [{headers: [{name: x-version, value: v1}]}]
      backendRefs: [{name: web-v1, port: 80}]
    - matches: [{path: {type: Exact, value: /old}}]
      filters:
        - type: RequestRedirect
          requestRedirect: {path: {type: ReplaceFullPath, replaceFullPath: /new}, statusCode: 301}
    - matches: [{path: {type: PathPrefix, value: /}}]
      backendRefs: [{name: web-v2, port: 80}]
EOF
kubectl -n learn-09 apply -f route2.yaml
sleep 8
kubectl -n learn-09 exec curl -- sh -c "for i in \$(seq 1 100); do curl -s -H 'Host: app.example.test' http://$GW/canary/ | cut -c1-2; done | sort | uniq -c"
kubectl -n learn-09 exec curl -- curl -s -H "Host: app.example.test" -H "x-version: v1" http://$GW/
kubectl -n learn-09 exec curl -- curl -s -H "Host: app.example.test" http://$GW/
kubectl -n learn-09 exec curl -- curl -s -o /dev/null -D - -H "Host: app.example.test" http://$GW/old | head -2
```

```text
httproute.gateway.networking.k8s.io/web-route configured
     80 v1
     20 v2
v1 from web-v1-678b7598d8-dgnxb
v2 from web-v2-5cbd5dfd4-wkhr6
HTTP/1.1 301 Moved Permanently
location: http://app.example.test/new
```

**Проверка:** 100 запросов на `/canary/` разошлись около 80/20 (у вас числа будут близкими, но не обязательно точными), заголовок `x-version: v1` увёл запрос на `web-v1`, `/old` получил `301`.

## Часть 7. TLS-слушатель

```bash
cat > gw-tls.yaml <<'EOF'
apiVersion: gateway.networking.k8s.io/v1
kind: Gateway
metadata: {name: main-gw}
spec:
  gatewayClassName: eg
  listeners:
    - name: http
      protocol: HTTP
      port: 80
      allowedRoutes: {namespaces: {from: Same}}
    - name: https
      protocol: HTTPS
      port: 443
      hostname: app.example.test
      tls:
        mode: Terminate
        certificateRefs: [{kind: Secret, name: app-tls}]
      allowedRoutes: {namespaces: {from: Same}}
EOF
kubectl -n learn-09 apply -f gw-tls.yaml
sleep 15
kubectl -n learn-09 get gateway main-gw -o jsonpath='{range .status.listeners[*]}{.name} attached={.attachedRoutes} {range .conditions[*]}{.type}={.status} {end}{"\n"}{end}'
kubectl -n learn-09 exec curl -- curl -sk --resolve app.example.test:443:$GW https://app.example.test/
```

```text
gateway.gateway.networking.k8s.io/main-gw configured
http attached=1 Programmed=True Accepted=True ResolvedRefs=True
https attached=1 Programmed=True Accepted=True ResolvedRefs=True
v2 from web-v2-5cbd5dfd4-wkhr6
```

## Часть 8. Диагностика по статусам

Маршрут из другого namespace (слушатель разрешает только `Same`) и маршрут на несуществующий Service:

```bash
kubectl create namespace learn-09b
cat > other-route.yaml <<'EOF'
apiVersion: gateway.networking.k8s.io/v1
kind: HTTPRoute
metadata: {name: other-route}
spec:
  parentRefs: [{name: main-gw, namespace: learn-09}]
  hostnames: ["other.example.test"]
  rules:
    - backendRefs: [{name: web-v1, port: 80}]
EOF
kubectl -n learn-09b apply -f other-route.yaml
cat > broken.yaml <<'EOF'
apiVersion: gateway.networking.k8s.io/v1
kind: HTTPRoute
metadata: {name: broken}
spec:
  parentRefs: [{name: main-gw}]
  hostnames: ["broken.example.test"]
  rules:
    - backendRefs: [{name: no-such-svc, port: 80}]
EOF
kubectl -n learn-09 apply -f broken.yaml
sleep 10
kubectl -n learn-09b get httproute other-route -o jsonpath='{range .status.parents[0].conditions[*]}{.type}={.status} ({.reason}){"\n"}{end}'
kubectl -n learn-09 get httproute broken -o jsonpath='{range .status.parents[0].conditions[*]}{.type}={.status} ({.reason}){"\n"}{end}'
kubectl -n learn-09 exec curl -- curl -s -o /dev/null -w "http=%{http_code}\n" -H "Host: broken.example.test" http://$GW/
```

```text
namespace/learn-09b created
httproute.gateway.networking.k8s.io/other-route created
httproute.gateway.networking.k8s.io/broken created
Accepted=False (NotAllowedByListeners)
ResolvedRefs=False (BackendNotFound)
Accepted=True (Accepted)
ResolvedRefs=False (BackendNotFound)
http=500
```

**Проверка:** чужой namespace — `NotAllowedByListeners` (а `BackendNotFound` — потому что `web-v1` ищется в `learn-09b`); нет Service — маршрут принят, но запрос получает `500`. Нет совпадения — `404`, нет backend — `500`.

## Убрать за собой

Сначала namespace (контроллер удалит прокси Gateway), затем класс и сами контроллеры вместе с CRD:

```bash
kubectl delete namespace learn-09 learn-09b
kubectl delete gatewayclass eg
kubectl delete -f https://github.com/envoyproxy/gateway/releases/download/v1.7.4/install.yaml --ignore-not-found
kubectl delete -f https://raw.githubusercontent.com/kubernetes/ingress-nginx/controller-v1.15.1/deploy/static/provider/kind/deploy.yaml --ignore-not-found
cd ~ && rm -rf /tmp/k8s09
kubectl get crd | grep -c gateway.networking.k8s.io     # expect: 0
```

```text
namespace "learn-09" deleted
namespace "learn-09b" deleted
gatewayclass.gateway.networking.k8s.io "eg" deleted
0
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [хранилище](../08-storage/practice.ru.md)
