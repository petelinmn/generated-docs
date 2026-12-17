# Task 02: each problem is shown on the original manifest and checked on the fixed one.
load helpers

TASK=nightly-cleanup-cronjob

@test "both manifests are valid for the Kubernetes schemas" {
  schema_valid original $TASK
  schema_valid fixed $TASK
}

@test "original: the service account is a cluster administrator" {
  check original $TASK "one('ClusterRoleBinding')['roleRef']['name'] == 'cluster-admin'"
  check original $TASK "can('shop', 'cleaner', 'delete', 'secrets', 'kube-system')"
  check original $TASK "can('shop', 'cleaner', 'get', 'nodes', 'default')"
}

@test "fixed: only list and delete of pods, only in shop" {
  check fixed $TASK "can('shop', 'cleaner', 'delete', 'pods', 'shop') and can('shop', 'cleaner', 'list', 'pods', 'shop')"
  check fixed $TASK "not can('shop', 'cleaner', 'delete', 'pods', 'kube-system')"
  check fixed $TASK "not can('shop', 'cleaner', 'delete', 'secrets', 'shop')"
  check fixed $TASK "not can('shop', 'cleaner', 'get', 'pods', 'shop')"
  check fixed $TASK "not all_of('ClusterRoleBinding')"
}

@test "original: the time zone is not set, so the cluster controller decides" {
  check original $TASK "'timeZone' not in one('CronJob')['spec']"
}

@test "fixed: the schedule is in Moscow time" {
  check fixed $TASK "one('CronJob')['spec']['timeZone'] == 'Europe/Moscow'"
}

@test "original: runs may overlap (the default is Allow)" {
  check original $TASK "one('CronJob')['spec'].get('concurrencyPolicy', 'Allow') == 'Allow'"
}

@test "fixed: overlapping runs are forbidden" {
  check fixed $TASK "one('CronJob')['spec']['concurrencyPolicy'] == 'Forbid'"
}

@test "original: a hung run has no deadline; fixed: ten minutes" {
  check original $TASK "'activeDeadlineSeconds' not in one('CronJob')['spec']['jobTemplate']['spec']"
  check fixed $TASK "one('CronJob')['spec']['jobTemplate']['spec']['activeDeadlineSeconds'] == 600"
}

@test "original: the image is latest; fixed: a version" {
  check original $TASK "container(one('CronJob'))['image'].endswith(':latest')"
  check fixed $TASK "container(one('CronJob'))['image'].rsplit(':', 1)[1] == '1.34.1'"
}
