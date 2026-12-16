# Example: a HEALTHCHECK that always fails — Docker notices, Kubernetes does not.
#
# Module: kubernetes/01-containers (expert)
# Folder: tracks/kubernetes/modules/01-containers/code/examples
#         (Git Bash: export MSYS_NO_PATHCONV=1)
# Build:  docker build -t hc:1.0 06-healthcheck-ignored
# Run:    docker run -d --name hc hc:1.0; sleep 8
#         docker inspect hc --format '{{.State.Health.Status}}'   ->  unhealthy
#         docker rm -f hc
# In Kubernetes: see pod.yaml next to this file.
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22
# kubelet never reads HEALTHCHECK from the image: health in Kubernetes = probes in the manifest.
HEALTHCHECK --interval=2s --timeout=1s --retries=1 CMD false
CMD ["sleep", "300"]
