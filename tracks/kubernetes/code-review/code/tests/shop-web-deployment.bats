# Task 01: each problem is shown on the original manifest and checked on the fixed one.
load helpers

TASK=shop-web-deployment

@test "both manifests are valid for the Kubernetes schemas: the problems are not syntax errors" {
  schema_valid original $TASK
  schema_valid fixed $TASK
}

@test "original: the Service selects pods that do not exist" {
  check original $TASK "not set(one('Service')['spec']['selector'].items()) <= set(one('Deployment')['spec']['template']['metadata']['labels'].items())"
}

@test "fixed: the Service selector matches the pod labels" {
  check fixed $TASK "set(one('Service')['spec']['selector'].items()) <= set(one('Deployment')['spec']['template']['metadata']['labels'].items())"
}

@test "original: the image is latest; fixed: a version" {
  check original $TASK "container(one('Deployment'))['image'].endswith(':latest')"
  check fixed $TASK "container(one('Deployment'))['image'].rsplit(':', 1)[1] == '1.8.2'"
}

@test "original: no resources; fixed: requests and a memory limit" {
  check original $TASK "'resources' not in container(one('Deployment'))"
  check fixed $TASK "set(container(one('Deployment'))['resources']['requests']) == {'cpu', 'memory'}"
  check fixed $TASK "'memory' in container(one('Deployment'))['resources']['limits']"
}

@test "original: no probes; fixed: different readiness and liveness checks" {
  check original $TASK "'readinessProbe' not in container(one('Deployment')) and 'livenessProbe' not in container(one('Deployment'))"
  check fixed $TASK "'readinessProbe' in container(one('Deployment')) and 'livenessProbe' in container(one('Deployment'))"
}

@test "original: no security context; fixed: non-root, no escalation, read-only root, no capabilities" {
  check original $TASK "'securityContext' not in container(one('Deployment'))"
  check fixed $TASK "container(one('Deployment'))['securityContext'] == {'runAsNonRoot': True, 'allowPrivilegeEscalation': False, 'readOnlyRootFilesystem': True, 'capabilities': {'drop': ['ALL']}}"
}
