import json
import os

from opensearchpy import OpenSearch, helpers

# the password of the lab node, see labs/compose.yaml
os.environ["OPENSEARCH_ADMIN_PASSWORD"] = "Violet-Kettle-7q!Zx9"
_admin = OpenSearch([{"host": "localhost", "port": 9200}], http_auth=("admin", os.environ["OPENSEARCH_ADMIN_PASSWORD"]),
                    use_ssl=True, verify_certs=False, ssl_show_warn=False)
if _admin.info()["cluster_name"] != "learn-lab":
    raise SystemExit("This is not the lab node. Start it with: python labs/lab.py up opensearch 11")
for _row in _admin.cat.indices(params={"format": "json"}):
    if not _row["index"].startswith((".", "security", "top_queries")):
        _admin.indices.delete(index=_row["index"])


def rest(method, path, body=None):
    """A request in Dev Tools form, as written in the documents."""
    return _admin.transport.perform_request(method, path, body=body)
