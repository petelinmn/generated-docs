# Task 01: each problem is shown on the original workflow and checked on the fixed one.
load helpers

TASK=node-ci-workflow
WF=ci.yml

@test "both workflows are valid for actionlint: the problems are not syntax errors" {
  lint original $TASK $WF
  [ "$status" -eq 0 ]
  lint fixed $TASK $WF
  [ "$status" -eq 0 ]
}

@test "original: a failing test does not fail the job" {
  check original $TASK $WF "[s for s in steps() if s.get('run') == 'npm test'][0]['continue-on-error'] is True"
}

@test "fixed: the test step may fail the job" {
  check fixed $TASK $WF "'continue-on-error' not in [s for s in steps() if s.get('run') == 'npm test'][0]"
}

@test "original: the checkout is taken from a moving branch" {
  check original $TASK $WF "'actions/checkout@master' in uses()"
}

@test "fixed: every action is pinned to a full commit SHA" {
  check fixed $TASK $WF "uses() and all(__import__('re').fullmatch(r'[\w./-]+@[0-9a-f]{40}', u) for u in uses())"
}

@test "original: the token has the default (repository-wide) permissions" {
  check original $TASK $WF "'permissions' not in wf and 'permissions' not in job('test')"
}

@test "fixed: the token can only read the contents" {
  check fixed $TASK $WF "wf['permissions'] == {'contents': 'read'}"
}

@test "original: a pull request from the same repository runs the workflow twice" {
  check original $TASK $WF "wf['on'] == ['push', 'pull_request']"
}

@test "fixed: push only on main, pull requests on their own" {
  check fixed $TASK $WF "wf['on']['push'] == {'branches': ['main']} and 'pull_request' in wf['on']"
}

@test "original: npm install without a cache; fixed: npm ci with the setup-node cache" {
  check original $TASK $WF "'npm install' in runs() and 'npm ci' not in runs()"
  check original $TASK $WF "'cache' not in [s for s in steps() if s.get('uses', '').startswith('actions/setup-node')][0]['with']"
  check fixed $TASK $WF "'npm ci' in runs() and [s for s in steps() if s.get('uses', '').startswith('actions/setup-node')][0]['with']['cache'] == 'npm'"
}

@test "original: no timeout, so a hung step runs for six hours; fixed: fifteen minutes" {
  check original $TASK $WF "'timeout-minutes' not in job('test')"
  check fixed $TASK $WF "job('test')['timeout-minutes'] == 15"
}
