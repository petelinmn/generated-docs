---
title: "Exercises: HTTPS and TLS secrets"
lang: en
track: kubernetes
kind: recipe
doc: exercises
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2026-12-07
---

# Exercises: HTTPS and TLS secrets

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 Expiry

**Task:** print the subject of the certificate from the Secret.

**Expected result:** `subject=CN=web.learn.test`.

<details><summary>Hint</summary>

`base64 -d` and `openssl x509`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rtls get secret web-tls -o jsonpath='{.data.tls\.crt}' | base64 -d | openssl x509 -noout -subject
subject=CN=web.learn.test
```

</details>

## 2. 🟡 A foreign name

**Task:** connect under the name `web` without changing the certificate.

**Expected result:** a name verification error.

<details><summary>Hint</summary>

the first argument of the client is the name.

</details>

<details><summary>Solution</summary>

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
$ kubectl -n learn-rtls exec client -- python /tmp/client.py web /tmp/ca.crt
verification failed: Hostname mismatch, certificate is not valid for 'web'.
```

</details>

## 3. 🔴 Cleanup

**Task:** delete the example namespace.

**Expected result:** the namespace is deleted.

<details><summary>Hint</summary>

`kubectl delete ns`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl delete namespace learn-rtls --wait=true
namespace "learn-rtls" deleted
```

</details>
