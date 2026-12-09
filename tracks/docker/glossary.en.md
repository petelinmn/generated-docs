---
title: "Glossary: Docker"
lang: en
track: docker
kind: track
doc: glossary
slug: docker
tags: [docker, glossary]
versions: "Docker Engine 29.6, Docker Compose 5.3, Docker Desktop (Windows, WSL2)"
status: draft
updated: 2026-12-09
---

# Glossary: Docker

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Container

<!-- match: container, containers -->

An isolated process of the host with its own file system, network and process list. It shares the host's kernel. [More](modules/01-containers-and-docker/basics.en.md)

## Image

<!-- match: image, images -->

An immutable template of a container: file system layers plus startup metadata. [More](modules/02-images-and-registries/basics.en.md)

## Docker daemon

<!-- match: daemon, dockerd -->

The background service `dockerd` that manages images, containers, networks and volumes; the `docker` CLI sends it API requests. [More](modules/12-internals/basics.en.md)

## Layer

<!-- match: layer, layers -->

A set of file system changes. An image is a stack of layers, and identical layers are stored once. [More](modules/02-images-and-registries/basics.en.md)

## Registry

<!-- match: registry, registries -->

A service that stores images and serves them for download: Docker Hub, GHCR and others. [More](modules/02-images-and-registries/basics.en.md)

## Tag

<!-- match: tag, tags -->

A readable name of an image version (`nginx:1.29`). A tag can be moved to another image. [More](modules/02-images-and-registries/basics.en.md)

## Digest

<!-- match: digest, digests -->

The `sha256:…` hash of an image manifest. Unlike a tag, it always points to the same content. [More](modules/02-images-and-registries/basics.en.md)

## Dockerfile

<!-- match: Dockerfile -->

The text recipe for building an image: a base image and the instructions on top of it. [More](modules/03-dockerfile/basics.en.md)

## Build context

<!-- match: build context -->

The files available to a build: `COPY` and `ADD` take them from there. Usually the folder given at the end of `docker build`. [More](modules/03-dockerfile/basics.en.md)

## .dockerignore

<!-- match: .dockerignore -->

A list of paths left out of the build context: it speeds up the build and keeps unwanted files out of the image. [More](modules/03-dockerfile/basics.en.md)

## Build cache

<!-- match: build cache -->

The results of earlier build steps. A step is reused while its instruction, its files and everything above it stay unchanged. [More](modules/03-dockerfile/basics.en.md)

## ENTRYPOINT

<!-- match: ENTRYPOINT -->

Sets the program the container runs. Arguments from `docker run` are appended to it. [More](modules/03-dockerfile/basics.en.md)

## CMD

<!-- match: CMD -->

The default command or arguments; the arguments of `docker run` replace them. [More](modules/03-dockerfile/basics.en.md)

## PID 1

<!-- match: PID 1, PID1 -->

The first process of a container. It receives `SIGTERM` on stop and has to handle signals and child processes itself. [More](modules/03-dockerfile/basics.en.md)

## SIGTERM and SIGKILL

<!-- match: SIGTERM, SIGKILL -->

`docker stop` sends `SIGTERM`, and if the process has not exited within the timeout (10 seconds by default), `SIGKILL`. [More](modules/03-dockerfile/basics.en.md)

## Volume

<!-- match: volume, volumes -->

Storage managed by Docker that lives independently of any container. [More](modules/04-volumes-and-data/basics.en.md)

## Bind mount

<!-- match: bind mount, bind mounts, bind-монтирование -->

Mounting a particular folder or file of the host into a container. [More](modules/04-volumes-and-data/basics.en.md)

## tmpfs

<!-- match: tmpfs -->

A directory in memory: nothing is written to disk, and it disappears when the container stops. [More](modules/04-volumes-and-data/basics.en.md)

## Bridge network

<!-- match: bridge, bridge network -->

A virtual network on the host, the default mode. In user-defined bridge networks containers find each other by name. [More](modules/05-networking/basics.en.md)

## Port publishing

<!-- match: port publishing, published port, published ports, `-p` -->

Forwarding a host port into a container (`-p 8080:80`). Without an address the port is open on all host interfaces. [More](modules/05-networking/basics.en.md)

## EXPOSE

<!-- match: EXPOSE -->

Documents the port the application listens on. By itself it opens nothing to the outside. [More](modules/05-networking/basics.en.md)

## Docker Compose

<!-- match: Docker Compose, Compose -->

A tool that starts several related containers with one command from a `compose.yaml` file. [More](modules/06-compose/basics.en.md)

## Compose service

<!-- match: service, services -->
<!-- in: modules/06-compose, modules/09-compose-in-practice -->

The description of a container in `compose.yaml`: image, ports, volumes, environment. One service may run several containers. [More](modules/06-compose/basics.en.md)

## depends_on

<!-- match: depends_on -->

The start order of services. Only the `service_healthy` condition makes Compose wait until the dependency is ready. [More](modules/09-compose-in-practice/basics.en.md)

## Compose profile

<!-- match: profile, profiles -->
<!-- in: modules/09-compose-in-practice -->

A label that makes some services start only on request (`--profile`). [More](modules/09-compose-in-practice/basics.en.md)

## Healthcheck

<!-- match: healthcheck, HEALTHCHECK, healthchecks -->

A command Docker runs periodically to check that the application works. Docker itself does not restart a container for being `unhealthy`. [More](modules/09-compose-in-practice/basics.en.md)

## Restart policy

<!-- match: restart policy, restart policies, `--restart` -->

The rule for restarting a stopped container: `no`, `on-failure`, `always`, `unless-stopped`. [More](modules/10-runtime-configuration/basics.en.md)

## Logging driver

<!-- match: logging driver, log driver, json-file -->

