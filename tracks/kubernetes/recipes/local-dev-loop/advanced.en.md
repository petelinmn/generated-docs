---
title: "Development loop: advanced theory"
lang: en
track: kubernetes
kind: recipe
doc: advanced
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2026-12-07
---

# Development loop: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Access from the developer's machine

```console
$ (kubectl -n learn-rdev port-forward svc/web 18161:80 > pf.log 2>&1 & echo $! > pf.pid); sleep 4; curl -s localhost:18161; kill $(cat pf.pid) 2>/dev/null; true
v3
```

`port-forward` keeps a tunnel to one pod; after pods are restarted it has to be started again.

## Copying files without a rebuild

`kubectl cp` puts a file into a running container, but the process does not reread the code by itself:

```console
$ sleep 40
$ POD=$(kubectl -n learn-rdev get pod -l app=web -o jsonpath='{.items[0].metadata.name}'); sed 's/"v3"/"v4"/' app.py > patched.py; kubectl -n learn-rdev cp patched.py $POD:/tmp/app.py && echo copied
copied
$ kubectl -n learn-rdev exec deploy/web -- grep VERSION /tmp/app.py | head -1
VERSION = "v4"
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v3
```

The `sleep 40` pause lets the pod of the previous version finish so both commands hit the same pod. The file is in the container but the answer did not change. For syncing to make sense the application needs code reload (as in the [Docker recipe](../../../docker/recipes/hot-reload-dev/overview.en.md)), and the changes vanish when the pod is recreated. `kubectl cp` needs `tar` in the image.

## Skaffold and Tilt

Both watch files, build the image, load it into the local cluster and update manifests; they can sync files without a rebuild and forward ports. A minimal Skaffold configuration:

```yaml
apiVersion: skaffold/v4beta11
kind: Config
build:
  artifacts:
    - image: learn/dev-web
manifests:
  rawYaml:
    - k8s.yaml
```

The `skaffold dev` command runs the loop and on exit deletes the created resources.

> ⚠️ Check: Skaffold and Tilt are not installed and were not run; the configuration and their behaviour come from the documentation.

## Common mistakes

- **The `latest` tag:** its default is `imagePullPolicy: Always`, so the cluster goes to a registry.
- **Forgetting `kind load`:** `ImagePullBackOff` or `ErrImagePull`.
- **The same tag** and expecting an update.
- **Accumulating images on the node:** remove old ones periodically.
- **Running the loop in someone else's context:** pin `--context` in the script.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [21 · Troubleshooting](../../modules/21-troubleshooting/overview.en.md)

## Sources

- [Kubernetes: port-forward](https://kubernetes.io/docs/tasks/access-application-cluster/port-forward-access-application-cluster/)
- [Skaffold: Getting started](https://skaffold.dev/docs/quickstart/)
- [Tilt: Tutorial](https://docs.tilt.dev/tutorial/index.html)
