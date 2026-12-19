---
title: "Practicum: storage"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 08-storage
part: 1
tags: [kubernetes, volume, emptydir, persistent-volume, persistent-volume-claim, storage-class, practice]
versions: "kind v0.30 (local-path-provisioner), Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: storage

🌐 [Русский](practice.ru.md) · **English**

All the commands of the module are here in order: from an empty terminal to cleaning up. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, do not type them. Output is trimmed; PV names (`pvc-<uid>`), numbers from `date` and ages will differ on your machine.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md). kind already has the `standard` class with the `local-path` provisioner: it creates volumes in node directories.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-08       # namespace for this module
mkdir -p /tmp/k8s08 && cd /tmp/k8s08    # all files below go here
kubectl get storageclass
```

```text
namespace/learn-08 created
NAME                 PROVISIONER             RECLAIMPOLICY   VOLUMEBINDINGMODE      ALLOWVOLUMEEXPANSION   AGE
standard (default)   rancher.io/local-path   Delete          WaitForFirstConsumer   false                  2d
```

**Check:** the `standard` class is marked `(default)`. PVs and StorageClasses are cluster-wide objects, not namespaced ones: at the end they have to be deleted separately.

## Part 1. emptyDir lives as long as the pod

The container appends a line to a file in the volume and prints it. The command `sleep 3600 & wait` lets us end the container with `pkill sleep`.

```bash
cat > empty.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: scratch}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "echo start-$(date +%s) >> /cache/log; cat /cache/log; sleep 3600 & wait"]
      volumeMounts: [{name: cache, mountPath: /cache}]
  volumes:
    - name: cache
      emptyDir: {}
EOF
kubectl -n learn-08 apply -f empty.yaml
kubectl -n learn-08 wait --for=condition=Ready pod/scratch --timeout=60s
kubectl -n learn-08 exec scratch -- pkill sleep      # the container exits and is restarted
sleep 5
kubectl -n learn-08 get pod scratch
kubectl -n learn-08 logs scratch                     # two lines: the file survived the restart
```

```text
pod/scratch created
pod/scratch condition met
NAME      READY   STATUS    RESTARTS     AGE
scratch   1/1     Running   1 (6s ago)   8s
start-1797699988
start-1797699990
```

Now recreate the pod:

```bash
kubectl -n learn-08 delete pod scratch --now
kubectl -n learn-08 apply -f empty.yaml
kubectl -n learn-08 wait --for=condition=Ready pod/scratch --timeout=60s
kubectl -n learn-08 logs scratch                     # one line: a new pod gets an empty volume
kubectl -n learn-08 delete pod scratch --now
```

```text
pod "scratch" deleted from learn-08 namespace
start-1797699999
```

**Check:** a container restart keeps the `emptyDir`, deleting the pod does not.

## Part 2. A PVC waits for its first pod

```bash
cat > pvc.yaml <<'EOF'
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: data}
spec:
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 1Gi}}
EOF
kubectl -n learn-08 apply -f pvc.yaml
kubectl -n learn-08 get pvc
kubectl -n learn-08 describe pvc data | sed -n '/^Events/,$p'
```

```text
persistentvolumeclaim/data created
NAME   STATUS    VOLUME   CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
data   Pending                                      standard       <unset>                 4s
Events:
  Type    Reason                Age   From                         Message
  ----    ------                ----  ----                         -------
  Normal  WaitForFirstConsumer  4s    persistentvolume-controller  waiting for first consumer to be created before binding
```

**Check:** `Pending` is normal here: the `standard` class works in `WaitForFirstConsumer` mode.

## Part 3. Data outlives the pod

The `writer` pod writes a file to the volume, the `reader` pod reads it.

```bash
cat > writer.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: writer}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "echo persisted-$(date +%s) > /data/file.txt; sleep 3600"]
      volumeMounts: [{name: d, mountPath: /data}]
  volumes:
    - name: d
      persistentVolumeClaim: {claimName: data}
