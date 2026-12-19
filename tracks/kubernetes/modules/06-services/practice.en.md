---
title: "Practicum: Service"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 06-services
part: 1
tags: [kubernetes, service, endpointslice, dns, nodeport, headless-service, kube-proxy, practice]
versions: "kind v0.30, Kubernetes 1.34.0 (CoreDNS, kube-proxy iptables), kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: Service

🌐 [Русский](practice.ru.md) · **English**

All the commands of the module are here in order: from an empty terminal to cleaning up. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, do not type them. Output is trimmed; IP addresses, pod names and ages will differ on your machine.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md).

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl get nodes                       # the node learn-control-plane must be Ready
kubectl create namespace learn-06       # namespace for this module
mkdir -p /tmp/k8s06 && cd /tmp/k8s06    # all files below go here
```

```text
NAME                  STATUS   ROLES           AGE   VERSION
learn-control-plane   Ready    control-plane   47h   v1.34.0
namespace/learn-06 created
```

**Check:** the node is `Ready`, the namespace is created. If `learn-06` is left from a previous run, run "Cleaning up" first.

## Part 1. The application for the experiments

Three nginx pods, each answering with its own name, and a client pod with `wget` and `nslookup`:

```bash
cat > app.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 3
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
          ports:
            - {name: http, containerPort: 80}
          command: ["sh", "-c", "echo \"hello from $(hostname)\" > /usr/share/nginx/html/index.html; exec nginx -g 'daemon off;'"]
---
apiVersion: v1
kind: Pod
metadata: {name: client}
spec:
  containers:
    - {name: c, image: alpine:3.22, command: ["sleep", "3600"]}
EOF
kubectl -n learn-06 apply -f app.yaml
kubectl -n learn-06 rollout status deploy/web --timeout=90s
kubectl -n learn-06 wait --for=condition=Ready pod/client --timeout=60s
kubectl -n learn-06 get pods -o custom-columns=NAME:.metadata.name,STATUS:.status.phase,IP:.status.podIP   # note the pod IPs
```

```text
deployment "web" successfully rolled out
pod/client condition met
NAME                  STATUS    IP
client                Running   10.244.0.69
web-57bb85d94-9vk6s   Running   10.244.0.71
web-57bb85d94-b55ws   Running   10.244.0.72
web-57bb85d94-tms8w   Running   10.244.0.70
```

Note that `client` is created before any Service. Part 6 needs this.

## Part 2. Service and endpoints

```bash
cat > svc.yaml <<'EOF'
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  selector:
    app: web
  ports:
    - name: http
      port: 80
      targetPort: http
EOF
kubectl -n learn-06 apply -f svc.yaml
kubectl -n learn-06 get svc web
kubectl -n learn-06 get endpointslices -l kubernetes.io/service-name=web   # the pods behind the Service
kubectl -n learn-06 get endpoints web                                     # the old API, still handy
```

```text
service/web created
NAME   TYPE        CLUSTER-IP      EXTERNAL-IP   PORT(S)   AGE
web    ClusterIP   10.96.253.141   <none>        80/TCP    0s
NAME        ADDRESSTYPE   PORTS   ENDPOINTS                             AGE
web-2ngwf   IPv4          80      10.244.0.70,10.244.0.72,10.244.0.71   0s
Warning: v1 Endpoints is deprecated in v1.33+; use discovery.k8s.io/v1 EndpointSlice
NAME   ENDPOINTS                                      AGE
web    10.244.0.70:80,10.244.0.71:80,10.244.0.72:80   0s
```

**Check:** the endpoints are exactly the IPs of the three `web` pods from part 1; `targetPort: http` turned into port 80 by the container port name.

## Part 3. Load balancing and DNS

```bash
for i in $(seq 1 6); do kubectl -n learn-06 exec client -- wget -qO- http://web; done   # short name
```

```text
hello from web-57bb85d94-tms8w
hello from web-57bb85d94-tms8w
hello from web-57bb85d94-9vk6s
hello from web-57bb85d94-b55ws
hello from web-57bb85d94-9vk6s
hello from web-57bb85d94-9vk6s
```

Requests are spread randomly, not round-robin. CoreDNS resolves the name `web` thanks to the `search` list in the pod's `resolv.conf`:

```bash
kubectl -n learn-06 exec client -- nslookup web.learn-06.svc.cluster.local
MSYS_NO_PATHCONV=1 kubectl -n learn-06 exec client -- cat /etc/resolv.conf
```

```text
Server:		10.96.0.10
Address:	10.96.0.10:53

