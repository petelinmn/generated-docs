---
title: "Kafka on Kubernetes: basic theory"
lang: en
track: kafka
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.4.0; Kubernetes 1.34 (kind)"
status: draft
updated: 2026-12-28
---

# Kafka on Kubernetes: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [07 · Replication and availability](../07-replication-and-availability/basics.en.md), [11 · Security](../11-security/basics.en.md); the basics of [Kubernetes](../../../kubernetes/overview.en.md) (pod, volume, namespace) · **Time:** ~2 h

## What this module is about

The shop's applications already run in Kubernetes, and it is tempting to keep Kafka next to them under the same management. But Kafka is not an ordinary "stateless" application: every broker has an identity (a number), its own disk with data, and an address it reports to clients. If brokers run as ordinary pods, on restart they lose the disk or the name, and the cluster falls apart. You need a way to describe a Kafka cluster as a Kubernetes object and hand it to an operator program to look after.

The module answers:

1. **Why is Kafka hard to run in Kubernetes**, and what does it need?
2. **What is the Strimzi operator**, and which objects does it add?
3. **How do you describe a cluster, a topic and a user** with manifests and check that the rights work?

It builds on [replication](../07-replication-and-availability/basics.en.md) (three brokers and `min.insync.replicas=2`) and [security](../11-security/basics.en.md) (TLS and rights on a topic and a group). After this module you can deploy a three-broker cluster in Kubernetes, create a topic and users with manifests and confirm that a broker survives a pod restart together with its data.

## Why Kafka is awkward for Kubernetes

An ordinary pod in Kubernetes is interchangeable: it fell, a new one is started, on another node, with a clean disk, under a new name. That does not suit a Kafka broker:

