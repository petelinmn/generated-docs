"""Evaluates a Python expression over the documents of a manifest file; exit code 1 when it is false."""
import sys

import yaml


def load(path):
    with open(path, encoding="utf-8") as stream:
        return [doc for doc in yaml.safe_load_all(stream) if doc]


def pod_spec(doc):
    spec = doc["spec"]
    if doc["kind"] == "CronJob":
        return spec["jobTemplate"]["spec"]["template"]["spec"]
    return spec["template"]["spec"]


def main(path, expression):
    docs = load(path)

    def all_of(kind):
        return [d for d in docs if d.get("kind") == kind]

    def one(kind):
        found = all_of(kind)
        assert len(found) == 1, f"expected one {kind}, found {len(found)}"
        return found[0]

    def container(doc):
        return pod_spec(doc)["containers"][0]

    def can(namespace, account, verb, resource, where):
        """Does the service account get the verb on the resource in the namespace `where`? (core group only)"""
        for binding in all_of("RoleBinding") + all_of("ClusterRoleBinding"):
            if binding["kind"] == "RoleBinding" and binding["metadata"].get("namespace") != where:
                continue
            if not any(s["kind"] == "ServiceAccount" and s["name"] == account and s.get("namespace") == namespace
                       for s in binding.get("subjects", [])):
                continue
            ref = binding["roleRef"]
            if ref["name"] == "cluster-admin":
                return True
            roles = [r for r in all_of(ref["kind"]) if r["metadata"]["name"] == ref["name"]]
            for rule in (roles[0].get("rules", []) if roles else []):
                if ("*" in rule["verbs"] or verb in rule["verbs"]) and ("*" in rule["resources"] or resource in rule["resources"]):
                    return True
        return False

    env = dict(docs=docs, all_of=all_of, one=one, pod_spec=pod_spec, container=container, can=can)
    if not eval(expression, env):
        print("FALSE:", expression, file=sys.stderr)
        sys.exit(1)


main(sys.argv[1], sys.argv[2])
