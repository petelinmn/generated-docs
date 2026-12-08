
# the four log records that the documents of this tool query
client.indices.create(index="web-logs", body={"settings": {"number_of_replicas": 0}, "mappings": {"properties": {
    "@timestamp": {"type": "date"}, "status": {"type": "integer"}, "path": {"type": "keyword"}}}})
for _i, (_status, _path) in enumerate([(200, "/api/items"), (200, "/api/orders"), (500, "/api/orders"), (503, "/api/pay")]):
    client.index(index="web-logs", id=str(_i), body={"@timestamp": f"2026-12-07T10:0{_i}:00Z", "status": _status,
                                                     "path": _path}, params={"refresh": "true"})
