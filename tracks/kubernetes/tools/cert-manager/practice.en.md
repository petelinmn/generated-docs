---
title: "Practicum: cert-manager: certificates in the cluster"
lang: en
track: kubernetes
kind: library
doc: practice
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager 1.22.0, kind, Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Practicum: cert-manager: certificates in the cluster

🌐 [Русский](practice.ru.md) · **English**

cert-manager is installed in the learning cluster, creates its own certificate authority and issues a certificate. Then come renewal, recreating a deleted Secret and finding out why an issue failed.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

cert-manager is installed for the whole cluster: it adds its resource types and a webhook. First make sure it is not there yet.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl get crd certificates.cert-manager.io 2>&1 | tail -1  # NotFound: cert-manager is not installed
mkdir -p /tmp/kt-cert && cd /tmp/kt-cert
```

```text
Switched to context "kind-learn".
Error from server (NotFound): customresourcedefinitions.apiextensions.k8s.io "certificates.cert-manager.io" not found
```

## Part 1. Installation

```bash
VERSION=v1.22.0
curl -sLo cert-manager.yaml https://github.com/cert-manager/cert-manager/releases/download/$VERSION/cert-manager.yaml
kubectl apply -f cert-manager.yaml | awk '{print $NF}' | sort | uniq -c
kubectl -n cert-manager wait --for=condition=available deployment --all --timeout=180s
kubectl get crd -o name | grep cert-manager.io
```

```text
Warning: unrecognized format "int32"
Warning: unrecognized format "int64"
     47 created
deployment.apps/cert-manager condition met
deployment.apps/cert-manager-cainjector condition met
deployment.apps/cert-manager-webhook condition met
customresourcedefinition.apiextensions.k8s.io/certificaterequests.cert-manager.io
customresourcedefinition.apiextensions.k8s.io/certificates.cert-manager.io
customresourcedefinition.apiextensions.k8s.io/challenges.acme.cert-manager.io
customresourcedefinition.apiextensions.k8s.io/clusterissuers.cert-manager.io
customresourcedefinition.apiextensions.k8s.io/issuers.cert-manager.io
customresourcedefinition.apiextensions.k8s.io/orders.acme.cert-manager.io
```

The webhook starts answering a little later than its pod becomes ready. So the first check is repeated until it passes:

```bash
kubectl create namespace learn-cert
cat > selfsigned.yaml <<'EOT'
apiVersion: cert-manager.io/v1
kind: Issuer
metadata: {name: selfsigned}
spec:
  selfSigned: {}
EOT
until kubectl -n learn-cert apply --dry-run=server -f selfsigned.yaml 2>/dev/null; do sleep 2; done
```

```text
namespace/learn-cert created
issuer.cert-manager.io/selfsigned created (server dry run)
```

## Part 2. An own certificate authority

The self-signed issuer is needed once, to create the CA certificate. Ordinary certificates are signed by that CA.

```bash
cat > ca.yaml <<'EOT'
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: learn-ca}
spec:
  isCA: true
  commonName: learn-ca
  secretName: learn-ca-key
  privateKey: {algorithm: ECDSA, size: 256}
  issuerRef: {name: selfsigned, kind: Issuer}
---
apiVersion: cert-manager.io/v1
kind: Issuer
metadata: {name: learn-ca}
spec:
  ca: {secretName: learn-ca-key}
EOT
kubectl -n learn-cert apply -f selfsigned.yaml -f ca.yaml
kubectl -n learn-cert wait --for=condition=ready certificate/learn-ca issuer/learn-ca --timeout=60s
```

```text
issuer.cert-manager.io/selfsigned created
certificate.cert-manager.io/learn-ca created
issuer.cert-manager.io/learn-ca created
certificate.cert-manager.io/learn-ca condition met
issuer.cert-manager.io/learn-ca condition met
```

## Part 3. A certificate for a service

```bash
cat > web.yaml <<'EOT'
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: web}
spec:
  secretName: web-tls
  dnsNames: [web.learn-cert.svc, web.learn.test]
  duration: 2160h       # 90 days
  renewBefore: 360h     # 15 days
  privateKey: {rotationPolicy: Always}
  issuerRef: {name: learn-ca, kind: Issuer}
