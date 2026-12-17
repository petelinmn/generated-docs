# Task 05: each problem is shown on the original manifest and checked on the fixed one.
load helpers

TASK=cache-store-statefulset

@test "both manifests are valid for the Kubernetes schemas: the problems are not syntax errors" {
  schema_valid original $TASK
  schema_valid fixed $TASK
}

@test "original: the Service is not headless; fixed: clusterIP is None" {
  check original $TASK "'clusterIP' not in one('Service')['spec']"
  check fixed $TASK "one('Service')['spec']['clusterIP'] == 'None'"
}

@test "original: serviceName points to a Service that does not exist; fixed: it matches" {
  check original $TASK "one('StatefulSet')['spec']['serviceName'] != one('Service')['metadata']['name']"
  check fixed $TASK "one('StatefulSet')['spec']['serviceName'] == one('Service')['metadata']['name']"
}

@test "original: the volume is ReadWriteMany; fixed: ReadWriteOnce" {
  check original $TASK "one('StatefulSet')['spec']['volumeClaimTemplates'][0]['spec']['accessModes'] == ['ReadWriteMany']"
  check fixed $TASK "one('StatefulSet')['spec']['volumeClaimTemplates'][0]['spec']['accessModes'] == ['ReadWriteOnce']"
}

@test "original: OnDelete updates; fixed: RollingUpdate" {
  check original $TASK "one('StatefulSet')['spec']['updateStrategy']['type'] == 'OnDelete'"
  check fixed $TASK "one('StatefulSet')['spec']['updateStrategy']['type'] == 'RollingUpdate'"
}

@test "original: no time to stop; fixed: a 30 second grace period" {
  check original $TASK "pod_spec(one('StatefulSet'))['terminationGracePeriodSeconds'] == 0"
  check fixed $TASK "pod_spec(one('StatefulSet'))['terminationGracePeriodSeconds'] == 30"
}

@test "the storage size and the mount path stay as required" {
  check original $TASK "one('StatefulSet')['spec']['volumeClaimTemplates'][0]['spec']['resources']['requests']['storage'] == '5Gi'"
  check fixed $TASK "container(one('StatefulSet'))['volumeMounts'][0]['mountPath'] == '/data'"
}
