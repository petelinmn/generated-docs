from elasticsearch import Elasticsearch

_es = Elasticsearch("http://localhost:9200")
if _es.info()["cluster_name"] != "learn-lab":
    raise SystemExit("This is not the lab node. Start it with: python labs/lab.py up opensearch 15")
for _row in _es.cat.indices(format="json"):
    if not _row["index"].startswith("."):
        _es.indices.delete(index=_row["index"])
for _stream in _es.indices.get_data_stream(name="*")["data_streams"]:
    _es.indices.delete_data_stream(name=_stream["name"])
# the OpenSearch node that the comparisons use (port 9202)
from opensearchpy import OpenSearch

_os = OpenSearch([{"host": "localhost", "port": 9202}])
if _os.info()["cluster_name"] == "learn-lab":
    for _row in _os.cat.indices(params={"format": "json"}):
        if not _row["index"].startswith((".", "top_queries")):
            _os.indices.delete(index=_row["index"])
