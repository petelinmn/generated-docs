# Example: a HEALTHCHECK that always fails — Docker notices, Kubernetes does not.
#
# Module: kubernetes/01-containers (expert)
# Build:  docker build -t hc:1.0 06-healthcheck-ignored
# Run:    docker run -d --name hc hc:1.0; sleep 8
#         docker inspect hc --format '{{.State.Health.Status}}'   ->  unhealthy
#         kind load docker-image hc:1.0 --name learn
#         kubectl -n learn-01 apply -f 06-healthcheck-ignored/pod.yaml   ->  1/1 Running
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22
# kubelet never reads HEALTHCHECK from the image: health in Kubernetes = probes in the manifest.
HEALTHCHECK --interval=2s --timeout=1s --retries=1 CMD false
CMD ["sleep", "300"]