Decides where Docker puts container output; by default, `json-file` files. [More](modules/10-runtime-configuration/basics.en.md)

## ulimit

<!-- match: ulimit, ulimits -->

Linux per-process limits, such as the number of open files. [More](modules/10-runtime-configuration/basics.en.md)

## BuildKit

<!-- match: BuildKit -->

Docker's modern builder: parallel stages, cache and secret mounts. [More](modules/07-multi-stage-and-buildkit/basics.en.md)

## buildx

<!-- match: buildx -->

The CLI plugin for advanced BuildKit features: separate builders and multi-platform images. [More](modules/15-multi-platform-and-supply-chain/basics.en.md)

## Multi-stage build

<!-- match: multi-stage -->

Several `FROM` lines in one Dockerfile: build in a large image and copy only the result into the final one. [More](modules/07-multi-stage-and-buildkit/basics.en.md)

## Cache mount

<!-- match: cache mount, cache mounts, `--mount=type=cache` -->

A cache directory (packages, for instance) that persists between builds and stays out of the image. [More](modules/07-multi-stage-and-buildkit/basics.en.md)

## Build secret

<!-- match: build secret, build secrets, `--mount=type=secret` -->

A password or token available only during a `RUN` step and not left in any layer. [More](modules/07-multi-stage-and-buildkit/basics.en.md)

## scratch

<!-- match: `scratch`, FROM scratch -->

The empty base: the image contains only what you copy into it. [More](modules/07-multi-stage-and-buildkit/basics.en.md)

## Distroless

<!-- match: distroless -->

Images with only the application and its libraries, without a shell or a package manager. [More](modules/08-image-optimization-and-security/basics.en.md)

## Alpine

<!-- match: Alpine -->

A small Linux distribution built on musl instead of glibc, often used as a base image. [More](modules/08-image-optimization-and-security/basics.en.md)

## Non-root

<!-- match: non-root, `=USER` -->

Running the container process as a user other than root, so that a compromised application gets less power. [More](modules/08-image-optimization-and-security/basics.en.md)

## Capabilities

<!-- match: capabilities, capability, `--cap-drop`, `--cap-add` -->

Pieces of Linux root privileges that can be granted and dropped individually. [More](modules/13-security-deep-dive/basics.en.md)

## seccomp

<!-- match: seccomp -->

A filter of kernel system calls. By default Docker applies a profile that blocks dangerous ones. [More](modules/13-security-deep-dive/basics.en.md)

## no-new-privileges

<!-- match: no-new-privileges -->

Forbids processes to gain new privileges, for example through setuid programs. [More](modules/13-security-deep-dive/basics.en.md)

## Docker socket

<!-- match: docker.sock, Docker socket, `/var/run/docker.sock` -->

The entry to the daemon API. Access to it is effectively root on the host. [More](modules/13-security-deep-dive/basics.en.md)

## Rootless

<!-- match: rootless -->

A mode in which the daemon and the containers run as an ordinary user. [More](modules/13-security-deep-dive/basics.en.md)

## Namespaces

<!-- match: namespaces, namespace -->

A Linux kernel mechanism that gives a process its own view of the system: processes, network, mounts, users. [More](modules/12-internals/basics.en.md)

## cgroups

<!-- match: cgroups, cgroup -->

A Linux kernel mechanism that limits and accounts CPU, memory and other resources of a group of processes. [More](modules/12-internals/basics.en.md)

## OverlayFS

<!-- match: OverlayFS, overlay2 -->

A file system that merges the image layers and the container's writable layer into one tree. [More](modules/12-internals/basics.en.md)

## Copy-on-write

<!-- match: copy-on-write -->

A file from a lower layer is copied into the container layer only when it is first changed. [More](modules/12-internals/basics.en.md)

## containerd

<!-- match: containerd -->

The service that manages container lifecycles and images on behalf of `dockerd`. [More](modules/12-internals/basics.en.md)

## runc

<!-- match: runc -->

The low-level program that sets up namespaces and cgroups and starts the container process according to the OCI specification. [More](modules/12-internals/basics.en.md)

## OCI

<!-- match: OCI -->

Open Container Initiative: open standards for image format, runtime and distribution. [More](modules/12-internals/basics.en.md)

## OOM

<!-- match: OOM, OOMKilled -->

Out of memory: the kernel kills a process, for example when a container exceeds its limit. [More](modules/14-troubleshooting/basics.en.md)

## Exit code 137

<!-- match: `137`, exit code 137, code 137 -->

128 + 9: the process was killed with `SIGKILL`, for lack of memory or by a forced stop. [More](modules/14-troubleshooting/basics.en.md)

## Multi-platform image

<!-- match: multi-platform -->

One tag backed by images for different architectures, such as `linux/amd64` and `linux/arm64`. [More](modules/15-multi-platform-and-supply-chain/basics.en.md)

## QEMU

<!-- match: QEMU -->

A CPU emulator: it lets you build for a foreign architecture, noticeably more slowly. [More](modules/15-multi-platform-and-supply-chain/basics.en.md)

## SBOM

<!-- match: SBOM -->

Software Bill of Materials: the list of components and their versions inside an image. [More](modules/15-multi-platform-and-supply-chain/basics.en.md)

## Attestation and provenance

<!-- match: attestation, attestations, provenance -->

Metadata attached to an image about what it was built from, with what and how. [More](modules/15-multi-platform-and-supply-chain/basics.en.md)

## hadolint

<!-- match: hadolint -->

A Dockerfile linter: it finds risky and wasteful constructs. [More](tools/hadolint/basics.en.md)

## dive

<!-- match: `dive` -->

A utility for browsing the contents of image layers and finding wasted space. [More](tools/dive/basics.en.md)
