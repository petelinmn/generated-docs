# Task 03: each problem is shown on the original manifest and checked on the fixed one.
load helpers

TASK=orders-api-rollout

@test "both manifests are valid for the Kubernetes schemas" {
  schema_valid original $TASK
  schema_valid fixed $TASK
}

@test "original: the HPA scales by CPU utilization but the pods request no CPU" {
  check original $TASK "one('HorizontalPodAutoscaler')['spec']['metrics'][0]['resource']['target']['type'] == 'Utilization'"
  check original $TASK "'resources' not in container(one('Deployment'))"
}

@test "fixed: the CPU request exists, so the utilization can be computed" {
  check fixed $TASK "'cpu' in container(one('Deployment'))['resources']['requests']"
}

@test "original: the manifest fixes replicas that the HPA owns" {
  check original $TASK "one('Deployment')['spec']['replicas'] == 3"
}

@test "fixed: no replicas field in the Deployment" {
  check fixed $TASK "'replicas' not in one('Deployment')['spec']"
}

@test "original: the PDB equals the replicas: no pod may ever be evicted" {
  check original $TASK "one('PodDisruptionBudget')['spec']['minAvailable'] >= one('HorizontalPodAutoscaler')['spec']['minReplicas']"
}

@test "fixed: the PDB leaves room to drain a node and keeps two pods" {
  check fixed $TASK "one('PodDisruptionBudget')['spec']['minAvailable'] == 2 < one('HorizontalPodAutoscaler')['spec']['minReplicas']"
}

@test "original: an update may stop every pod at once" {
  check original $TASK "one('Deployment')['spec']['strategy']['rollingUpdate'] == {'maxUnavailable': '100%', 'maxSurge': 0}"
}

@test "fixed: an update first starts a new pod and removes none before it is ready" {
  check fixed $TASK "one('Deployment')['spec']['strategy']['rollingUpdate'] == {'maxUnavailable': 0, 'maxSurge': 1}"
}

@test "original: liveness checks the same endpoint as readiness and fails after one miss" {
  check original $TASK "container(one('Deployment'))['livenessProbe']['httpGet']['path'] == container(one('Deployment'))['readinessProbe']['httpGet']['path']"
  check original $TASK "container(one('Deployment'))['livenessProbe']['failureThreshold'] == 1"
}

@test "fixed: liveness checks only the process and tolerates short failures" {
  check fixed $TASK "container(one('Deployment'))['livenessProbe']['httpGet']['path'] != container(one('Deployment'))['readinessProbe']['httpGet']['path']"
  check fixed $TASK "container(one('Deployment'))['livenessProbe']['failureThreshold'] >= 3"
}
