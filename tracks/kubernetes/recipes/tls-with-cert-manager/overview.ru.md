---
title: "HTTPS через cert-manager"
lang: ru
track: kubernetes
kind: recipe
doc: overview
slug: tls-with-cert-manager
part: 2
levels: [1, 2, 3, 4]
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2027-01-02
---

# HTTPS через cert-manager

🌐 **Русский** · [English](overview.en.md)

> Рецепт: HTTPS для сервиса в Kubernetes — сначала вручную (CA, сертификат, Secret типа `kubernetes.io/tls`), затем автоматизация выпуска и продления через cert-manager.

## Коротко

TLS в Kubernetes сводится к Secret с ключами `tls.crt` и `tls.key`: его читает сервер (nginx в поде или Ingress-контроллер). Вручную это просто сделать один раз и трудно поддерживать: сертификаты истекают. **cert-manager** — контроллер, который по ресурсу `Certificate` получает сертификат у `Issuer` (своя CA, self-signed, ACME/Let's Encrypt), кладёт его в тот же Secret и продлевает заранее. Ручная часть проверена в kind, Kubernetes 1.37.0.

> ⚠️ Проверить: cert-manager в этой сессии не устанавливался. Всё, что относится к `Issuer`, `Certificate`, ACME и аннотациям, взято из официальной документации и не запускалось.

## Ключевые идеи

- Secret типа `kubernetes.io/tls` с `tls.crt` и `tls.key`.
- Имя в сертификате (SAN) должно совпадать с именем, по которому обращается клиент.
- Клиент доверяет сертификату только если доверяет выпустившей CA.
- `Issuer` действует в пространстве имён, `ClusterIssuer` — во всём кластере.
- `Certificate` описывает желаемый сертификат; cert-manager поддерживает Secret в актуальном состоянии.
- Для проверок Let's Encrypt используйте staging: у боевого сервера жёсткие лимиты.

## Минимальный пример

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

```console
$ kubectl -n learn-rtls cp client.py client:/tmp/client.py && kubectl -n learn-rtls cp ca.crt client:/tmp/ca.crt
$ kubectl -n learn-rtls exec client -- python /tmp/client.py web.learn.test
verification failed: unable to get local issuer certificate
$ kubectl -n learn-rtls exec client -- python /tmp/client.py web.learn.test /tmp/ca.crt
hello over TLS
$ kubectl -n learn-rtls exec client -- python /tmp/client.py other.learn.test /tmp/ca.crt
verification failed: Hostname mismatch, certificate is not valid for 'other.learn.test'.
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Разовый тест | сертификат вручную |
| Публичный домен | cert-manager с ACME |
| Внутренние сервисы | cert-manager с `CA`-issuer |
| TLS терминирует облачный балансировщик | сертификаты провайдера |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | TLS-секрет и HTTPS вручную, что автоматизирует cert-manager |
| [2. Продвинутая теория](advanced.ru.md) | Issuer и Certificate, Ingress-аннотации, продление, отладка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes recipes/tls-with-cert-manager level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes recipes/tls-with-cert-manager level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [09 · Ingress и Gateway API](../../modules/09-ingress-and-gateway-api/overview.ru.md)
- [07 · Конфигурация и секреты](../../modules/07-config-and-secrets/overview.ru.md)
- [cert-manager](../../tools/cert-manager/overview.ru.md)
