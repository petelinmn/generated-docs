---
title: "RabbitMQ in Kubernetes: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [rabbitmq, kubernetes, cluster-operator, statefulset, cert-manager, persistent-volume]
versions: "RabbitMQ 4.4.2; Cluster Operator 2.23.3; cert-manager 1.22.0; Kubernetes 1.34 (kind); Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# RabbitMQ in Kubernetes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Clustering](../08-clustering/basics.en.md), [13 · Internals](../13-internals/basics.en.md); basic familiarity with [Kubernetes](../../../kubernetes/overview.en.md) · **Time:** ~2 h

## What this module is about

The online shop moves from a single virtual machine to Kubernetes. The broker must survive a pod restart, a node must keep a permanent name, and data must not vanish together with a container. The cluster in [module 08](../08-clustering/basics.en.md) was assembled by hand, and [module 13](../13-internals/basics.en.md#the-data-directory) showed that the node name is part of the data path. In Kubernetes a special program, an operator, takes care of both tasks.

The module answers three questions:

1. **How RabbitMQ is organised in Kubernetes**: which objects the operator creates and why.
2. **How to bring up a cluster and connect to it** from a program.
3. **What happens to the data** when a pod restarts, the cluster scales or is deleted.

After the module you will be able to deploy a three-node cluster with one manifest, check that messages survive a pod restart and name the operations that lose data. The next step is the [advanced theory](advanced.en.md): configuration, upgrades, limits.

## How RabbitMQ is organised in Kubernetes

An analogy: a hotel with a manager. The guests (brokers) just live in rooms, while the manager (the operator) makes sure the rooms are prepared, keys are issued and a guest who left gets the same room under the same name when returning. An operator is a program inside Kubernetes that manages a complex application in place of a human: it reads the desired state and brings the cluster to it.

A few Kubernetes terms needed below:

- **A pod** is a running container (or several) with its own network address. A pod is mortal: on failure or a move to another machine a new one with a different address replaces it.
- **A StatefulSet** is a controller for applications with state. It gives pods **stable names** (`demo-server-0`, `-1`, `-2`) and attaches its own volume to each: a recreated pod with the same name gets the same volume.
- **A PersistentVolumeClaim (PVC)** is a pod's request for permanent storage; the volume outlives the pod.
- **A headless service** is a service without a shared address: DNS returns the addresses of the pods themselves, and every pod gets its own DNS name.
- **A CRD (custom resource definition)** extends Kubernetes with a new object type. The RabbitMQ operator adds the type `RabbitmqCluster`.
- **cert-manager** is a component that issues TLS certificates; the operator needs it to protect its webhook (validation of manifests when they are applied).

```mermaid
flowchart LR
    U[You: kubectl apply RabbitmqCluster] --> OP[Operator]
    OP --> STS[StatefulSet demo-server]
    OP --> SVC[Service demo: 5672 / 15672 / 15692]
    OP --> HL[Headless service demo-nodes]
    OP --> SEC[Secrets: default-user, erlang-cookie]
    STS --> P0[Pod demo-server-0 + PVC]
    STS --> P1[Pod demo-server-1 + PVC]
    STS --> P2[Pod demo-server-2 + PVC]
    HL -.node DNS names.-> P0
```

The idea is that a cluster is described by a single `RabbitmqCluster` object: replica count, resources, volume size, plugins. The operator creates and maintains everything else. Node names are derived from pod names: `rabbit@demo-server-0.demo-nodes.learn-14` is the pod name, the headless service name and the namespace. They do not change on restart, so a node finds its data folder ([module 13](../13-internals/basics.en.md#the-data-directory)).

## Preparation

You need Docker, [kind](../../../kubernetes/overview.en.md), `kubectl` and Python with `pika` ([module 01](../01-messaging-basics/basics.en.md#preparation)). The commands below run in a disposable kind cluster: the operator installs CRDs and cluster-wide permissions, which should not be tried first on a shared cluster. The experiments use the namespace `learn-14`.

First cert-manager, then the operator (versions are pinned: `latest` links must not be used in production):

```bash
kubectl apply -f https://github.com/cert-manager/cert-manager/releases/download/v1.22.0/cert-manager.yaml
kubectl -n cert-manager rollout status deploy/cert-manager-webhook
kubectl apply -f https://github.com/rabbitmq/cluster-operator/releases/download/v2.23.3/cluster-operator.yml
kubectl -n rabbitmq-system rollout status deploy/rabbitmq-cluster-operator
```

If the operator is installed right after cert-manager, the first apply may fail with `x509: certificate signed by unknown authority`: the cainjector has not yet injected the certificate into the webhook. Wait a minute and repeat the last pair of commands: applying the manifest is idempotent, and the operator pod starts after that.

The cluster manifest, file `cluster.yaml`:

```yaml
apiVersion: rabbitmq.com/v1beta1
kind: RabbitmqCluster
metadata:
  name: demo
spec:
  replicas: 3
  image: rabbitmq:4.4.2-management
  resources:
    requests: {cpu: 100m, memory: 512Mi}
    limits: {memory: 512Mi}
  persistence:
    storage: 1Gi
```

The file `k8s_utils.py` connects Python scripts to the cluster through `kubectl port-forward`. The local port 5673 is chosen so as not to clash with the `learn-rabbit` broker on 5672 ([module 01](../01-messaging-basics/basics.en.md#preparation)):

```python
"""Connection to the RabbitMQ cluster behind `kubectl port-forward`."""
import base64
import subprocess

import pika


def secret(key: str) -> str:
    # Read a key of the operator-generated secret and decode base64.
    out = subprocess.run(
        ["kubectl", "--context", "kind-learn", "-n", "learn-14", "get", "secret",
         "demo-default-user", "-o", f"jsonpath={{.data.{key}}}"],
        capture_output=True, text=True, check=True).stdout
    return base64.b64decode(out).decode()


def connect(port: int = 5673) -> pika.BlockingConnection:
    creds = pika.PlainCredentials(secret("username"), secret("password"))
    return pika.BlockingConnection(
        pika.ConnectionParameters("127.0.0.1", port, credentials=creds))
```

The context `kind-learn` is the cluster context name from the track environment; replace it if yours differs.

## The first cluster

Create the namespace, apply the manifest and wait until all replicas are ready:

```bash
kubectl create namespace learn-14
kubectl -n learn-14 apply -f cluster.yaml
kubectl -n learn-14 wait rabbitmqcluster/demo --for=condition=AllReplicasReady --timeout=420s
kubectl -n learn-14 get rabbitmqcluster,sts,pods,svc,pvc,secret
```

An excerpt of the last command's output:

```text
NAME                                ALLREPLICASREADY   RECONCILESUCCESS   AGE
rabbitmqcluster.rabbitmq.com/demo   True               True               68s

statefulset.apps/demo-server   3/3   68s

pod/demo-server-0   1/1   Running   0   68s
pod/demo-server-1   1/1   Running   0   68s
pod/demo-server-2   1/1   Running   0   68s

service/demo         ClusterIP   10.96.219.49   <none>   5672/TCP,15672/TCP,15692/TCP
service/demo-nodes   ClusterIP   None           <none>   4369/TCP,25672/TCP

persistentvolumeclaim/persistence-demo-server-0   Bound   ...   1Gi   RWO   standard
persistentvolumeclaim/persistence-demo-server-1   Bound   ...   1Gi   RWO   standard
persistentvolumeclaim/persistence-demo-server-2   Bound   ...   1Gi   RWO   standard

secret/demo-default-user    Opaque   8
secret/demo-erlang-cookie   Opaque   1
```

Walk-through:

- One `RabbitmqCluster` object became the StatefulSet `demo-server` with three pods: the operator created them in ~70 seconds.
- The service `demo` (ports 5672 for AMQP, 15672 for management, 15692 for Prometheus metrics) is the single address for clients inside the cluster.
- The service `demo-nodes` with `None` in the address column is headless: nodes need it to find each other by DNS names.
- One PVC per pod (`persistence-demo-server-N`): this is the node's data directory from [module 13](../13-internals/basics.en.md#the-data-directory).
- The secret `demo-default-user` holds the account the operator generated at creation; `demo-erlang-cookie` is the secret shared by the nodes for talking to each other ([module 08](../08-clustering/basics.en.md)).

The cluster state from the inside:

```bash
kubectl -n learn-14 exec demo-server-0 -c rabbitmq -- rabbitmq-diagnostics -q cluster_status
```

```text
Cluster name: demo
Disk Nodes
rabbit@demo-server-0.demo-nodes.learn-14
rabbit@demo-server-1.demo-nodes.learn-14
rabbit@demo-server-2.demo-nodes.learn-14

Running Nodes
rabbit@demo-server-0.demo-nodes.learn-14
rabbit@demo-server-1.demo-nodes.learn-14
rabbit@demo-server-2.demo-nodes.learn-14
```

Three nodes, each named after its pod and the headless service. The operator wrote into the configuration peer discovery through the Kubernetes API (`cluster_formation.peer_discovery_backend = rabbit_peer_discovery_k8s`) and the mode `cluster_partition_handling = pause_minority`, the one described in [module 08](../08-clustering/basics.en.md): on a network split the minority pauses.

## Access

The operator puts the credentials in the secret `demo-default-user`. The secret contains the keys `username`, `password`, `host`, `port`, `connection_string`, `provider`, `type` and `default_user.conf`. The login and password differ per cluster: they are random.

From inside the cluster an application connects by the service name `demo.learn-14.svc` and port 5672, taking the login and password from this secret. From a developer's computer it is simpler to forward a port; the container `learn-rabbit` already occupies 5672, so the local port is different:

```bash
kubectl -n learn-14 port-forward pod/demo-server-1 5673:5672
```

The command holds the terminal: leave it running in a separate window. A pod is forwarded rather than the service: `port-forward` to a service picks a pod once and breaks when it restarts.

## Data survives a pod restart

`publish.py` creates a quorum queue ([module 07](../07-queue-types/basics.en.md)) and publishes ten persistent messages:

```python
"""Declare a quorum queue and publish 10 persistent messages."""
import pika

from k8s_utils import connect

conn = connect()
ch = conn.channel()
ch.confirm_delivery()  # wait for the broker's confirm for every message
ch.queue_declare("orders", durable=True, arguments={"x-queue-type": "quorum"})
for i in range(10):
    ch.basic_publish("", "orders", f"order-{i}".encode(),
                     pika.BasicProperties(delivery_mode=2))
ready = ch.queue_declare("orders", durable=True,
                         arguments={"x-queue-type": "quorum"}).method.message_count
print("published, ready =", ready)
conn.close()
```

`consume.py` reads everything in the queue:

```python
"""Read everything from the queue after the pod restart."""
from k8s_utils import connect

conn = connect()
ch = conn.channel()
bodies = []
while True:
    method, _, body = ch.basic_get("orders", auto_ack=True)
    if method is None:
        break
    bodies.append(body.decode())
print(len(bodies), bodies[:3], "...")
conn.close()
```

The order of the experiment: publish, delete the pod `demo-server-0`, wait for readiness and read.

```bash
python publish.py
kubectl -n learn-14 delete pod demo-server-0
kubectl -n learn-14 wait --for=condition=Ready pod/demo-server-0 --timeout=200s
python consume.py
```

The result after the restart:

```text
10 ['order-0', 'order-1', 'order-2'] ...
```

Walk-through:

- All ten messages are in place. A quorum queue keeps copies on three nodes, and while two of them (a majority) are running the queue is available, which is why the connection went to `demo-server-1` and not to the pod being deleted.
- The recreated pod got the same name `demo-server-0` and the same PVC. Its address could change (in the experiment it was `10.244.0.50`), but the node name stayed the same, so it returned to the cluster as the same node and caught up with the queue from the others.
- While the pod was being recreated (about a minute) the `wait` command blocked the terminal: a node does not start instantly. `kubectl get pods` showed `Init:0/1` and then `Running` meanwhile.

If you connect to the pod being deleted itself, the connection breaks: a client must be able to reconnect ([module 05](../05-reliability/basics.en.md)).

## Scaling

Increasing the node count is done by changing `replicas`:

```bash
kubectl -n learn-14 patch rabbitmqcluster demo --type merge -p '{"spec":{"replicas":5}}'
kubectl -n learn-14 wait rabbitmqcluster/demo --for=condition=AllReplicasReady --timeout=300s
```

Two minutes later `kubectl get pods` shows five pods (`demo-server-0 … -4`), and `cluster_status` lists five nodes in each section. The operator refuses the opposite action:

```bash
kubectl -n learn-14 patch rabbitmqcluster demo --type merge -p '{"spec":{"replicas":3}}'
kubectl -n learn-14 get events | grep -i scale
```

```text
Warning   UnsupportedOperation   rabbitmqcluster/demo   Cluster Scale down not supported; tried to scale cluster from 5 nodes to 3 nodes
```

The reason is clear from [module 08](../08-clustering/basics.en.md): a node cannot just be switched off, its queues and data must be moved away first. The StatefulSet stays at five replicas until you restore `replicas: 5` or dismantle the nodes by hand.

## Deleting the cluster deletes the data

```bash
kubectl -n learn-14 delete rabbitmqcluster demo
kubectl -n learn-14 get pods,pvc
```

After the `RabbitmqCluster` object is deleted, the pods and the **PVCs** go to `Terminating`, and the corresponding volumes of the chosen storage class (with the `Delete` policy) are released and removed. Messages and definitions disappear with them. So before deleting, export the definitions and read out the messages you need ([advanced theory](advanced.en.md#resilience-and-deletion)).

Cleaning up after the module:

```bash
kubectl delete namespace learn-14
kubectl delete -f https://github.com/rabbitmq/cluster-operator/releases/download/v2.23.3/cluster-operator.yml
kubectl delete -f https://github.com/cert-manager/cert-manager/releases/download/v1.22.0/cert-manager.yaml
```

Stop the `port-forward` command in its window with Ctrl+C.

## When to use

| Scenario | Fits? |
|---|---|
| Applications already run in Kubernetes and need a broker next to them | Fits: the operator handles cluster creation, node names and volumes |
| A reproducible environment is needed: dev, staging, test | Fits: the cluster is described by one manifest |
| A critical broker administered by a separate team on dedicated machines | Debatable: it can run outside Kubernetes too; choose by the team's processes |
| Very high load and strict disk latency requirements | Careful: performance depends on the storage class; test under load ([module 10](../10-performance/basics.en.md)) |
| One broker for learning on a laptop | Does not fit: the `docker run` container from [module 01](../01-messaging-basics/basics.en.md) is simpler |

| Criterion | Operator (Cluster Operator) | Own StatefulSet / Helm chart | Virtual machines |
|---|---|---|---|
| Creating a cluster | one `RabbitmqCluster` manifest | you write the StatefulSet, services and configuration | by hand or scripts |
| Node names and volumes | stable: the operator does it | your responsibility | your responsibility |
| Version upgrades | take queue quorum into account | you must design them | by hand |
| Shrinking the cluster | refused | possible but dangerous | by hand |
| Flexibility | within the CRD fields | any | any |

For Kafka in Kubernetes the analogue is the Strimzi operator: the task is the same ([Kafka in Kubernetes](../../../kafka/modules/14-kubernetes/basics.en.md)), and stable names and volumes are needed for the same reasons.

## Try it yourself

<details>
<summary>1. Delete the pod <code>demo-server-2</code> instead of <code>demo-server-0</code> and connect to it through port-forward. What happens?</summary>

The tunnel breaks together with the pod: `port-forward` is bound to a specific pod and does not reconnect by itself. After the new pod is ready the command must be started again. Data is not lost: the quorum queue was stored on three nodes.

</details>

<details>
<summary>2. Raise <code>memory</code> in <code>resources</code> to 1Gi and apply the manifest. What does the operator do?</summary>

The operator changes the StatefulSet template, and pods are recreated one by one (the `RollingUpdate` strategy) while the cluster stays available. Before a node stops, a check runs that queues will keep their quorum ([advanced theory](advanced.en.md#stopping-and-upgrading)).

</details>

<details>
<summary>3. Why did the restart experiment use <code>delivery_mode=2</code> and a quorum queue rather than just any queue?</summary>

A message must be both persistent and in a durable queue, otherwise it is not restored after a restart ([module 03](../03-queues-and-delivery/basics.en.md)). A quorum queue also keeps copies on three nodes and stays available while a majority is alive.

</details>

## Beginner mistakes

- ❌ Applying the operator manifest without cert-manager → ✅ cert-manager first: without it the webhook certificate is not created and the operator pod does not start.
- ❌ `latest` links for installation in production → ✅ pinned versions of the operator and the RabbitMQ image.
- ❌ Connecting through `port-forward` to a service and expecting it to survive a pod restart → ✅ clients inside the cluster use `demo.<namespace>.svc`; for debugging, a tunnel to a specific pod.
- ❌ Treating a reduction of `replicas` as a reversible action → ✅ the operator refuses it; plan the size in advance.
- ❌ Deleting `RabbitmqCluster` like an ordinary object → ✅ it deletes the data; export definitions and messages first.
- ❌ Using the login and password "guest/guest" → ✅ credentials are generated and stored in the secret `<name>-default-user`.

## Summary

- The operator turns one `RabbitmqCluster` object into a StatefulSet, services, secrets and volumes; it needs cert-manager.
- A StatefulSet gives pods stable names and volumes: a node returns under the same name to the same data ([module 13](../13-internals/basics.en.md#the-data-directory)).
- A quorum queue and persistent messages survived deleting a pod: all ten messages were in place.
- The replica count can be increased, while a decrease is refused by the operator with an `UnsupportedOperation` event.
- Deleting `RabbitmqCluster` deletes volumes and data; export first.

**Next:** the basic material of the track is complete. Configuration, plugins, upgrades and resilience are in the [advanced theory](advanced.en.md), and you can test yourself in the [quiz](quiz.en.md) and [exercises](exercises.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — configuration, upgrades, scaling
- Before: [08 · Clustering](../08-clustering/basics.en.md), [13 · Internals](../13-internals/basics.en.md)
- Analogue: [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [RabbitMQ Cluster Operator for Kubernetes](https://www.rabbitmq.com/kubernetes/operator/operator-overview)
- [Installing RabbitMQ Cluster Operator](https://www.rabbitmq.com/kubernetes/operator/install-operator)
- [Using RabbitMQ Cluster Operator](https://www.rabbitmq.com/kubernetes/operator/using-operator)
- [cert-manager: Installation](https://cert-manager.io/docs/installation/)