EOT
kubectl -n learn-cert apply -f web.yaml
kubectl -n learn-cert wait --for=condition=ready certificate/web --timeout=60s
kubectl -n learn-cert get certificate,certificaterequest
kubectl -n learn-cert get secret web-tls -o jsonpath='{.type}{"\n"}'
```

```text
certificate.cert-manager.io/web created
certificate.cert-manager.io/web condition met
NAME                                   READY   SECRET         AGE
certificate.cert-manager.io/learn-ca   True    learn-ca-key   <age>
certificate.cert-manager.io/web        True    web-tls        <age>
NAME                                            APPROVED   DENIED   READY   ISSUER       REQUESTER                                         AGE
certificaterequest.cert-manager.io/learn-ca-1   True                True    selfsigned   system:serviceaccount:cert-manager:cert-manager   <age>
certificaterequest.cert-manager.io/web-1        True                True    learn-ca     system:serviceaccount:cert-manager:cert-manager   <age>
kubernetes.io/tls
```

The certificate is read and verified with plain `openssl`:

```bash
field() { kubectl -n learn-cert get secret web-tls -o jsonpath="{.data.$1}" | base64 -d; }
field 'tls\.crt' > tls.crt; field 'ca\.crt' > ca.crt
openssl x509 -in tls.crt -noout -issuer -ext subjectAltName
openssl verify -CAfile ca.crt tls.crt
```

```text
issuer=CN=learn-ca
X509v3 Subject Alternative Name: critical
    DNS:web.learn-cert.svc, DNS:web.learn.test
tls.crt: OK
```

**Check:** the issuer is `learn-ca`, both names are in the SAN, and `openssl verify` says `OK`.

## Part 4. Renewal

A new certificate is issued by itself `renewBefore` ahead of expiry. To see it at once, take a short lifetime and a margin almost as long: the certificate lives for an hour but is renewed after a minute.

```bash
serial() { kubectl -n learn-cert get secret short-tls -o jsonpath='{.data.tls\.crt}' | base64 -d | openssl x509 -noout -serial | cut -c1-15; }
sed 's/name: web}/name: short}/; s/web-tls/short-tls/; s/2160h  /1h  /; s/360h  /59m  /; s/#.*//' web.yaml > short.yaml
grep -E 'duration|renewBefore' short.yaml
kubectl -n learn-cert apply -f short.yaml
kubectl -n learn-cert wait --for=condition=ready certificate/short --timeout=60s
kubectl -n learn-cert get certificate short -o jsonpath='revision {.status.revision}{"\n"}'; A=$(serial)
sleep 75
kubectl -n learn-cert get certificate short -o jsonpath='revision {.status.revision}{"\n"}'; B=$(serial)
[ "$A" != "$B" ] && echo "the serial number changed"
```

```text
  duration: <age>
  renewBefore: <age>
certificate.cert-manager.io/short created
certificate.cert-manager.io/short condition met
revision 1
revision 2
the serial number changed
```

**Check:** the revision grew and the serial number is different. The application must reread the files from the Secret by itself: cert-manager does not restart it.

## Part 5. A deleted Secret

```bash
kubectl -n learn-cert delete secret web-tls
for i in $(seq 1 20); do kubectl -n learn-cert get secret web-tls >/dev/null 2>&1 && break; sleep 1; done
kubectl -n learn-cert get secret web-tls
```

```text
secret "web-tls" deleted from learn-cert namespace
NAME      TYPE                DATA   AGE
web-tls   kubernetes.io/tls   3      <age>
```

**Check:** the Secret is back: the source of truth is the `Certificate` resource.

## Part 6. Finding a failure

```bash
sed 's/name: web}/name: broken}/; s/web-tls/broken-tls/; s/name: learn-ca,/name: no-such-issuer,/' web.yaml | kubectl -n learn-cert apply -f -
sleep 5
kubectl -n learn-cert get certificate broken
kubectl -n learn-cert get certificaterequest -o json | grep -o '"message": "Referenced.*'
```

```text
certificate.cert-manager.io/broken created
NAME     READY   SECRET       AGE
broken   False   broken-tls   <age>
"message": "Referenced \"Issuer\" not found: issuer.cert-manager.io \"no-such-issuer\" not found",
```

Follow the chain: `Certificate` → `CertificateRequest` → with ACME also `Order` and `Challenge`. The reason is in the conditions of the last resource created.

## Cleaning up

Deleting the CRDs deletes all certificates of the cluster, so do not do this in a working one. Here cert-manager was installed only for the practicum.

```bash
kubectl delete namespace learn-cert
kubectl delete -f cert-manager.yaml >/dev/null 2>&1          # DANGER: removes the CRDs and everything of these types
kubectl get crd -o name | grep -c cert-manager.io              # 0: nothing is left
cd ~ && rm -rf /tmp/kt-cert
```

```text
namespace "learn-cert" deleted
0
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
