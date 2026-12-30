---
title: "Kubernetes glossary"
lang: en
track: kubernetes
kind: track
doc: glossary
slug: kubernetes
tags: [kubernetes, glossary]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-09
---

# Kubernetes glossary

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Pod

<!-- match: pod, pods -->

The smallest unit you run in Kubernetes: one or more containers that share a network and volumes and always sit on the same node. [More](modules/04-pods/basics.en.md)

## Container

<!-- match: container, containers -->

A process isolated from the rest of the system: the kernel shows it its own file system, network and process list. It is started from an image. [More](modules/01-containers/basics.en.md)

## Image

<!-- match: image, images -->

An immutable template of a container: the application files and startup metadata. It is pulled from a registry. [More](modules/01-containers/basics.en.md)

## Node

<!-- match: node, nodes -->

A machine of the cluster (physical or virtual) on which pods run. [More](modules/02-architecture/basics.en.md)

## Cluster

<!-- match: cluster, clusters -->

A set of nodes plus the managing components (the control plane) that run applications together. [More](modules/02-architecture/basics.en.md)

## kubelet

<!-- match: kubelet -->

The agent on every node: it receives the pods assigned to the node, starts their containers and reports their state. [More](modules/02-architecture/basics.en.md)

## Scheduler

<!-- match: scheduler, default-scheduler -->

The control plane component that picks a node for a new pod, taking resources and constraints into account. [More](modules/02-architecture/basics.en.md)

## Controller

<!-- match: controller, controllers -->

A loop that compares the desired state of objects with the actual one and fixes the difference. [More](modules/02-architecture/basics.en.md)

## Manifest

<!-- match: manifest, manifests -->

A file (usually YAML) that describes a Kubernetes object: what should exist. It is applied with `kubectl apply`.

## kubectl

<!-- match: kubectl -->

The command line client: it sends requests to the cluster's API server. [More](modules/03-local-cluster-and-kubectl/basics.en.md)

## kind

<!-- match: kind v0.34, ~kind cluster -->

A tool for a local Kubernetes cluster in which every node is a Docker container. [More](modules/03-local-cluster-and-kubectl/basics.en.md)

## Namespace

<!-- match: namespace, namespaces -->

A partition of the cluster for objects: names are unique inside it, and rights and quotas are assigned to it. [More](modules/10-namespaces-and-rbac/basics.en.md)

## Labels

<!-- match: label, labels -->

Key and value pairs on objects. Other objects (Service, Deployment) select their pods by them.

## Scheduling

<!-- match: scheduling -->

Choosing the node a pod will run on. [More](modules/18-scheduling/basics.en.md)

## Pod phase

<!-- match: phase, phases, `status.phase` -->

The coarse state of a pod in `status.phase`: `Pending`, `Running`, `Succeeded`, `Failed` or `Unknown`.

## Pod conditions

<!-- match: conditions, `conditions` -->

A list of yes/no marks about the stages a pod has passed: assigned to a node, initialized, ready for traffic.

## CrashLoopBackOff

<!-- match: CrashLoopBackOff -->

A container keeps exiting, and the kubelet waits longer and longer before starting it again. Look for the cause in the logs and the exit code.

## restartPolicy

<!-- match: restartPolicy -->

The restart rule for the containers of a pod: `Always` (default), `OnFailure` or `Never`.

## Init container

<!-- match: init container, init containers -->

