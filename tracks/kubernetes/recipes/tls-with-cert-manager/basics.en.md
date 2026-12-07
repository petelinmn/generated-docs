---
title: "HTTPS: basic theory"
lang: en
track: kubernetes
kind: recipe
doc: basics
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2026-12-07
---

# HTTPS: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The manual part is verified: kind, Kubernetes 1.37.0, nginx 1.29, OpenSSL from Git for Windows.

## Your own CA and a server certificate

The certificate is issued for the name `web.learn.test`, listed in the SAN extension:

```console
$ openssl req -x509 -newkey rsa:2048 -nodes -keyout ca.key -out ca.crt -days 365 -subj '/CN=Learn CA' 2>/dev/null && echo 'CA created'
CA created
$ openssl req -newkey rsa:2048 -nodes -keyout tls.key -out tls.csr -subj '/CN=web.learn.test' 2>/dev/null && echo 'CSR created'
CSR created
$ printf 'subjectAltName=DNS:web.learn.test\n' > san.ext
$ openssl x509 -req -in tls.csr -CA ca.crt -CAkey ca.key -CAcreateserial -out tls.crt -days 90 -extfile san.ext 2>/dev/null && echo 'certificate signed'
certificate signed
$ openssl x509 -in tls.crt -noout -subject -issuer -ext subjectAltName
subject=CN=web.learn.test
issuer=CN=Learn CA
X509v3 Subject Alternative Name: 
    DNS:web.learn.test
```

## The server

`nginx.conf`:

```text
server {
  listen 443 ssl;
  server_name web.learn.test;
  ssl_certificate     /etc/tls/tls.crt;
  ssl_certificate_key /etc/tls/tls.key;
  location / { return 200 "hello over TLS\n"; }
}
```

`web.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: web
  labels: {app: web}
spec:
  containers:
    - name: nginx
      image: nginx:1.29
      volumeMounts:
        - {name: conf, mountPath: /etc/nginx/conf.d}
        - {name: tls, mountPath: /etc/tls, readOnly: true}
  volumes:
    - name: conf
      configMap: {name: nginx-conf}
    - name: tls
      secret: {secretName: web-tls}
---
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  selector: {app: web}
  ports: [{port: 443}]
---
apiVersion: v1
kind: Pod
metadata:
  name: client
spec:
  containers:
    - name: client
      image: python:3.12-alpine
      command: ["sleep", "infinity"]
```

```console
$ kubectl -n learn-rtls create secret tls web-tls --cert=tls.crt --key=tls.key
secret/web-tls created
$ kubectl -n learn-rtls create configmap nginx-conf --from-file=default.conf=nginx.conf
configmap/nginx-conf created
$ kubectl -n learn-rtls apply -f web.yaml
pod/web created
service/web created
pod/client created
$ kubectl -n learn-rtls wait --for=condition=ready pod/web pod/client --timeout=180s
pod/web condition met
pod/client condition met
```

## Checking as a client

The client checks both the chain of trust and the name:

`client.py`:

```python
import socket
import ssl
import sys

host, cafile = sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else None
context = ssl.create_default_context(cafile=cafile)
try:
    with context.wrap_socket(socket.create_connection(("web", 443), timeout=5), server_hostname=host) as tls:
        tls.sendall(f"GET / HTTP/1.1\r\nHost: {host}\r\nConnection: close\r\n\r\n".encode())
        data = b"".join(iter(lambda: tls.recv(4096), b""))
    print(data.decode().split("\r\n\r\n", 1)[1].strip())
except ssl.SSLCertVerificationError as error:
    print("verification failed:", error.verify_message)
```

```console
$ kubectl -n learn-rtls cp client.py client:/tmp/client.py && kubectl -n learn-rtls cp ca.crt client:/tmp/ca.crt
$ kubectl -n learn-rtls exec client -- python /tmp/client.py web.learn.test
verification failed: unable to get local issuer certificate
$ kubectl -n learn-rtls exec client -- python /tmp/client.py web.learn.test /tmp/ca.crt
hello over TLS
$ kubectl -n learn-rtls exec client -- python /tmp/client.py other.learn.test /tmp/ca.crt
verification failed: Hostname mismatch, certificate is not valid for 'other.learn.test'.
```

The first attempt without your CA fails, with the CA it succeeds, and a request under another name is rejected although the server is the same.

## The Secret

```console
$ kubectl -n learn-rtls get secret web-tls -o jsonpath='{.type}'; echo
kubernetes.io/tls
$ kubectl -n learn-rtls get secret web-tls -o jsonpath='{.data}' | grep -o '"tls\.[a-z]*"'
"tls.crt"
"tls.key"
```

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Configuration and secrets](../../modules/07-config-and-secrets/overview.en.md)

## Sources

- [Kubernetes: TLS Secrets](https://kubernetes.io/docs/concepts/configuration/secret/#tls-secrets)
- [nginx: Configuring HTTPS servers](https://nginx.org/en/docs/http/configuring_https_servers.html)
- [Python: ssl](https://docs.python.org/3/library/ssl.html#ssl.create_default_context)