Name:	web.learn-06.svc.cluster.local
Address: 10.96.253.141

search learn-06.svc.cluster.local svc.cluster.local cluster.local
nameserver 10.96.0.10
options ndots:5
```

An SRV record also gives the port by name:

```bash
kubectl -n learn-06 exec client -- nslookup -type=SRV _http._tcp.web.learn-06.svc.cluster.local | tail -2
```

```text
_http._tcp.web.learn-06.svc.cluster.local	service = 0 100 80 web.learn-06.svc.cluster.local
```

## Part 4. A stable address and port-forward

Delete all pods: the Deployment creates new ones with new IPs, and the Service address stays the same.

```bash
kubectl -n learn-06 delete pod -l app=web --wait=false
kubectl -n learn-06 rollout status deploy/web --timeout=90s
kubectl -n learn-06 get svc web -o jsonpath='{.spec.clusterIP}{"\n"}'          # the same address
kubectl -n learn-06 get endpointslices -l kubernetes.io/service-name=web       # new pod IPs
```

```text
deployment "web" successfully rolled out
10.96.253.141
NAME        ADDRESSTYPE   PORTS   ENDPOINTS                             AGE
web-2ngwf   IPv4          80      10.244.0.73,10.244.0.75,10.244.0.74   16s
```

From your machine you can reach the Service with `port-forward`:

```bash
kubectl -n learn-06 port-forward svc/web 18080:80 >/dev/null &    # background tunnel
sleep 2
curl -s localhost:18080
kill %1                                                           # close the tunnel
```

```text
hello from web-57bb85d94-654s5
```

**Check:** `port-forward` to a Service picks one pod and sticks to it while the tunnel is open: there is no load balancing here.

## Part 5. Service types

```bash
cat > types.yaml <<'EOF'
apiVersion: v1
kind: Service
metadata: {name: web-np}
spec:
  type: NodePort
  selector: {app: web}
  ports: [{port: 80, targetPort: http, nodePort: 30080}]
---
apiVersion: v1
kind: Service
metadata: {name: web-lb}
spec:
  type: LoadBalancer
  selector: {app: web}
  ports: [{port: 80, targetPort: http}]
---
apiVersion: v1
kind: Service
metadata: {name: web-headless}
spec:
  clusterIP: None
  selector: {app: web}
  ports: [{port: 80, targetPort: http}]
---
apiVersion: v1
kind: Service
metadata: {name: ext}
spec:
  type: ExternalName
  externalName: example.com
EOF
kubectl -n learn-06 apply -f types.yaml
kubectl -n learn-06 get svc
```

```text
service/web-np created
service/web-lb created
Warning: spec.SessionAffinity is ignored for headless services
service/web-headless created
service/ext created
NAME           TYPE           CLUSTER-IP      EXTERNAL-IP   PORT(S)        AGE
ext            ExternalName   <none>          example.com   <none>         1s
web            ClusterIP      10.96.253.141   <none>        80/TCP         19s
web-headless   ClusterIP      None            <none>        80/TCP         1s
web-lb         LoadBalancer   10.96.33.49     <pending>     80:30153/TCP   1s
web-np         NodePort       10.96.157.15    <none>        80:30080/TCP   1s
```

- `web-lb` hangs in `<pending>`: kind has no cloud controller that would give it an external address. It still got a node port (`30153`): a LoadBalancer is built on top of a NodePort.
- A NodePort is open on the node address. A kind node is a Docker container, so the request is made from inside it:

```bash
NODE_IP=$(kubectl get node learn-control-plane -o jsonpath='{.status.addresses[?(@.type=="InternalIP")].address}')
echo $NODE_IP
sleep 2                                                  # let kube-proxy write the rules
docker exec learn-control-plane curl -s -m 3 http://$NODE_IP:30080
kubectl -n learn-06 create service nodeport bad --tcp=80:80 --node-port=40000   # outside the range
```

```text
172.18.0.2
hello from web-57bb85d94-x58p7
error: failed to create NodePort service: Service "bad" is invalid: spec.ports[0].nodePort: Invalid value: 40000: provided port is not in the valid range. The range of valid ports is 30000-32767
```

A headless Service returns pod addresses in DNS, ExternalName returns a CNAME to an external name:

```bash
kubectl -n learn-06 exec client -- nslookup web-headless.learn-06.svc.cluster.local
kubectl -n learn-06 exec client -- nslookup ext.learn-06.svc.cluster.local | head -6
```

```text
Name:	web-headless.learn-06.svc.cluster.local
Address: 10.244.0.73
Name:	web-headless.learn-06.svc.cluster.local
Address: 10.244.0.75
Name:	web-headless.learn-06.svc.cluster.local
Address: 10.244.0.74