EOF
sed -e 's/writer/reader/' -e 's#echo persisted-$(date +%s) > /data/file.txt; ##' writer.yaml > reader.yaml   # same pod without the write
kubectl -n learn-08 apply -f writer.yaml
kubectl -n learn-08 wait --for=condition=Ready pod/writer --timeout=90s
kubectl -n learn-08 get pvc
kubectl get pv -o custom-columns=NAME:.metadata.name,CAP:.spec.capacity.storage,MODE:.spec.accessModes,RECLAIM:.spec.persistentVolumeReclaimPolicy,SC:.spec.storageClassName,STATUS:.status.phase,CLAIM:.spec.claimRef.name
```

```text
pod/writer created
pod/writer condition met
NAME   STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
data   Bound    pvc-64733501-86fd-4fbf-8ae0-8b748f84ea0e   1Gi        RWO            standard       <unset>                 70s
NAME                                       CAP   MODE              RECLAIM   SC         STATUS   CLAIM
pvc-64733501-86fd-4fbf-8ae0-8b748f84ea0e   1Gi   [ReadWriteOnce]   Delete    standard   Bound    data
```

As soon as a pod appeared, the provisioner created a PV and the PVC became `Bound`. Delete the writer and start the reader:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-08 exec writer -- cat /data/file.txt
kubectl -n learn-08 delete pod writer --now
kubectl -n learn-08 apply -f reader.yaml
kubectl -n learn-08 wait --for=condition=Ready pod/reader --timeout=90s
MSYS_NO_PATHCONV=1 kubectl -n learn-08 exec reader -- cat /data/file.txt     # the same line
MSYS_NO_PATHCONV=1 docker exec learn-control-plane sh -c "ls /var/local-path-provisioner/; cat /var/local-path-provisioner/*_learn-08_data/file.txt"
```

```text
persisted-1797700017
pod "writer" deleted from learn-08 namespace
pod/reader created
pod/reader condition met
persisted-1797700017
pvc-64733501-86fd-4fbf-8ae0-8b748f84ea0e_learn-08_data
persisted-1797700017
```

**Check:** the file lives in a directory on the node, named `<PV>_<namespace>_<PVC>`.

## Part 4. Deleting a PVC

```bash
kubectl -n learn-08 delete pvc data --wait=false
kubectl -n learn-08 get pvc data                                         # still used by reader
kubectl -n learn-08 get pvc data -o jsonpath='{.metadata.finalizers}{"\n"}'
```

```text
persistentvolumeclaim "data" deleted from learn-08 namespace
NAME   STATUS        VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
data   Terminating   pvc-64733501-86fd-4fbf-8ae0-8b748f84ea0e   1Gi        RWO            standard       <unset>                 77s
["kubernetes.io/pvc-protection"]
```

A finalizer holds the PVC while a pod uses it. Remove the pod:

```bash
kubectl -n learn-08 delete pod reader --now
sleep 5
kubectl -n learn-08 get pvc
kubectl get pv
MSYS_NO_PATHCONV=1 docker exec learn-control-plane sh -c "ls /var/local-path-provisioner/"   # empty
```

```text
pod "reader" deleted from learn-08 namespace
No resources found in learn-08 namespace.
No resources found
```

> ⚠️ With the `Delete` policy (the `standard` class has it) deleting a PVC erases the PV and the data on the node. To keep the data you need the `Retain` policy: part 6.

## Part 5. A static PV and binding rules

The PV is created in advance; `storageClassName: ""` on a PVC means "look for an existing PV, do not provision a new one". The second PVC asks for more than there is.

```bash
cat > static.yaml <<'EOF'
apiVersion: v1
kind: PersistentVolume
metadata: {name: static-pv}
spec:
  capacity: {storage: 500Mi}
  accessModes: [ReadWriteOnce]
  persistentVolumeReclaimPolicy: Retain
  storageClassName: ""
  hostPath: {path: /mnt/static-data}
---
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: static-claim}
spec:
  storageClassName: ""
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 200Mi}}
---
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: too-big}
spec:
  storageClassName: ""
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 5Gi}}
EOF
kubectl -n learn-08 apply -f static.yaml      # -n applies to the PVCs; the PV has no namespace
sleep 3
kubectl -n learn-08 get pvc static-claim too-big
kubectl get pv static-pv
kubectl -n learn-08 describe pvc too-big | grep FailedBinding
```

```text
persistentvolume/static-pv created
persistentvolumeclaim/static-claim created
persistentvolumeclaim/too-big created
NAME           STATUS    VOLUME      CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
static-claim   Bound     static-pv   500Mi      RWO                           <unset>                 3s
too-big        Pending                                                        <unset>                 3s
NAME        CAPACITY   ACCESS MODES   RECLAIM POLICY   STATUS   CLAIM                   STORAGECLASS   VOLUMEATTRIBUTESCLASS   REASON   AGE
static-pv   500Mi      RWO            Retain           Bound    learn-08/static-claim                  <unset>                          3s
  Normal  FailedBinding  3s    persistentvolume-controller  no persistent volumes available for this claim and no storage class is set
```

