# Task 03: each problem is shown on the original workflow and checked on the fixed one.
load helpers

TASK=release-image-workflow
WF=release.yml

@test "both workflows are valid for actionlint: the problems are not syntax errors" {
  lint original $TASK $WF
  [ "$status" -eq 0 ]
  lint fixed $TASK $WF
  [ "$status" -eq 0 ]
}

@test "original: the workflow starts only on tags but the job runs only on the main branch" {
  check original $TASK $WF "list(wf['on']['push']) == ['tags']"
  check original $TASK $WF "job('publish')['if'] == \"github.ref == 'refs/heads/main'\""
}

@test "fixed: the publish job has no branch condition" {
  check fixed $TASK $WF "'if' not in job('publish')"
}

@test "original: publish does not wait for the tests" {
  check original $TASK $WF "'needs' not in job('publish')"
}

@test "fixed: publish needs the tests" {
  check fixed $TASK $WF "job('publish')['needs'] == 'test'"
}

@test "original: the next tag cancels a publication that is in progress" {
  check original $TASK $WF "wf['concurrency'] == {'group': 'release', 'cancel-in-progress': True}"
}

@test "fixed: publications queue and never cancel each other" {
  check fixed $TASK $WF "wf['concurrency']['cancel-in-progress'] is False and 'ref_name' in wf['concurrency']['group']"
}

@test "original: the cache key does not depend on any file" {
  check original $TASK $WF "'hashFiles' not in [s for s in steps('publish') if s.get('uses', '').startswith('actions/cache')][0]['with']['key']"
}

@test "fixed: the cache key includes a hash of the dependencies and the build file" {
  check fixed $TASK $WF "'hashFiles' in [s for s in steps('publish') if s.get('uses', '').startswith('actions/cache')][0]['with']['key']"
}

@test "original: the registry token is a part of the shell script" {
  check original $TASK $WF "any('secrets.REGISTRY_TOKEN' in r for r in runs('publish'))"
}

@test "fixed: the registry token is passed through an environment variable of one step" {
  check fixed $TASK $WF "not any('secrets.' in r for r in runs())"
  check fixed $TASK $WF "[s['run'] for s in steps('publish') if 'REGISTRY_TOKEN' in s.get('env', {})] == ['echo \"\$REGISTRY_TOKEN\" | docker login ghcr.io -u bot --password-stdin']"
}

@test "original: the test job also gets write access to contents and packages" {
  check original $TASK $WF "wf['permissions'] == {'contents': 'write', 'packages': 'write'} and 'permissions' not in job('test')"
}

@test "fixed: read by default, packages write only for publishing" {
  check fixed $TASK $WF "wf['permissions'] == {'contents': 'read'} and 'permissions' not in job('test')"
  check fixed $TASK $WF "job('publish')['permissions'] == {'contents': 'read', 'packages': 'write'}"
}
