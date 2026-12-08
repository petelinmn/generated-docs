import json

from opensearchpy import OpenSearch, helpers

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}], timeout=60)


def _reset(method, path, body=None, params=None):
    try:
        return client.transport.perform_request(method, path, body=body, params=params)
    except Exception:
        return None  # nothing to remove, or the plugin is absent


# The code below erases the node, so refuse to touch anything but the lab one.
if client.info()["cluster_name"] != "learn-lab":
    raise SystemExit("This is not the lab node. Start it with: python labs/lab.py up opensearch")

# Every file starts from a clean node: settings, indexes, templates, pipelines, policies.
_settings = _reset("GET", "/_cluster/settings", params={"flat_settings": "true"})
_reset("PUT", "/_cluster/settings", body={
    scope: {name: None for name in values} for scope, values in _settings.items() if values
} or {"transient": {}})
for _name in _reset("GET", "/_data_stream") .get("data_streams", []):
    _reset("DELETE", f"/_data_stream/{_name['name']}")
for _name in _reset("GET", "/_cat/indices", params={"format": "json", "expand_wildcards": "all"}) or []:
    if not _name["index"].startswith("."):
        _reset("DELETE", f"/{_name['index']}")
for _item in (_reset("GET", "/_index_template") or {}).get("index_templates", []):
    _reset("DELETE", f"/_index_template/{_item['name']}")
for _item in (_reset("GET", "/_component_template") or {}).get("component_templates", []):
    _reset("DELETE", f"/_component_template/{_item['name']}")
for _name in _reset("GET", "/_ingest/pipeline") or {}:
    _reset("DELETE", f"/_ingest/pipeline/{_name}")
for _name in _reset("GET", "/_search/pipeline") or {}:
    _reset("DELETE", f"/_search/pipeline/{_name}")
for _item in (_reset("GET", "/_plugins/_ism/policies") or {}).get("policies", []):
    _reset("DELETE", f"/_plugins/_ism/policies/{_item['_id']}")
for _name in _reset("GET", "/_snapshot") or {}:
    for _snap in (_reset("GET", f"/_snapshot/{_name}/_all") or {}).get("snapshots", []):
        _reset("DELETE", f"/_snapshot/{_name}/{_snap['snapshot']}")
    _reset("DELETE", f"/_snapshot/{_name}")


def rest(method, path, body=None):
    """A request in Dev Tools form, as written in the documents."""
    return client.transport.perform_request(method, path, body=body)