Server:		10.96.0.10
Address:	10.96.0.10:53

ext.learn-06.svc.cluster.local	canonical name = example.com
Name:	example.com
Address: 104.20.23.154
```

## Part 6. Service environment variables

kubelet writes into a pod variables for the Services that already existed when the pod was created:

```bash
kubectl -n learn-06 run client2 --image=alpine:3.22 -- sleep 3600      # created after Service web
kubectl -n learn-06 wait --for=condition=Ready pod/client2 --timeout=60s
kubectl -n learn-06 exec client -- env | grep -E "^WEB_SERVICE_HOST|^WEB_PORT="     # nothing
kubectl -n learn-06 exec client2 -- env | grep -E "^WEB_SERVICE_HOST|^WEB_PORT="
```

```text
pod/client2 created
pod/client2 condition met
WEB_PORT=tcp://10.96.253.141:80
WEB_SERVICE_HOST=10.96.253.141
```

**Check:** `client` (created before the Service) has no variables, `client2` has them. That is why it is better to find a Service by DNS.

## Part 7. Two breakages, one error

A typo in `selector` and a wrong `targetPort`:

```bash
cat > broken.yaml <<'EOF'
apiVersion: v1
kind: Service
metadata: {name: web-typo}
spec:
  selector: {app: wbe}
  ports: [{port: 80, targetPort: 80}]
---
apiVersion: v1
kind: Service
metadata: {name: web-badport}
spec:
  selector: {app: web}
  ports: [{port: 80, targetPort: 8081}]
