---
title: "Практикум: администрирование кластера"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Практикум: администрирование кластера

🌐 **Русский** · [English](practice.en.md)

Все команды модуля подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задачи — в [упражнениях](exercises.ru.md).

> Части 1 и 2 идут в обычных контейнерах Docker, кластер для них не нужен. Часть 3 выполняется на временном кластере kind. Строки после `#` — комментарии. Вывод сокращён; даты, хеши и идентификаторы у вас будут другими.

## Часть 0. Подготовка

Нужны Git Bash или Ubuntu в WSL и запущенный Docker.

```bash
export MSYS_NO_PATHCONV=1   # Git Bash: do not rewrite container paths
docker version --format '{{.Server.Version}}'
```

## Часть 1. Сертификаты и манифесты kubeadm

Образ ноды kind содержит `kubeadm`. Здесь выполняются только фазы, создающие файлы, — кластер не запускается.

```bash
docker run -d --rm --name learn-kubeadm --entrypoint sleep kindest/node:v1.34.0 3600
docker exec learn-kubeadm kubeadm init phase certs all --kubernetes-version v1.34.0
docker exec learn-kubeadm kubeadm init phase kubeconfig admin --kubernetes-version v1.34.0
docker exec learn-kubeadm kubeadm init phase kubeconfig controller-manager --kubernetes-version v1.34.0
docker exec learn-kubeadm kubeadm init phase kubeconfig scheduler --kubernetes-version v1.34.0
```

```text
[certs] Generating "ca" certificate and key
[certs] Generating "apiserver" certificate and key
...
[kubeconfig] Writing "scheduler.conf" kubeconfig file
```

Срок действия и продление:

```bash
docker exec learn-kubeadm kubeadm certs check-expiration
docker exec learn-kubeadm kubeadm certs renew apiserver
```

```text
CERTIFICATE                  EXPIRES                  RESIDUAL TIME   CERTIFICATE AUTHORITY
apiserver                    Dec 29, 2027 17:32 UTC   364d            ca
...
certificate for serving the Kubernetes API renewed
```

Статические поды:

```bash
docker exec learn-kubeadm kubeadm init phase etcd local
docker exec learn-kubeadm kubeadm init phase control-plane apiserver --kubernetes-version v1.34.0
docker exec learn-kubeadm ls /etc/kubernetes/manifests
docker exec learn-kubeadm grep etcd-servers /etc/kubernetes/manifests/kube-apiserver.yaml
```

```text
etcd.yaml
kube-apiserver.yaml
    - --etcd-servers=https://127.0.0.1:2379
```

## Часть 2. Копия и восстановление etcd

```bash
docker run -d --rm --name learn-etcd quay.io/coreos/etcd:v3.6.4 etcd --data-dir /var/lib/etcd
docker exec learn-etcd etcdctl put /registry/demo/orders v1
docker exec learn-etcd etcdctl put /registry/demo/stock v2
docker exec learn-etcd etcdctl snapshot save /tmp/snap.db
docker exec learn-etcd etcdutl snapshot status /tmp/snap.db -w table
docker exec learn-etcd etcdctl del /registry/demo/orders            # the "accident"
docker exec learn-etcd etcdctl get /registry/demo --prefix --keys-only
```

```text
OK
OK
Snapshot saved at /tmp/snap.db
| f1d4f732 |        3 |          2 |      20 kB |   3.6.0 |
1
/registry/demo/stock
```

Восстановление в новый каталог и второй экземпляр etcd на других портах, чтобы прочитать восстановленные данные:

```bash
docker exec learn-etcd etcdutl --data-dir /var/lib/etcd-restored snapshot restore /tmp/snap.db
docker exec -d learn-etcd etcd --data-dir /var/lib/etcd-restored \
  --listen-client-urls http://127.0.0.1:12379 --advertise-client-urls http://127.0.0.1:12379 \
  --listen-peer-urls http://127.0.0.1:12380
sleep 5
docker exec learn-etcd etcdctl --endpoints=http://127.0.0.1:12379 get /registry/demo --prefix --keys-only
```

```text
/registry/demo/orders

/registry/demo/stock
```

## Часть 3. Обслуживание ноды

> ⚠️ Проверить: эта часть требует кластера kind с рабочими нодами и не запускалась.

Создаётся отдельный временный кластер, чтобы не трогать `learn`:

```bash
cat > kind-gap.yaml <<'EOF'
kind: Cluster
apiVersion: kind.x-k8s.io/v1alpha4
nodes:
  - role: control-plane
  - role: worker
  - role: worker
EOF
kind create cluster --name learn-admin --config kind-gap.yaml
kubectl --context kind-learn-admin create deployment web --image=nginx:1.29 --replicas=3
kubectl --context kind-learn-admin drain learn-admin-worker --ignore-daemonsets
kubectl --context kind-learn-admin get pods -o wide       # pods moved to the other worker
kubectl --context kind-learn-admin uncordon learn-admin-worker
```

## Убрать за собой

```bash
docker stop learn-kubeadm learn-etcd
kind delete cluster --name learn-admin   # only if part 3 was done
```

Файл `kind-gap.yaml` из части 3 можно удалить вручную.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Диагностика: практикум](../21-troubleshooting/practice.ru.md)
