# Task 06: each problem is shown on the original manifest and checked on the fixed one.
load helpers

TASK=shop-ingress-networkpolicy

@test "both manifests are valid for the Kubernetes schemas: the problems are not syntax errors" {
  schema_valid original $TASK
  schema_valid fixed $TASK
}

@test "original: a backend port that the Service does not expose; fixed: every backend port exists" {
  check original $TASK "not all(p['backend']['service']['port']['number'] in [sp['port'] for s in all_of('Service') if s['metadata']['name'] == p['backend']['service']['name'] for sp in s['spec']['ports']] for r in one('Ingress')['spec']['rules'] for p in r['http']['paths'])"
  check fixed $TASK "all(p['backend']['service']['port']['number'] in [sp['port'] for s in all_of('Service') if s['metadata']['name'] == p['backend']['service']['name'] for sp in s['spec']['ports']] for r in one('Ingress')['spec']['rules'] for p in r['http']['paths'])"
}

@test "original: the certificate host differs from the rule host; fixed: it covers the host" {
  check original $TASK "not {r['host'] for r in one('Ingress')['spec']['rules']} <= {h for t in one('Ingress')['spec']['tls'] for h in t['hosts']}"
  check fixed $TASK "{r['host'] for r in one('Ingress')['spec']['rules']} <= {h for t in one('Ingress')['spec']['tls'] for h in t['hosts']}"
}

@test "original: no ingress class; fixed: nginx" {
  check original $TASK "'ingressClassName' not in one('Ingress')['spec']"
  check fixed $TASK "one('Ingress')['spec']['ingressClassName'] == 'nginx'"
}

@test "original: any pod may call the API; fixed: only shop-web" {
  check original $TASK "one('NetworkPolicy')['spec']['ingress'][0]['from'] == [{'podSelector': {}}]"
  check fixed $TASK "one('NetworkPolicy')['spec']['ingress'][0]['from'] == [{'podSelector': {'matchLabels': {'app': 'shop-web'}}}]"
}

@test "original: egress without DNS; fixed: DNS on port 53 over UDP and TCP" {
  check original $TASK "not any(p['port'] == 53 for rule in one('NetworkPolicy')['spec']['egress'] for p in rule['ports'])"
  check fixed $TASK "{(p['protocol'], p['port']) for rule in one('NetworkPolicy')['spec']['egress'] for p in rule['ports']} >= {('UDP', 53), ('TCP', 53), ('TCP', 5432)}"
}