EOF
kubectl -n learn-06 apply -f broken.yaml
sleep 2
kubectl -n learn-06 exec client -- wget -qO- -T 3 http://web-typo
kubectl -n learn-06 exec client -- wget -qO- -T 3 http://web-badport
```

```text
service/web-typo created
service/web-badport created
wget: can't connect to remote host (10.96.147.22): Connection refused
command terminated with exit code 1
wget: can't connect to remote host (10.96.146.159): Connection refused
command terminated with exit code 1
```

The endpoints tell them apart:

```bash
kubectl -n learn-06 get endpointslices -l kubernetes.io/service-name=web-typo -o custom-columns=NAME:.metadata.name,ENDPOINTS:.endpoints
kubectl -n learn-06 get endpointslices -l kubernetes.io/service-name=web-badport -o jsonpath='{.items[0].endpoints[0].addresses} port={.items[0].ports[0].port}{"\n"}'
kubectl -n learn-06 get pods -l app=web --show-labels | head -2                   # compare with selector
```

```text
NAME             ENDPOINTS
web-typo-jwx2g   <nil>
["10.244.0.73"] port=8081
NAME                  READY   STATUS    RESTARTS   AGE   LABELS
web-57bb85d94-654s5   1/1     Running   0          27s   app=web,pod-template-hash=57bb85d94
```

**Check:** empty endpoints mean the selector did not match the labels; an address with port 8081 means the container listens on another port.

## Part 8. A pod that is not ready gets no traffic

Add a readiness probe on a path that does not exist: new pods will never become `Ready`.

```bash
kubectl -n learn-06 patch deploy web --type=json -p '[{"op":"add","path":"/spec/template/spec/containers/0/readinessProbe","value":{"httpGet":{"path":"/ready","port":80},"periodSeconds":2}}]'
sleep 20
kubectl -n learn-06 get pods -l app=web
kubectl -n learn-06 get endpointslices -l kubernetes.io/service-name=web -o custom-columns='NAME:.metadata.name,READY:.endpoints[*].conditions.ready'
kubectl -n learn-06 exec client -- wget -qO- -T 3 http://web       # answered by an old ready pod
```

```text
deployment.apps/web patched
NAME                   READY   STATUS    RESTARTS   AGE
web-57bb85d94-654s5    1/1     Running   0          47s
web-57bb85d94-x57k5    1/1     Running   0          47s
web-57bb85d94-x58p7    1/1     Running   0          47s
web-74556b7c68-k6x6n   0/1     Running   0          20s
NAME        READY
web-2ngwf   true,true,true,false
hello from web-57bb85d94-x57k5
```

**Check:** the new pod is in the EndpointSlice, but with `ready=false`, and kube-proxy sends it no traffic. The update is stuck, the old pods keep serving requests. Bring back the previous template:

```bash
kubectl -n learn-06 rollout undo deploy/web
kubectl -n learn-06 rollout status deploy/web --timeout=90s
```

## Part 9. Under the hood: kube-proxy rules

A ClusterIP is not an interface address but iptables rules on the node (kube-proxy in `iptables` mode):

```bash
IP=$(kubectl -n learn-06 get svc web -o jsonpath='{.spec.clusterIP}')
docker exec learn-control-plane sh -c "iptables-save -t nat | grep 'learn-06/web:http' | grep -v -- '-j KUBE-MARK'"
```

```text
-A KUBE-SEP-AYWLMC3ERAXL5WMJ -p tcp -m comment --comment "learn-06/web:http" -m tcp -j DNAT --to-destination 10.244.0.74:80
-A KUBE-SEP-JF6MGUOA6YVGDK76 -p tcp -m comment --comment "learn-06/web:http" -m tcp -j DNAT --to-destination 10.244.0.73:80
-A KUBE-SEP-MF3TESZTSXGOXUZM -p tcp -m comment --comment "learn-06/web:http" -m tcp -j DNAT --to-destination 10.244.0.75:80
-A KUBE-SERVICES -d 10.96.253.141/32 -p tcp -m comment --comment "learn-06/web:http cluster IP" -m tcp --dport 80 -j KUBE-SVC-LLGEISXCDCZSME5V
-A KUBE-SVC-LLGEISXCDCZSME5V -m comment --comment "learn-06/web:http -> 10.244.0.73:80" -m statistic --mode random --probability 0.33333333349 -j KUBE-SEP-JF6MGUOA6YVGDK76
-A KUBE-SVC-LLGEISXCDCZSME5V -m comment --comment "learn-06/web:http -> 10.244.0.74:80" -m statistic --mode random --probability 0.50000000000 -j KUBE-SEP-AYWLMC3ERAXL5WMJ
-A KUBE-SVC-LLGEISXCDCZSME5V -m comment --comment "learn-06/web:http -> 10.244.0.75:80" -j KUBE-SEP-MF3TESZTSXGOXUZM
```

The probabilities 1/3, then 1/2 of the rest and a last rule without a condition give each pod a third of the requests. There are rules only for TCP port 80, so ping to a ClusterIP gets no answer:

```bash
kubectl -n learn-06 exec client -- ping -c 1 -W 2 $IP
```

```text
PING 10.96.253.141 (10.96.253.141): 56 data bytes

--- 10.96.253.141 ping statistics ---
1 packets transmitted, 0 packets received, 100% packet loss
command terminated with exit code 1
```

## Part 10. A Service from another namespace

```bash
kubectl create namespace learn-06b
kubectl -n learn-06b run other --image=alpine:3.22 -- sleep 3600
kubectl -n learn-06b wait --for=condition=Ready pod/other --timeout=60s
kubectl -n learn-06b exec other -- wget -qO- -T 3 http://web               # short name: not found
kubectl -n learn-06b exec other -- wget -qO- -T 3 http://web.learn-06      # name.namespace
MSYS_NO_PATHCONV=1 kubectl -n learn-06b exec other -- head -1 /etc/resolv.conf
```

```text
namespace/learn-06b created
pod/other created
pod/other condition met
wget: bad address 'web'
command terminated with exit code 1
hello from web-57bb85d94-x57k5
search learn-06b.svc.cluster.local svc.cluster.local cluster.local
```

**Check:** the first domain in `search` is the pod's own namespace, so a short name is looked up only there.

## Cleaning up

```bash
kubectl delete namespace learn-06 learn-06b     # Services, Deployment and pods of the module
cd ~ && rm -rf /tmp/k8s06
kubectl get namespace learn-06 learn-06b        # expect: NotFound
```

```text
namespace "learn-06" deleted
namespace "learn-06b" deleted
Error from server (NotFound): namespaces "learn-06" not found
Error from server (NotFound): namespaces "learn-06b" not found
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [Deployment](../05-deployments/practice.en.md)
