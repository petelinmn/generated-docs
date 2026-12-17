"""Evaluates a Python expression over a GitHub Actions workflow; exit code 1 when it is false."""
import sys

import yaml


def load(path):
    with open(path, encoding="utf-8") as stream:
        workflow = yaml.safe_load(stream)
    if True in workflow:  # YAML 1.1 reads the key `on` as the boolean true
        workflow["on"] = workflow.pop(True)
    return workflow


def main(path, expression):
    wf = load(path)

    def job(name):
        return wf["jobs"][name]

    def steps(name=None):
        names = [name] if name else list(wf["jobs"])
        return [step for n in names for step in wf["jobs"][n].get("steps", [])]

    def uses(name=None):
        return [step["uses"] for step in steps(name) if "uses" in step]

    def runs(name=None):
        return [step["run"] for step in steps(name) if "run" in step]

    env = dict(wf=wf, job=job, steps=steps, uses=uses, runs=runs)
    if not eval(expression, env):
        print("FALSE:", expression, file=sys.stderr)
        sys.exit(1)


main(sys.argv[1], sys.argv[2])
