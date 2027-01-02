---
title: "Практикум: HTTPS через cert-manager"
lang: ru
track: kubernetes
kind: recipe
doc: practice
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "cert-manager 1.22.0, kind, Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Практикум: HTTPS через cert-manager

🌐 **Русский** · [English](practice.en.md)

HTTPS для сервиса внутри кластера настраивается дважды: сначала вручную через OpenSSL, затем через cert-manager. Клиент при этом один и тот же и каждый раз проверяет и цепочку, и имя.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md).

Нужен ещё `openssl`: он есть в Git Bash, Linux и WSL.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-rtls
mkdir -p /tmp/kr-tls && cd /tmp/kr-tls
openssl version | cut -d' ' -f1,2
```

```text
Switched to context "kind-learn".
namespace/learn-rtls created
OpenSSL 3.2.4
```

## Часть 1. CA и сертификат вручную

```bash
openssl req -x509 -newkey rsa:2048 -nodes -keyout ca.key -out ca.crt -days 365 -subj '/CN=Learn CA' 2>/dev/null
openssl req -newkey rsa:2048 -nodes -keyout tls.key -out tls.csr -subj '/CN=web' 2>/dev/null
echo 'subjectAltName=DNS:web,DNS:web.learn-rtls.svc' > san.ext          # clients check these names
openssl x509 -req -in tls.csr -CA ca.crt -CAkey ca.key -CAcreateserial -out tls.crt -days 90 -extfile san.ext 2>/dev/null
openssl x509 -in tls.crt -noout -subject -issuer -ext subjectAltName
```

```text
subject=CN=web
issuer=CN=Learn CA
X509v3 Subject Alternative Name:
    DNS:web, DNS:web.learn-rtls.svc
```

## Часть 2. Сервер и клиент

```bash
cat > default.conf <<'EOT'
server {
  listen 443 ssl;
  ssl_certificate     /etc/tls/tls.crt;
  ssl_certificate_key /etc/tls/tls.key;
  location / { return 200 "hello over TLS\n"; }
}
EOT
cat > web.yaml <<'EOT'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
          volumeMounts:
            - {name: conf, mountPath: /etc/nginx/conf.d}
            - {name: tls, mountPath: /etc/tls, readOnly: true}
          readinessProbe:
            tcpSocket: {port: 443}
            periodSeconds: 1
      volumes:
        - name: conf
          configMap: {name: nginx-conf}
        - name: tls
          secret: {secretName: web-tls}
---
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: web}
  ports: [{port: 443}]
---
apiVersion: v1
kind: Pod
metadata: {name: client}
spec:
  terminationGracePeriodSeconds: 0
  containers:
    - {name: client, image: "curlimages/curl:8.17.0", command: ["sleep", "infinity"]}
EOT
kubectl -n learn-rtls create secret tls web-tls --cert=tls.crt --key=tls.key
kubectl -n learn-rtls create configmap nginx-conf --from-file=default.conf
kubectl -n learn-rtls apply -f web.yaml
kubectl -n learn-rtls rollout status deployment/web --timeout=120s | tail -1
kubectl -n learn-rtls wait --for=condition=ready pod/client --timeout=120s
```

```text
secret/web-tls created
configmap/nginx-conf created
deployment.apps/web created
service/web created
pod/client created
deployment "web" successfully rolled out
pod/client condition met
```

```bash
kubectl -n learn-rtls exec -i client -- sh -c 'cat > /tmp/ca.crt' < ca.crt
get() { kubectl -n learn-rtls exec client -- curl -sS "$@" 2>&1 | grep -vE '^(More details|curl failed|establish|how to fix|command term|To learn more|$)'; }
get https://web/                                             # the client does not know our CA
get --cacert /tmp/ca.crt https://web/                        # the chain and the name are right
get --cacert /tmp/ca.crt --connect-to other:443:web:443 https://other/      # the same server under a wrong name
```

```text
curl: (60) SSL certificate OpenSSL verify result: unable to get local issuer certificate (20)
hello over TLS
curl: (60) SSL: no alternative certificate subject name matches target hostname 'other'
```

**Проверка:** без CA проверка не проходит, с CA проходит, чужое имя отклоняется.

## Часть 3. Установка cert-manager

Дальше те же шаги делает контроллер. Он ставится на весь кластер; если он там уже есть, пропустите блок.

```bash
VERSION=v1.22.0
curl -sLo cert-manager.yaml https://github.com/cert-manager/cert-manager/releases/download/$VERSION/cert-manager.yaml
kubectl apply -f cert-manager.yaml >/dev/null
kubectl -n cert-manager wait --for=condition=available deployment --all --timeout=180s
```

```text
Warning: unrecognized format "int32"
Warning: unrecognized format "int64"
deployment.apps/cert-manager condition met
deployment.apps/cert-manager-cainjector condition met
deployment.apps/cert-manager-webhook condition met
```

## Часть 4. Тот же сертификат от контроллера

Своя CA отдаётся cert-manager как Secret, и он подписывает ею новые сертификаты. Клиенту ничего менять не нужно: он уже доверяет этой CA.

```bash
kubectl -n learn-rtls create secret tls learn-ca --cert=ca.crt --key=ca.key
cat > issuer.yaml <<'EOT'
apiVersion: cert-manager.io/v1
kind: Issuer
metadata: {name: learn-ca}
spec:
  ca: {secretName: learn-ca}
---
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: web}
spec:
  secretName: web-tls
  dnsNames: [web, web.learn-rtls.svc]
  duration: 2160h
  renewBefore: 360h
  issuerRef: {name: learn-ca, kind: Issuer}
EOT
kubectl -n learn-rtls delete secret web-tls                  # the hand-made one
until kubectl -n learn-rtls apply -f issuer.yaml 2>/dev/null; do sleep 2; done
kubectl -n learn-rtls wait --for=condition=ready certificate/web --timeout=60s
kubectl -n learn-rtls get secret web-tls -o jsonpath='{.metadata.annotations.cert-manager\.io/issuer-name}{"\n"}'
```

```text
secret/learn-ca created
secret "web-tls" deleted from learn-rtls namespace
issuer.cert-manager.io/learn-ca created
certificate.cert-manager.io/web created
certificate.cert-manager.io/web condition met
learn-ca
```

## Часть 5. Сервер получает новый сертификат

Файлы в томе обновляются сами, но nginx прочитал сертификат при старте. Ему нужна перезагрузка конфигурации или новый под.

```bash
served() { kubectl -n learn-rtls exec client -- curl -svk https://web/ 2>&1 | grep -E 'expire date' | sed 's/.*expire/expire/'; }
served                                                       # still the old one
kubectl -n learn-rtls rollout restart deployment/web >/dev/null
kubectl -n learn-rtls rollout status deployment/web --timeout=60s | tail -1
sleep 5; served
get --cacert /tmp/ca.crt https://web/
```

```text
expire date: Apr  2 06:44:48 2027 GMT
deployment "web" successfully rolled out
expire date: Apr  2 06:46:18 2027 GMT
hello over TLS
```

**Проверка:** клиент по-прежнему видит доверенный сертификат, хотя выпустил его уже контроллер: время окончания изменилось.

## Убрать за собой

```bash
kubectl delete namespace learn-rtls
kubectl delete -f cert-manager.yaml >/dev/null 2>&1          # DANGER: removes the CRDs and all certificates of the cluster
kubectl get crd -o name | grep -c cert-manager.io              # 0: nothing is left
cd ~ && rm -rf /tmp/kr-tls
```

```text
namespace "learn-rtls" deleted
0
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
