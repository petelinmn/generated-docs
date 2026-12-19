---
title: "Practicum: Ingress and Gateway API"
lang: en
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

# Practicum: Ingress and Gateway API

🌐 [Русский](practice.ru.md) · **English**

All the commands of the module are here in order: from an empty terminal to cleaning up. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, do not type them. Output is trimmed; IP addresses, pod names and ages will differ on your machine.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md), `openssl` for the certificate. You need internet access: the controllers are installed from manifests on GitHub.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-09       # namespace for this module
mkdir -p /tmp/k8s09 && cd /tmp/k8s09    # all files below go here
```

```text
namespace/learn-09 created
```

**Check:** the namespace is created. The controllers (parts 1 and 5) are installed cluster-wide and removed in "Cleaning up".

## Part 1. An Ingress controller

An Ingress object does nothing without a controller. We install ingress-nginx (the manifest for kind, version 1.15.1):

> ⚠️ The community ingress-nginx project is retired (details in the [basics](basics.en.md)). Here it is used only for the experiments.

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

kind has no external address (`<pending>`), so the requests go to the controller's ClusterIP from inside the cluster.

## Part 2. The application and an Ingress rule

Two versions of a web server: `web-v1` answers on `/` and `/api/`, `web-v2` on `/`. Plus a pod with `curl`.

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

The rule: host `ing.example.test`, `/api` goes to `web-v1`, everything else to `web-v2`.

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

Requests with a `Host` header: the domain picks the rule by this header.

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

**Check:** `/` goes to `web-v2`, `/api/` to `web-v1`, a foreign `Host` gets `404`.

## Part 3. pathType, TLS, annotations, an Ingress without a class

Without `pathType` the API rejects the object:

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

A self-signed certificate in a Secret of type `kubernetes.io/tls` (the Gateway needs it in part 7 too) and three Ingresses: with TLS, with a path rewrite annotation and without `ingressClassName`:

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

- ingress-nginx redirects HTTP to HTTPS for a host with TLS with code `308`: this is the controller's behaviour.
- The `rewrite-target` annotation and a regular expression in `path` work only in ingress-nginx.
- `noclass` is served because the controller runs with `--watch-ingress-without-class=true`. Do not rely on it: set `ingressClassName`.
- `ADDRESS localhost` of `web-ing` is how the kind manifest reports the address; it is not the address the requests go to.

## Part 4. Envoy Gateway and the Gateway API CRDs

```bash
kubectl apply --server-side -f https://github.com/envoyproxy/gateway/releases/download/v1.7.4/install.yaml
kubectl -n envoy-gateway-system rollout status deploy/envoy-gateway --timeout=300s
kubectl get crd -o name | grep gateway.networking.k8s.io | sed 's#.*/##; s/.gateway.networking.k8s.io//' | tr '\n' ' '; echo
```

```text
deployment "envoy-gateway" successfully rolled out
backendtlspolicies gatewayclasses gateways grpcroutes httproutes referencegrants tcproutes tlsroutes udproutes
```

`--server-side` is needed because of the CRD size: a plain `apply` cannot fit them into an annotation. The `unrecognized format "int32"` warnings during the installation are harmless.

## Part 5. GatewayClass, Gateway and HTTPRoute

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

`Programmed=False (AddressNotAssigned)`: the controller created a Service of type `LoadBalancer`, and nobody in kind can give it an address. The proxy works anyway. The route:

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

**Check:** the same behaviour as the Ingress in part 2, but through the standard Gateway API objects.

## Part 6. Weights, headers, a redirect

A route with four rules replaces the previous one:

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

**Check:** 100 requests to `/canary/` split about 80/20 (your numbers will be close but not necessarily exact), the `x-version: v1` header sent the request to `web-v1`, `/old` got `301`.

## Part 7. A TLS listener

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

## Part 8. Diagnostics by status

A route from another namespace (the listener allows only `Same`) and a route to a Service that does not exist:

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

**Check:** a foreign namespace gives `NotAllowedByListeners` (and `BackendNotFound` because `web-v1` is looked up in `learn-09b`); with no Service the route is accepted, but the request gets `500`. No match gives `404`, no backend gives `500`.

## Cleaning up

First the namespaces (the controller removes the Gateway proxy), then the class and the controllers themselves together with the CRDs:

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

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [storage](../08-storage/practice.en.md)
