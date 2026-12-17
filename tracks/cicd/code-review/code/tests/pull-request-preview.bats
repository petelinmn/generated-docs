# Task 02: each problem is shown on the original workflow and checked on the fixed one.
load helpers

TASK=pull-request-preview
WF=preview.yml

@test "original: actionlint reports the untrusted pull request title" {
  lint original $TASK $WF
  [ "$status" -ne 0 ]
  [[ "$output" == *"potentially untrusted"* ]]
  [[ "$output" == *"pull_request.title"* ]]
}

@test "fixed: actionlint is clean" {
  lint fixed $TASK $WF
  [ "$status" -eq 0 ]
}

@test "original: pull_request_target checks out and builds the code of the pull request" {
  check original $TASK $WF "'pull_request_target' in wf['on']"
  check original $TASK $WF "'github.event.pull_request.head.sha' in steps()[0]['with']['ref']"
  check original $TASK $WF "'npm ci && npm run build' in runs()"
}

@test "fixed: pull_request, same-repository branches only" {
  check fixed $TASK $WF "'pull_request' in wf['on'] and 'pull_request_target' not in wf['on']"
  check fixed $TASK $WF "job('preview')['if'] == 'github.event.pull_request.head.repo.full_name == github.repository'"
  check fixed $TASK $WF "'with' not in steps()[0]"
}

@test "original: the title is part of the shell script text" {
  check original $TASK $WF "any('github.event.pull_request.title' in r for r in runs())"
}

@test "fixed: the title reaches the script only through an environment variable" {
  check fixed $TASK $WF "not any('github.event' in r and 'title' in r for r in runs())"
  check fixed $TASK $WF "[s for s in steps() if 'PR_TITLE' in s.get('env', {})][0]['run'] == 'echo \"Preview for \$PR_TITLE\"'"
}

@test "original: the token has write access to everything" {
  check original $TASK $WF "wf['permissions'] == 'write-all'"
}

@test "fixed: the token only reads" {
  check fixed $TASK $WF "wf['permissions'] == {'contents': 'read'}"
}

@test "original: the secret is in the environment of every step, including npm ci" {
  check original $TASK $WF "'DEPLOY_TOKEN' in job('preview')['env']"
}

@test "fixed: only the publishing step sees the secret" {
  check fixed $TASK $WF "'env' not in job('preview')"
  check fixed $TASK $WF "[s['run'] for s in steps() if 'DEPLOY_TOKEN' in s.get('env', {})] == ['./scripts/deploy-preview.sh \"pr-\${{ github.event.number }}\"']"
}