- **Identity.** A broker has a number (`node.id`) under which it is listed in the cluster and in the replica lists of partitions ([module 07](../07-replication-and-availability/basics.en.md)). After a restart it must come back with the same number.
- **Data.** The broker's disk holds the partition logs ([module 13](../13-internals/basics.en.md)). Losing the disk means re-replicating all partitions. The disk must survive a pod restart: persistent volumes (PersistentVolume) are needed.
- **Address.** After connecting, a client goes to brokers at the addresses they themselves advertised (advertised listeners). Each broker needs a stable address that clients can reach.
- **Restart order.** Brokers cannot be restarted all at once: there must be enough in-sync replicas ([`min.insync.replicas`](../07-replication-and-availability/basics.en.md#acks-and-mininsyncreplicas)).

Kubernetes has a StatefulSet for such applications (a set of pods with persistent names and volumes), but configuring certificates, ACLs, updates and rolling restarts by hand is hard. This work is taken over by an **operator** — a program that runs in the cluster and brings it in line with a description. For Kafka the most common one is **Strimzi** (an open source project).

An analogy: the management company of a building. You submit a request ("three brokers of 100 GB each, encryption on"), and the management settles, repairs and updates the residents one at a time without evicting everyone at once.

```mermaid
flowchart TB
    U[You: YAML manifests] --> API[Kubernetes API]
    API --> O[Strimzi operator<br/>watches Kafka resources]
    O --> B[Brokers: 3 pods<br/>with persistent volumes]
    O --> C[Controllers: 3 pods<br/>with persistent volumes]
    O --> E[Entity Operator]
    E --> TO[Topic Operator:<br/>KafkaTopic → topics]
    E --> UO[User Operator:<br/>KafkaUser → users, ACLs]
```

Strimzi adds new object types to Kubernetes (CRDs, [custom resources](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)):

| Resource | What it describes |
|---|---|
| `Kafka` | the cluster: Kafka version, listeners, authorization, settings |
| `KafkaNodePool` | a group of nodes with one role (brokers or controllers), a replica count and volumes |
| `KafkaTopic` | a topic: partitions, replicas, settings |
| `KafkaUser` | a user: login method and rights (ACLs) |

## Broker addresses

Before deploying a cluster it is worth understanding the main source of access problems. A client connects to the **bootstrap address**, gets the cluster metadata and then reaches brokers at the addresses they advertised:

`advertised.py`:

```python
from confluent_kafka.admin import AdminClient

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
metadata = admin.list_topics(timeout=10)
for broker in metadata.brokers.values():
    print("broker", broker.id, "advertises", f"{broker.host}:{broker.port}")
```

```text
broker 1 advertises localhost:9092
```

The broker from [module 01](../01-kafka-basics/basics.en.md#preparation) advertised `localhost:9092`: for a client on the same machine that is right. Had it advertised an internal address that the client cannot reach, connecting to the bootstrap address would succeed, while writing and reading would hang on the call to the broker. This is the most common mistake when accessing Kafka from outside a Kubernetes cluster; Strimzi offers different listener types for it ([advanced theory](advanced.en.md)). In this module clients run inside the cluster.

## Preparation

A Kubernetes cluster (the examples use a learning kind cluster, context `kind-learn`; see [Kubernetes](../../../kubernetes/overview.en.md)) and `kubectl` are needed. All resources are created in a separate namespace:

```bash
kubectl create namespace learn-14
```

```text
namespace/learn-14 created
```

## Installing Strimzi

The operator manifest is downloaded from the Strimzi release; its default namespace is replaced with your own. The operator is installed into the namespace `learn-14` and watches that same namespace. In production always install a specific release, not `latest`:

```bash
curl -sL https://github.com/strimzi/strimzi-kafka-operator/releases/download/1.4.0/strimzi-cluster-operator-1.4.0.yaml \
  | sed 's/namespace: .*/namespace: learn-14/' | kubectl create -f - -n learn-14
kubectl wait deployment/strimzi-cluster-operator --for=condition=Available --timeout=240s -n learn-14
```

```text
...
customresourcedefinition.apiextensions.k8s.io/kafkabridges.kafka.strimzi.io created
deployment.apps/strimzi-cluster-operator condition met
```

New object type definitions (CRDs), access roles and the operator's deployment were created. Operator version 1.4.0 supports Kafka 4.3.0, 4.3.1, 4.3.2 and 4.4.0 (the list of images is in its deployment settings); for the Kafka version 4.3.1 chosen in the examples the image is `quay.io/strimzi/kafka:1.4.0-kafka-4.3.1`.

## The cluster

The cluster is described by three objects in one file `cluster.yaml`: two node pools and `Kafka` itself.

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaNodePool
metadata:
  name: controller
  labels:
    strimzi.io/cluster: my-cluster
spec:
  replicas: 3
  roles: [controller]
  storage:
    type: jbod
    volumes:
      - id: 0
        type: persistent-claim
        size: 1Gi
        kraftMetadata: shared
---
apiVersion: kafka.strimzi.io/v1
kind: KafkaNodePool
metadata:
  name: broker
  labels:
    strimzi.io/cluster: my-cluster
spec:
  replicas: 3
  roles: [broker]
  storage:
    type: jbod
    volumes:
      - id: 0
        type: persistent-claim
        size: 5Gi
        kraftMetadata: shared
---
apiVersion: kafka.strimzi.io/v1
kind: Kafka
metadata:
  name: my-cluster
spec:
  kafka:
    version: 4.3.1
    metadataVersion: 4.3-IV0
    listeners:
      - name: tls
        port: 9093
        type: internal
        tls: true
        authentication:
          type: tls
    authorization:
      type: simple
    config:
      default.replication.factor: 3
      min.insync.replicas: 2
      offsets.topic.replication.factor: 3
      transaction.state.log.replication.factor: 3
      transaction.state.log.min.isr: 2
  entityOperator:
    topicOperator: {}
    userOperator: {}
```

Walkthrough of the manifest:

- A `KafkaNodePool` describes a group of nodes of **one role**: three **controllers** (they keep cluster metadata and form a quorum, [module 07](../07-replication-and-availability/basics.en.md)) and three **brokers** (they store data). The label `strimzi.io/cluster: my-cluster` links a pool to the cluster. The volume sizes in the example are for learning (1 GB and 5 GB); in production brokers get hundreds of gigabytes.
- `storage: jbod` with `persistent-claim` — each pod has a persistent volume (PersistentVolumeClaim); it survives a pod restart.
- `Kafka` sets the version, one internal listener `tls` on port 9093 with encryption and login by client certificate, `simple` authorization (ACLs, [module 11](../11-security/basics.en.md)) and durability settings: three replicas, `min.insync.replicas: 2`.
- `entityOperator` enables two helpers: the Topic Operator and the User Operator (below).

Applying and checking:

```bash
kubectl apply -f cluster.yaml -n learn-14
kubectl wait kafka/my-cluster --for=condition=Ready --timeout=600s -n learn-14
kubectl get kafka,kafkanodepool,pods -n learn-14
```

```text
kafka.kafka.strimzi.io/my-cluster   True    4.3.1   4.3-IV0
kafkanodepool.kafka.strimzi.io/broker       3   ["broker"]       [0,1,2]
kafkanodepool.kafka.strimzi.io/controller   3   ["controller"]   [3,4,5]
my-cluster-broker-0                         1/1   Running
my-cluster-broker-1                         1/1   Running
my-cluster-broker-2                         1/1   Running
my-cluster-controller-3                     1/1   Running
my-cluster-controller-4                     1/1   Running
my-cluster-controller-5                     1/1   Running
my-cluster-entity-operator-…                2/2   Running
strimzi-cluster-operator-…                  1/1   Running
```

(The output is shortened: some columns are omitted.) Walkthrough:

- The cluster is `Ready=True`, Kafka 4.3.1. The first start takes several minutes: the Kafka image (about 450 MB) is downloaded.
- The brokers got numbers 0, 1, 2, the controllers 3, 4, 5: each pod has a persistent name and number.
- The Entity Operator is a pod of two containers (the Topic Operator and the User Operator).

## Topics and users

A topic and users are described by the same kind of manifests, and the operators bring the cluster in line.

`topic.yaml`:

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaTopic
metadata:
  name: orders
  labels:
    strimzi.io/cluster: my-cluster
spec:
  partitions: 12
  replicas: 3
  config:
    retention.ms: 604800000
```

`user.yaml` — the users `billing` (the shipping service reads orders) and `shop` (the shop writes):

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaUser
metadata:
  name: billing
  labels:
    strimzi.io/cluster: my-cluster
spec:
  authentication:
    type: tls
  authorization:
    type: simple
    acls:
      - resource: {type: topic, name: orders}
        operations: [Read, Describe]
      - resource: {type: group, name: billing}
        operations: [Read]
---
apiVersion: kafka.strimzi.io/v1
kind: KafkaUser
metadata:
  name: shop
  labels:
    strimzi.io/cluster: my-cluster
spec:
  authentication:
    type: tls
  authorization:
    type: simple
    acls:
      - resource: {type: topic, name: orders}
        operations: [Write, Describe]
```

```bash
kubectl apply -f topic.yaml -f user.yaml -n learn-14
kubectl get kafkatopic,kafkauser -n learn-14
kubectl get secret billing shop -n learn-14
```

```text
kafkatopic.kafka.strimzi.io/orders   my-cluster   12   3   True
kafkauser.kafka.strimzi.io/billing   my-cluster   tls   simple   True
kafkauser.kafka.strimzi.io/shop      my-cluster   tls   simple   True
NAME      TYPE     DATA   AGE
billing   Opaque   5      20s
shop      Opaque   5      20s
```

The topic was created with 12 partitions and 3 replicas, the users are ready. For each `KafkaUser` the User Operator issued a **client certificate** and put it into a secret with the same name (the keys are `user.crt`, `user.key`, the store `user.p12` and its password `user.password`). The Kafka user is named after the field in the certificate: `CN=billing`. The rights match [module 11](../11-security/basics.en.md): `billing` reads the topic and the group, `shop` writes to the topic. Do not change the same topics and rights bypassing the resources: the operator will restore the values from the manifest.

## Checking the rights

Start a helper pod with the Kafka image, with the users' secrets and the cluster's certificate authority certificate (the secret `my-cluster-cluster-ca-cert`) mounted into it, and create a client file for each user.

`client-pod.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: client
spec:
  containers:
    - name: kafka
      image: quay.io/strimzi/kafka:1.4.0-kafka-4.3.1
      command: [sleep, "3600"]
      volumeMounts:
        - {name: billing, mountPath: /certs/billing, readOnly: true}
        - {name: shop, mountPath: /certs/shop, readOnly: true}
        - {name: ca, mountPath: /certs/ca, readOnly: true}
  volumes:
    - name: billing
      secret: {secretName: billing}
    - name: shop
      secret: {secretName: shop}
    - name: ca
      secret: {secretName: my-cluster-cluster-ca-cert}
```

```bash
kubectl apply -f client-pod.yaml -n learn-14
kubectl wait pod/client --for=condition=Ready --timeout=120s -n learn-14
kubectl exec -n learn-14 client -- sh -c '
for u in billing shop; do cat > /tmp/$u.properties <<EOF
security.protocol=SSL
ssl.truststore.type=PEM
ssl.truststore.location=/certs/ca/ca.crt
ssl.keystore.type=PKCS12
ssl.keystore.location=/certs/$u/user.p12
ssl.keystore.password=$(cat /certs/$u/user.password)
EOF
done
B=my-cluster-kafka-bootstrap:9093
echo "--- shop writes"; printf "order-1\norder-2\n" | /opt/kafka/bin/kafka-console-producer.sh --bootstrap-server $B --command-config /tmp/shop.properties --topic orders 2>&1 | grep -i "error\|exception" | head -2; echo done
echo "--- billing reads"; /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server $B --command-config /tmp/billing.properties --topic orders --group billing --from-beginning --timeout-ms 10000 2>&1 | grep -v "^\[\|KIP-848" | head -5
echo "--- billing writes"; echo order-3 | /opt/kafka/bin/kafka-console-producer.sh --bootstrap-server $B --command-config /tmp/billing.properties --topic orders 2>&1 | grep -i "exception" | head -2
echo "--- shop reads"; /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server $B --command-config /tmp/shop.properties --topic orders --group billing --from-beginning --timeout-ms 8000 2>&1 | grep -i "exception" | head -2
'
```

```text
--- shop writes
done
--- billing reads
order-1
order-2
org.apache.kafka.common.errors.TimeoutException
--- billing writes
org.apache.kafka.common.errors.ClusterAuthorizationException: Cluster authorization failed.
--- shop reads
org.apache.kafka.common.errors.GroupAuthorizationException: Not authorized to access group: billing
```

Walkthrough:

- The address `my-cluster-kafka-bootstrap:9093` is the name of the Kubernetes service created by the operator: the bootstrap address inside the cluster.
- `shop` wrote two orders; `billing` read both (`order-1`, `order-2`). The final `TimeoutException` is not a denial: the console consumer ended by `--timeout-ms` when no new records appeared.
- `billing` cannot write: `ClusterAuthorizationException`. A producer is idempotent by default ([module 05](../05-delivery-semantics/basics.en.md)) and needs the right to write to some topic; `billing` has none.
- `shop` cannot read with the group `billing`: `GroupAuthorizationException`. `shop` has no read rights on either the topic or the group.

So the rights from `KafkaUser` manifests work like the ACLs granted by hand in [module 11](../11-security/basics.en.md).

## Restarting a broker

Delete the pod of broker 1 and see what happens:

```bash
kubectl delete pod my-cluster-broker-1 -n learn-14
kubectl get pods -n learn-14 | grep broker-1
kubectl get pvc -n learn-14 | grep broker-1
```

```text
pod "my-cluster-broker-1" deleted from learn-14 namespace
my-cluster-broker-1   0/1   ContainerCreating
my-cluster-broker-1   1/1   Running   (after ~50 seconds)
data-0-my-cluster-broker-1   Bound
```

The pod came back **with the same name and the same volume** `data-0-my-cluster-broker-1`: the broker kept its identity and data, then caught up with the replicas. The topic stays available: the `billing` consumer, started again, continued reading from its committed position. Meanwhile the two other brokers served the partitions (`min.insync.replicas: 2`).

## When to use

| Scenario | Is Kafka on Kubernetes suitable |
|---|---|
| Other systems already run in Kubernetes and the team knows Kubernetes | yes: Strimzi gives one way of management |
| A cluster for development and tests is needed | yes, as a small cluster |
| Critical data, no experience operating Kafka and Kubernetes | careful: consider managed Kafka from a cloud provider |
| Very high disk and network load | yes, but with dedicated nodes and fast volumes ([advanced theory](advanced.en.md)) |

| Criterion | Strimzi on Kubernetes | Managed Kafka (cloud) | Brokers on virtual machines |
|---|---|---|---|
| Who operates | you, the operator automates | the provider | you, by hand or your own automation |
| Updates, certificates | the operator, one at a time | the provider | by hand |
| Cost | nodes and volumes | a service fee | nodes |
| Control and tuning | full | limited | full |

The comparison gives guidelines from product documentation, not measurements. A similar approach for another store is [OpenSearch on Kubernetes](../../../opensearch/modules/14-kubernetes/overview.en.md).

## Cleaning up

```bash
kubectl delete pod client -n learn-14
kubectl delete -f cluster.yaml -f topic.yaml -f user.yaml -n learn-14
kubectl delete pvc --all -n learn-14
curl -sL https://github.com/strimzi/strimzi-kafka-operator/releases/download/1.4.0/strimzi-cluster-operator-1.4.0.yaml \
  | sed 's/namespace: .*/namespace: learn-14/' | kubectl delete -f - -n learn-14
kubectl delete namespace learn-14
```

Broker volumes are not deleted together with the cluster, hence `kubectl delete pvc --all`. The command with the operator manifest removes the operator and its CRDs.

## Try it yourself

<details>
<summary>1. What happens if <code>billing</code> is granted the <code>Write</code> right on the topic <code>orders</code> and the write is repeated?</summary>

The write succeeds: the denial was due to the missing write right. After adding the right to `acls` of the `KafkaUser` manifest and running `kubectl apply` again, the User Operator updates the ACLs; no broker restart is needed.

</details>

<details>
<summary>2. What happens to the data if a broker pod is deleted?</summary>

The data stays: the volume (PersistentVolumeClaim) lives separately from the pod, and the new pod with the same name attaches the same volume. Data is lost when the volume is deleted.

</details>

<details>
<summary>3. Why does the manifest have three controllers, not one?</summary>

Controllers form a quorum and keep the cluster metadata. Three nodes survive the failure of one (a majority is two of three); a single node is a point of failure for the whole cluster ([module 07](../07-replication-and-availability/basics.en.md)).

</details>

## Common beginner mistakes

- ❌ Running brokers as an ordinary Deployment without persistent volumes → ✅ an operator or a StatefulSet with a PersistentVolumeClaim.
- ❌ Installing the operator as `latest` in production → ✅ pin a release and update deliberately.
- ❌ Changing topics and ACLs bypassing `KafkaTopic` and `KafkaUser` → ✅ the operator restores the manifest values; change the manifest.
- ❌ Reaching brokers from outside by an internal address → ✅ a listener with the right access type ([advanced theory](advanced.en.md)).
- ❌ Leaving volumes after deleting the cluster → ✅ delete PersistentVolumeClaims separately.
- ❌ Granting a client a right on the topic only, without the group → ✅ both ([module 11](../11-security/basics.en.md)).

## Summary

- A Kafka broker needs an identity, a persistent disk and a stable address: that is why in Kubernetes it is run through an operator, not as an ordinary Deployment.
- Strimzi adds the resources `Kafka`, `KafkaNodePool`, `KafkaTopic` and `KafkaUser`; the Topic Operator and User Operator synchronize topics and users.
- A cluster is described by a manifest: roles and node counts, volumes, version, listeners, authorization, replication settings.
- For each `KafkaUser` the operator issues a certificate and puts it into a secret; rights from the manifest work as ordinary ACLs.
- A restarted broker pod returns with the same name and volume, and the cluster survives it without data loss.
- Operator and Kafka versions are pinned; volumes are deleted separately.

**Next:** listener types for access from outside, storage, spreading over zones and safe updates are in the [advanced theory](advanced.en.md). The next steps in the track are the recipes from the [roadmap](../../overview.en.md): retries in a consumer, an exactly-once pipeline, the outbox pattern.

## Related materials

- Next: [advanced theory](advanced.en.md) — listener types, storage, zones, safe restart
- Earlier: [07 · Replication and availability](../07-replication-and-availability/basics.en.md), [11 · Security](../11-security/basics.en.md), [13 · Internals](../13-internals/basics.en.md)
- Roadmap: [Kafka track](../../overview.en.md)
- Kubernetes: [storage](../../../kubernetes/modules/08-storage/overview.en.md), [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- Analog: [OpenSearch on Kubernetes](../../../opensearch/modules/14-kubernetes/overview.en.md)

## Sources

- [Strimzi supported versions](https://strimzi.io/downloads/)
- [Strimzi quickstart](https://strimzi.io/quickstarts/)
- [Persistent cluster example 1.4.0](https://github.com/strimzi/strimzi-kafka-operator/blob/1.4.0/examples/kafka/kafka-persistent.yaml)
- [Deploying and managing Strimzi](https://strimzi.io/docs/operators/latest/deploying)
