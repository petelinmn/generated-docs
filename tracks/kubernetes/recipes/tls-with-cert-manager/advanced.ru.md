---
title: "HTTPS: продвинутая теория"
lang: ru
track: kubernetes
kind: recipe
doc: advanced
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2026-12-07
---

# HTTPS: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

> ⚠️ Проверить: cert-manager в этой сессии не устанавливался. Всё, что относится к `Issuer`, `Certificate`, ACME и аннотациям, взято из официальной документации и не запускалось.

## Что автоматизирует cert-manager

Вместо шагов OpenSSL и `create secret tls` описывается желаемый результат:

```yaml
apiVersion: cert-manager.io/v1
kind: Issuer
metadata:
  name: selfsigned
  namespace: learn-rtls
spec:
  selfSigned: {}
---
apiVersion: cert-manager.io/v1
kind: Certificate
metadata:
  name: web
  namespace: learn-rtls
spec:
  secretName: web-tls          # cert-manager writes tls.crt and tls.key here
  dnsNames:
    - web.learn.test
  duration: 2160h              # 90 days
  renewBefore: 360h            # 15 days
  privateKey:
    rotationPolicy: Always
  issuerRef:
    name: selfsigned
    kind: Issuer
```

Контроллер создаёт Secret `web-tls`, а за `renewBefore` до окончания выпускает новый. Проверка состояния:

```bash
kubectl -n learn-rtls get certificate
kubectl -n learn-rtls describe certificate web
```

## ACME и Let's Encrypt

```yaml
apiVersion: cert-manager.io/v1
kind: ClusterIssuer
metadata:
  name: letsencrypt-staging
spec:
  acme:
    # staging: generous limits, untrusted certificates
    server: https://acme-staging-v02.api.letsencrypt.org/directory
    email: admin@example.com
    privateKeySecretRef:
      name: letsencrypt-staging-account
    solvers:
      - http01:
          ingress:
            ingressClassName: nginx
```

Для HTTP-01 имя должно быть доступно из интернета; для wildcard-сертификатов нужна проверка DNS-01.

## Ingress

```yaml
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: web
  annotations:
    cert-manager.io/cluster-issuer: letsencrypt-staging
spec:
  ingressClassName: nginx
  tls:
    - hosts: [web.example.com]
      secretName: web-tls       # cert-manager creates a Certificate for it
  rules:
    - host: web.example.com
      http:
        paths:
          - path: /
            pathType: Prefix
            backend:
              service: {name: web, port: {number: 80}}
```

## Отладка выпуска

Цепочка ресурсов: `Certificate` → `CertificateRequest` → (ACME) `Order` → `Challenge`. Смотрите `describe` по порядку и логи контроллера.

## Ошибка в Secret

`kubectl` проверяет, что пара действительно сертификат и ключ:

```console
$ printf 'not a certificate' > bad.crt; kubectl -n learn-rtls create secret tls broken --cert=bad.crt --key=tls.key
error: tls: failed to find any PEM data in certificate input
```

## Частые ошибки

- **Нет SAN:** современные клиенты игнорируют CN.
- **Имя не совпадает** с тем, по которому обращаются.
- **`ClusterIssuer` в аннотации `cert-manager.io/issuer`** (или наоборот): ресурс не найдётся.
- **Боевой Let's Encrypt для экспериментов:** упрётесь в лимиты.
- **Приложение не перечитывает файлы:** новый сертификат в Secret появится, а сервер продолжит отдавать старый до перезагрузки конфигурации.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [09 · Ingress и Gateway API](../../modules/09-ingress-and-gateway-api/overview.ru.md)

## Источники

- [cert-manager: Certificate resources](https://cert-manager.io/docs/usage/certificate/)
- [cert-manager: SelfSigned](https://cert-manager.io/docs/configuration/selfsigned/)
- [cert-manager: ACME](https://cert-manager.io/docs/configuration/acme/)
- [cert-manager: Securing Ingress resources](https://cert-manager.io/docs/usage/ingress/)
