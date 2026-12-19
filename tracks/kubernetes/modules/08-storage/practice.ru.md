---
title: "Практикум: хранилище"
lang: ru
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

# Практикум: хранилище

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; имена PV (`pvc-<uid>`), числа из `date` и возраст у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md). В kind уже есть класс `standard` с провайдером `local-path`: он создаёт тома в каталогах ноды.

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

**Проверка:** класс `standard` помечен `(default)`. PV и StorageClass — объекты всего кластера, а не namespace: в конце их нужно удалить отдельно.

## Часть 1. emptyDir живёт столько же, сколько под

Контейнер дописывает строку в файл тома и печатает его. Команда `sleep 3600 & wait` нужна, чтобы контейнер можно было завершить командой `pkill sleep`.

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

Теперь пересоздайте под:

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

**Проверка:** перезапуск контейнера сохраняет `emptyDir`, удаление пода — нет.

## Часть 2. PVC ждёт первого пода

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

**Проверка:** `Pending` здесь — норма: класс `standard` работает в режиме `WaitForFirstConsumer`.

## Часть 3. Данные переживают под

Под `writer` пишет файл в том, под `reader` его читает.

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

Как только появился под, провайдер создал PV, и PVC стал `Bound`. Удалите писателя и запустите читателя:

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

**Проверка:** файл лежит в каталоге на ноде, имя каталога — `<PV>_<namespace>_<PVC>`.

## Часть 4. Удаление PVC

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

Финализатор держит PVC, пока его использует под. Уберите под:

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

> ⚠️ С политикой `Delete` (у класса `standard`) удаление PVC стирает PV и данные на ноде. Чтобы данные остались, нужна политика `Retain` — часть 6.

## Часть 5. Статический PV и правила привязки

PV создаётся заранее, `storageClassName: ""` у PVC означает «искать готовый PV, а не выделять новый». Второй PVC просит больше, чем есть.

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

**Проверка:** `static-claim` просил 200 МиБ, а получил весь PV на 500 МиБ: PV привязывается целиком. Для `too-big` подходящего PV нет.

## Часть 6. StorageClass с Retain и расширение тома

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

Удалите под и PVC: PV и данные останутся.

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

`Released` PV новый PVC не возьмёт: в нём осталась ссылка на старый. Её убирают вручную, и PV снова `Available`:

```bash
kubectl patch pv $PV --type=json -p '[{"op":"remove","path":"/spec/claimRef"}]'
kubectl get pv $PV -o custom-columns=NAME:.metadata.name,STATUS:.status.phase
```

```text
persistentvolume/pvc-7ea956d5-dfa4-4c3b-b1e1-5a53643e7cc0 patched
NAME                                       STATUS
pvc-7ea956d5-dfa4-4c3b-b1e1-5a53643e7cc0   Available
```

## Часть 7. Immediate, блочный том, ReadWriteOncePod

Класс с `Immediate` и PVC с `volumeMode: Block` (и под, который его просит):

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

**Проверка:** `local-path` выбирает каталог на ноде пода, поэтому `Immediate` (тома до пода) ему не подходит; блочные тома он не умеет совсем.

`ReadWriteOncePod`: второй под с тем же PVC не планируется:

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

## Часть 8. emptyDir в памяти и hostPath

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

**Проверка:** `emptyDir` с `medium: Memory` — `tmpfs` на 16 МиБ. Под с `hostPath` прочитал админский ключ кластера с ноды: поэтому `hostPath` в приложениях запрещают политиками.

## Убрать за собой

Namespace удаляет поды и PVC. PV с `Retain`, классы и каталог на ноде удаляются отдельно.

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

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [ConfigMap и Secret](../07-config-and-secrets/practice.ru.md)