A container that runs before the main ones and must finish successfully: preparing files, waiting for dependencies. [More](modules/04-pods/advanced.en.md#init-containers)

## Sidecar

<!-- match: sidecar, sidecars -->

A helper container next to the main one in the same pod: log collection, a proxy. [More](modules/04-pods/advanced.en.md#native-sidecar)

## Probe

<!-- match: probe, probes, readiness probe, liveness probe, startup probe -->

A check the kubelet runs regularly against a container: is it alive, has it started, is it ready for traffic. [More](modules/11-probes-and-resources/basics.en.md)

## Requests and limits

<!-- match: `requests`, `limits`, resource requests, requests and limits -->

`requests` is how much to reserve when choosing a node; `limits` is the ceiling the container is not allowed to exceed. [More](modules/11-probes-and-resources/basics.en.md)

## QoS class

<!-- match: QoS, BestEffort, Burstable, Guaranteed -->

The class of a pod (`Guaranteed`, `Burstable`, `BestEffort`), derived from requests and limits; it affects who is evicted first when memory runs out. [More](modules/11-probes-and-resources/basics.en.md)

## Service

<!-- match: Service -->

A stable address and DNS name for a group of pods selected by labels. [More](modules/06-services/basics.en.md)

## Deployment

<!-- match: Deployment -->

An object that keeps the given number of identical pods and updates them gradually. [More](modules/05-deployments/basics.en.md)

## ReplicaSet

<!-- match: ReplicaSet -->

Keeps the given number of pod copies. Normally created through a Deployment rather than by hand. [More](modules/05-deployments/basics.en.md)

## Job

<!-- match: Job -->

An object for a task that must run to completion; failed runs are retried. [More](modules/12-workloads/basics.en.md)

## Volume

<!-- match: volume, volumes, emptyDir -->

A directory available to the containers of a pod; it survives a container restart. `emptyDir` lives as long as the pod. [More](modules/08-storage/basics.en.md)

## SIGTERM and SIGKILL

<!-- match: SIGTERM, SIGKILL -->

Signals that stop a process: `SIGTERM` asks it to exit by itself, `SIGKILL` kills it at once and cannot be caught.

## Grace period

<!-- match: terminationGracePeriodSeconds, grace period -->

The time a pod is given to shut down properly after `SIGTERM`; then its containers are killed. 30 seconds by default.

## etcd

<!-- match: etcd -->

The key-value store that holds all objects of the cluster. [More](modules/02-architecture/basics.en.md)

## API server

<!-- match: API server, kube-apiserver -->

The entry point of the control plane: all objects of the cluster are read and changed through it. [More](modules/02-architecture/basics.en.md)

## cgroups

<!-- match: cgroup, cgroups -->

A Linux kernel mechanism that limits and accounts CPU, memory and other resources of a group of processes.

## containerd

<!-- match: containerd -->

The container runtime on a node: it pulls images and runs containers on the kubelet's orders.

## Control plane

<!-- match: control plane -->

The managing part of a cluster: the API server, etcd, the scheduler and the controller manager. It decides what should run and where. [More](modules/02-architecture/basics.en.md)

## kube-proxy

<!-- match: kube-proxy -->

A component on every node that sets up network rules so that traffic to a Service reaches its pods. [More](modules/06-services/basics.en.md)

## kubeconfig

<!-- match: kubeconfig -->

A file with cluster addresses, credentials and contexts that `kubectl` reads. [More](modules/03-local-cluster-and-kubectl/basics.en.md)

## kubectl context

<!-- match: context, contexts -->
<!-- in: modules/03-local-cluster-and-kubectl, tools/kubectx-kubens, tools/k9s -->

The combination of cluster, user and namespace from kubeconfig that `kubectl` currently works with. [More](modules/03-local-cluster-and-kubectl/basics.en.md)

## Image registry

<!-- match: registry, registries -->

A service where images are stored and pulled from: Docker Hub, GitHub Container Registry and others. [More](modules/01-containers/basics.en.md)

## Image layer

<!-- match: layer, layers -->
<!-- in: modules/01-containers -->

A set of file system changes; an image is a stack of them. Unchanged layers come from the cache. [More](modules/01-containers/basics.en.md)

## Dockerfile

<!-- match: Dockerfile -->

The text recipe for building an image: a base image and the steps on top of it. [More](modules/01-containers/basics.en.md)

## Rolling update

<!-- match: rolling update, rolling updates -->

Replacing old pods with new ones gradually so that the application stays available. [More](modules/05-deployments/basics.en.md)

## Rollback

<!-- match: rollback -->

Returning a Deployment to one of its previous revisions. [More](modules/05-deployments/basics.en.md)

## ClusterIP

<!-- match: ClusterIP -->

The default Service type: a virtual IP reachable only inside the cluster. [More](modules/06-services/basics.en.md)

## NodePort

<!-- match: NodePort -->

A Service type that opens the same port on every node. [More](modules/06-services/basics.en.md)

## LoadBalancer

<!-- match: LoadBalancer -->

A Service type for which the cloud, or an equivalent in the cluster, provides an external load balancer with an address. [More](modules/06-services/basics.en.md)

## Headless Service

<!-- match: headless Service -->

A Service without a shared IP (`clusterIP: None`): DNS returns the addresses of the pods themselves. [More](modules/06-services/basics.en.md)

## EndpointSlice

<!-- match: EndpointSlice, EndpointSlices -->

The list of pod addresses behind a Service. A controller maintains it from pod labels and readiness. [More](modules/06-services/basics.en.md)

## CoreDNS

<!-- match: CoreDNS -->

The DNS server of a cluster: it names services like `service.namespace.svc.cluster.local`. [More](modules/06-services/basics.en.md)

## ConfigMap

<!-- match: ConfigMap, ConfigMaps -->

An object with non-secret configuration that pods receive as environment variables or files. [More](modules/07-config-and-secrets/basics.en.md)

## Secret

<!-- match: Secret, Secrets -->

An object for passwords, tokens and keys. The values are base64-encoded, which is not encryption. [More](modules/07-config-and-secrets/basics.en.md)

## PersistentVolume

<!-- match: PersistentVolume, PersistentVolumes -->

A piece of persistent storage in the cluster that lives independently of pods. [More](modules/08-storage/basics.en.md)

## PersistentVolumeClaim

<!-- match: PersistentVolumeClaim, PVC -->

A request for storage: size and access mode. A pod uses a volume through it. [More](modules/08-storage/basics.en.md)

## StorageClass

<!-- match: StorageClass -->

A description of a kind of storage; volumes are provisioned automatically from it. [More](modules/08-storage/basics.en.md)

## CSI

<!-- match: CSI -->

Container Storage Interface: the standard interface through which storage drivers are plugged in. [More](modules/08-storage/basics.en.md)

## CNI

<!-- match: CNI -->

Container Network Interface: the interface of the network plugins that give pods networking and addresses. [More](modules/02-architecture/basics.en.md)

## Ingress

<!-- match: Ingress -->

HTTP routing rules from outside to services by host and path. They work only if the cluster has an Ingress controller. [More](modules/09-ingress-and-gateway-api/basics.en.md)

## Gateway API

<!-- match: Gateway API, HTTPRoute -->

A newer set of objects for traffic routing (`Gateway`, `HTTPRoute`), the successor of the Ingress idea. [More](modules/09-ingress-and-gateway-api/basics.en.md)

## RBAC

<!-- match: RBAC -->

Role-based access control: a role lists the allowed actions, a binding grants it to a user or a ServiceAccount. [More](modules/10-namespaces-and-rbac/basics.en.md)

## Role and ClusterRole

<!-- match: Role, ClusterRole, RoleBinding, ClusterRoleBinding -->
<!-- in: modules/10-namespaces-and-rbac -->

`Role` is a set of permissions in one namespace, `ClusterRole` is cluster-wide or reusable. A binding assigns a role to a subject. [More](modules/10-namespaces-and-rbac/basics.en.md)

## ServiceAccount

<!-- match: ServiceAccount, ServiceAccounts -->

An identity for programs inside the cluster: a pod calls the API with it. [More](modules/10-namespaces-and-rbac/basics.en.md)

## ResourceQuota and LimitRange

<!-- match: ResourceQuota, LimitRange -->

`ResourceQuota` limits the total resources of a namespace, `LimitRange` sets bounds and defaults for individual pods and containers. [More](modules/10-namespaces-and-rbac/basics.en.md)

## OOMKilled

<!-- match: OOMKilled, OOM -->

The kernel killed a process for lack of memory, usually because the container exceeded its limit. [More](modules/11-probes-and-resources/basics.en.md)

## Throttling

<!-- match: throttling -->

Slowing down a container that has hit its CPU limit. [More](modules/11-probes-and-resources/basics.en.md)

## StatefulSet

<!-- match: StatefulSet -->

Manages pods with stable names and their own volumes: databases, brokers. [More](modules/12-workloads/basics.en.md)

## DaemonSet

<!-- match: DaemonSet -->

Runs a copy of a pod on every node (or on selected ones): log and monitoring agents. [More](modules/12-workloads/basics.en.md)

## CronJob

<!-- match: CronJob -->

Creates a Job on a cron schedule. [More](modules/12-workloads/basics.en.md)

## Helm chart

<!-- match: chart, charts -->

A Helm package: manifest templates and default values. [More](modules/13-helm/basics.en.md)

## Helm release

<!-- match: release, releases -->
<!-- in: modules/13-helm -->

An installed instance of a chart in the cluster; it has a name and a revision history. [More](modules/13-helm/basics.en.md)

## values

<!-- match: values.yaml -->

The parameters of a Helm chart that fill its templates. [More](modules/13-helm/basics.en.md)

## Kustomize: base and overlay

<!-- match: overlay, overlays, base -->
<!-- in: modules/14-kustomize -->

The base is the common manifests, an overlay is the changes on top of them for one environment. No templates. [More](modules/14-kustomize/basics.en.md)

## HPA

<!-- match: HPA, HorizontalPodAutoscaler -->

HorizontalPodAutoscaler changes the number of replicas based on metrics such as CPU use. [More](modules/15-autoscaling/basics.en.md)

## VPA

<!-- match: VPA -->

VerticalPodAutoscaler adjusts the requests and limits of pods. It is installed separately. [More](modules/15-autoscaling/basics.en.md)

## metrics-server

<!-- match: metrics-server -->

Collects current CPU and memory use for `kubectl top` and autoscaling. [More](modules/15-autoscaling/basics.en.md)

## Prometheus

<!-- match: Prometheus -->

A monitoring system that scrapes applications and stores metrics; queries are written in PromQL. [More](modules/16-observability/basics.en.md)

## NetworkPolicy

<!-- match: NetworkPolicy, NetworkPolicies -->

Rules for which network traffic of pods is allowed. They work only if the network plugin supports them. [More](modules/17-security/basics.en.md)

## securityContext

<!-- match: securityContext -->

Security settings of a pod or container: user, privileges, capabilities, a read-only file system. [More](modules/17-security/basics.en.md)

## Pod Security Standards

<!-- match: Pod Security Standards, Pod Security Admission -->

Three strictness levels for pods (`privileged`, `baseline`, `restricted`) that can be applied to a namespace. [More](modules/17-security/basics.en.md)

## Taint and toleration

<!-- match: taint, taints, toleration, tolerations -->

A taint on a node repels pods; a toleration in a pod lets it put up with that taint. [More](modules/18-scheduling/basics.en.md)

## Affinity

<!-- match: affinity, anti-affinity, podAntiAffinity, nodeAffinity -->

Rules that attract pods to nodes and to each other, or keep them apart. [More](modules/18-scheduling/basics.en.md)

## Eviction

<!-- match: eviction -->

Removing a pod from a node: under resource pressure or on request, for example during node maintenance. [More](modules/18-scheduling/basics.en.md)

## Drain

<!-- match: drain -->

Emptying a node before maintenance: it is marked unschedulable and its pods are evicted. [More](modules/18-scheduling/basics.en.md)

## PodDisruptionBudget

<!-- match: PodDisruptionBudget, PDB -->

Limits how many pods of an application may be voluntarily evicted at once. [More](modules/18-scheduling/basics.en.md)

## CRD

<!-- match: CRD, CustomResourceDefinition, custom resource, custom resources -->

A CustomResourceDefinition adds your own object type to the API. [More](modules/19-crd-and-operators/basics.en.md)

## Operator

<!-- match: operator, operators -->
<!-- in: modules/19-crd-and-operators -->

A controller for custom resources that automates the operation of a particular system. [More](modules/19-crd-and-operators/basics.en.md)

## Reconcile

<!-- match: reconcile, reconciliation -->

One pass of a controller: read the desired and the actual state and bring the second closer to the first. [More](modules/19-crd-and-operators/basics.en.md)

## Finalizer

<!-- match: finalizer, finalizers -->

A mark on an object that blocks its deletion until a controller has cleaned up. [More](modules/21-troubleshooting/basics.en.md)

## GitOps

<!-- match: GitOps -->

An approach where the desired state of the cluster is kept in Git and an agent inside the cluster applies it. [More](modules/20-gitops/basics.en.md)

## Argo CD

<!-- match: Argo CD -->

A GitOps tool: it watches a repository and synchronizes the cluster with it. [More](modules/20-gitops/basics.en.md)

## ImagePullBackOff

<!-- match: ImagePullBackOff, ErrImagePull -->

The node cannot pull the image (wrong name, no access), and the kubelet retries with growing pauses. [More](modules/21-troubleshooting/basics.en.md)

## kubeadm

<!-- match: kubeadm -->

A tool for installing and upgrading a Kubernetes cluster on prepared machines. [More](modules/21a-cluster-administration/basics.en.md)

## Static pod

<!-- match: static pod, static pods -->

A pod kubelet starts from a file on the node without the API server. [More](modules/21a-cluster-administration/basics.en.md)