**Check:** `static-claim` asked for 200 MiB and got the whole 500 MiB PV: a PV is bound as a whole. There is no suitable PV for `too-big`.

## Part 6. A StorageClass with Retain and volume expansion

```bash
cat > retain.yaml <<'EOF'
apiVersion: storage.k8s.io/v1
kind: StorageClass
metadata: {name: retain-sc}
provisioner: rancher.io/local-path
reclaimPolicy: Retain
volumeBindingMode: WaitForFirstConsumer
---
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: keep}
spec:
  storageClassName: retain-sc
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 100Mi}}
---
apiVersion: v1
kind: Pod
metadata: {name: keeper}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "echo do-not-lose > /data/important.txt; sleep 3600"]
      volumeMounts: [{name: d, mountPath: /data}]
  volumes:
    - name: d
      persistentVolumeClaim: {claimName: keep}
EOF
kubectl -n learn-08 apply -f retain.yaml
kubectl -n learn-08 wait --for=condition=Ready pod/keeper --timeout=90s
kubectl -n learn-08 get pvc keep
kubectl -n learn-08 patch pvc keep -p '{"spec":{"resources":{"requests":{"storage":"200Mi"}}}}'   # expansion is not allowed
```

```text
storageclass.storage.k8s.io/retain-sc created
persistentvolumeclaim/keep created
pod/keeper created
pod/keeper condition met
NAME   STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
keep   Bound    pvc-7ea956d5-dfa4-4c3b-b1e1-5a53643e7cc0   100Mi      RWO            retain-sc      <unset>                 6s
Error from server (Forbidden): persistentvolumeclaims "keep" is forbidden: only dynamically provisioned pvc can be resized and the storageclass that provisions the pvc must support resize
```

Delete the pod and the PVC: the PV and the data stay.

```bash
PV=$(kubectl -n learn-08 get pvc keep -o jsonpath='{.spec.volumeName}')
kubectl -n learn-08 delete pod keeper --now
kubectl -n learn-08 delete pvc keep
kubectl get pv $PV -o custom-columns=NAME:.metadata.name,RECLAIM:.spec.persistentVolumeReclaimPolicy,STATUS:.status.phase,CLAIM:.spec.claimRef.name
MSYS_NO_PATHCONV=1 docker exec learn-control-plane sh -c "cat /var/local-path-provisioner/${PV}_learn-08_keep/important.txt"
```

```text
pod "keeper" deleted from learn-08 namespace
persistentvolumeclaim "keep" deleted from learn-08 namespace
NAME                                       RECLAIM   STATUS     CLAIM
pvc-7ea956d5-dfa4-4c3b-b1e1-5a53643e7cc0   Retain    Released   keep
do-not-lose
```

A `Released` PV does not take a new PVC: it still references the old one. The reference is removed by hand, and the PV is `Available` again:

```bash
kubectl patch pv $PV --type=json -p '[{"op":"remove","path":"/spec/claimRef"}]'
kubectl get pv $PV -o custom-columns=NAME:.metadata.name,STATUS:.status.phase
```

```text
persistentvolume/pvc-7ea956d5-dfa4-4c3b-b1e1-5a53643e7cc0 patched
NAME                                       STATUS
pvc-7ea956d5-dfa4-4c3b-b1e1-5a53643e7cc0   Available
```

## Part 7. Immediate, a block volume, ReadWriteOncePod

A class with `Immediate` and a PVC with `volumeMode: Block` (and a pod that asks for it):

```bash
cat > imm.yaml <<'EOF'
apiVersion: storage.k8s.io/v1
kind: StorageClass
metadata: {name: imm-sc}
provisioner: rancher.io/local-path
volumeBindingMode: Immediate
---
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: imm}
spec:
  storageClassName: imm-sc
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 100Mi}}
---
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: blk}
spec:
  volumeMode: Block
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 100Mi}}
---
apiVersion: v1
kind: Pod
metadata: {name: blk-user}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      volumeDevices: [{name: d, devicePath: /dev/xvda}]
  volumes:
    - name: d
      persistentVolumeClaim: {claimName: blk}
EOF
kubectl -n learn-08 apply -f imm.yaml
sleep 15
kubectl -n learn-08 get pvc imm blk
kubectl -n learn-08 get events --field-selector involvedObject.name=imm,reason=ProvisioningFailed -o custom-columns=MESSAGE:.message | head -2
kubectl -n learn-08 get events --field-selector involvedObject.name=blk -o custom-columns=REASON:.reason,MESSAGE:.message | grep -m1 ProvisioningFailed
```

