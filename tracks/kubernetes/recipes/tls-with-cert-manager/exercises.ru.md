---
title: "Упражнения: HTTPS и TLS-секреты"
lang: ru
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

# Упражнения: HTTPS и TLS-секреты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Срок действия

**Задача:** выведите имя субъекта сертификата из Secret.

**Ожидаемый результат:** `subject=CN=web.learn.test`.

<details><summary>Подсказка</summary>

`base64 -d` и `openssl x509`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rtls get secret web-tls -o jsonpath='{.data.tls\.crt}' | base64 -d | openssl x509 -noout -subject
subject=CN=web.learn.test
```

</details>

## 2. 🟡 Чужое имя

**Задача:** обратитесь под именем `web` без изменения сертификата.

**Ожидаемый результат:** ошибка проверки имени.

<details><summary>Подсказка</summary>

первый аргумент клиента — имя.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Уборка

**Задача:** удалите пространство имён примера.

**Ожидаемый результат:** пространство имён удалено.

<details><summary>Подсказка</summary>

`kubectl delete ns`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl delete namespace learn-rtls --wait=true
namespace "learn-rtls" deleted
```

</details>
