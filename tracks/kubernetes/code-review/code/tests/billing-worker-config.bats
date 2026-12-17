# Task 04: each problem is shown on the original manifest and checked on the fixed one.
load helpers

TASK=billing-worker-config

@test "both manifests are valid for the Kubernetes schemas: the problems are not syntax errors" {
  schema_valid original $TASK
  schema_valid fixed $TASK
}

@test "original: a Secret with a plaintext password is in the repository; fixed: no Secret" {
  check original $TASK "one('Secret')['stringData']['password'] != ''"
  check fixed $TASK "not all_of('Secret')"
}

@test "original: the ConfigMap key is misspelled; fixed: every referenced key exists" {
  check original $TASK "not all(e['valueFrom']['configMapKeyRef']['key'] in one('ConfigMap')['data'] for e in container(one('Deployment'))['env'] if 'configMapKeyRef' in e.get('valueFrom', {}))"
  check fixed $TASK "all(e['valueFrom']['configMapKeyRef']['key'] in one('ConfigMap')['data'] for e in container(one('Deployment'))['env'] if 'configMapKeyRef' in e.get('valueFrom', {}))"
}

@test "original: the password is an environment variable; fixed: a mounted file" {
  check original $TASK "any('secretKeyRef' in e.get('valueFrom', {}) for e in container(one('Deployment'))['env'])"
  check fixed $TASK "not any('secretKeyRef' in e.get('valueFrom', {}) for e in container(one('Deployment'))['env'])"
  check fixed $TASK "container(one('Deployment'))['volumeMounts'][0]['mountPath'] == '/etc/billing/secret' and container(one('Deployment'))['volumeMounts'][0]['readOnly']"
}

@test "original: no secret volume; fixed: files are readable only by the owner (0400)" {
  check original $TASK "'volumes' not in pod_spec(one('Deployment'))"
  check fixed $TASK "pod_spec(one('Deployment'))['volumes'][0]['secret']['defaultMode'] == 0o400"
}