```text
NAME   STATUS    VOLUME   CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
imm    Pending                                      imm-sc         <unset>                 15s
blk    Pending                                      standard       <unset>                 15s
MESSAGE
failed to provision volume with StorageClass "imm-sc": configuration error, no node was specified
ProvisioningFailed     rancher.io/local-path does not support block volume provisioning
```

**Check:** `local-path` picks a directory on the pod's node, so `Immediate` (volumes before the pod) does not suit it; it cannot do block volumes at all.

`ReadWriteOncePod`: a second pod with the same PVC is not scheduled:

```bash
cat > rwop.yaml <<'EOF'
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: single}
spec:
  accessModes: [ReadWriteOncePod]
  resources: {requests: {storage: 100Mi}}
---
apiVersion: v1
kind: Pod
metadata: {name: first}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - {name: c, image: alpine:3.22, command: ["sleep", "3600"], volumeMounts: [{name: d, mountPath: /data}]}
  volumes:
    - {name: d, persistentVolumeClaim: {claimName: single}}
EOF
kubectl -n learn-08 apply -f rwop.yaml
kubectl -n learn-08 wait --for=condition=Ready pod/first --timeout=90s
sed 's/name: first/name: second/' rwop.yaml | sed -n '/^kind: Pod/,$p' | sed '1i apiVersion: v1' > second.yaml   # the same pod named second
kubectl -n learn-08 apply -f second.yaml
sleep 5
kubectl -n learn-08 get pods first second
kubectl -n learn-08 describe pod second | grep FailedScheduling
```

```text
pod/second created
NAME     READY   STATUS    RESTARTS   AGE
first    1/1     Running   0          10s
second   0/1     Pending   0          5s
  Warning  FailedScheduling  5s    default-scheduler  0/1 nodes are available: 1 node(s) unavailable due to PersistentVolumeClaim with ReadWriteOncePod access mode already in-use by another pod. no new claims to deallocate, preemption: 0/1 nodes are available: 1 No preemption victims found for incoming pod.
```

## Part 8. emptyDir in memory and hostPath

```bash
cat > vols.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: vols}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      volumeMounts:
        - {name: mem, mountPath: /mem}
        - {name: host, mountPath: /host, readOnly: true}
  volumes:
    - name: mem
      emptyDir: {medium: Memory, sizeLimit: 16Mi}
    - name: host
      hostPath: {path: /etc/kubernetes}
EOF
kubectl -n learn-08 apply -f vols.yaml
kubectl -n learn-08 wait --for=condition=Ready pod/vols --timeout=60s
MSYS_NO_PATHCONV=1 kubectl -n learn-08 exec vols -- sh -c 'mount | grep " /mem "; df -h /mem | tail -1'
MSYS_NO_PATHCONV=1 kubectl -n learn-08 exec vols -- ls /host
MSYS_NO_PATHCONV=1 kubectl -n learn-08 exec vols -- grep -c client-key-data /host/admin.conf   # the admin key of the cluster
```

```text
tmpfs on /mem type tmpfs (rw,relatime,size=16384k,noswap)
tmpfs                    16.0M         0     16.0M   0% /mem
admin.conf
controller-manager.conf
kubelet.conf
manifests
pki
scheduler.conf
super-admin.conf
1
```

**Check:** an `emptyDir` with `medium: Memory` is a 16 MiB `tmpfs`. A pod with `hostPath` read the cluster admin key from the node: that is why policies forbid `hostPath` for applications.

## Cleaning up

Deleting the namespace removes pods and PVCs. PVs with `Retain`, the classes and the directory on the node are removed separately.

```bash
kubectl delete namespace learn-08
kubectl delete pv static-pv $(kubectl get pv -o jsonpath='{range .items[?(@.spec.storageClassName=="retain-sc")]}{.metadata.name} {end}')
kubectl delete storageclass retain-sc imm-sc
MSYS_NO_PATHCONV=1 docker exec learn-control-plane sh -c 'rm -rf /var/local-path-provisioner/*_learn-08_*'   # data left by Retain
cd ~ && rm -rf /tmp/k8s08
kubectl get pv                                 # expect: No resources found
```

```text
namespace "learn-08" deleted
persistentvolume "static-pv" deleted
persistentvolume "pvc-7ea956d5-dfa4-4c3b-b1e1-5a53643e7cc0" deleted
storageclass.storage.k8s.io "retain-sc" deleted
storageclass.storage.k8s.io "imm-sc" deleted
No resources found
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [ConfigMap and Secret](../07-config-and-secrets/practice.en.md)
