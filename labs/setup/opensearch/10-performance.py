
# 20 000 events used by all documents of the module
client.indices.create(index="events", body={
    "settings": {"number_of_shards": 1, "number_of_replicas": 0},
    "mappings": {"properties": {
        "ts": {"type": "date"}, "user": {"type": "keyword"}, "status": {"type": "keyword"},
        "ms": {"type": "integer"}, "message": {"type": "text"}}}})
helpers.bulk(client, ({
    "_index": "events", "_id": str(i), "ts": f"2026-01-0{1 + i % 7}", "user": f"u{i % 500}",
    "status": "error" if i % 10 == 0 else "ok", "ms": i % 900,
    "message": "request timeout" if i % 10 == 0 else "request done",
} for i in range(20000)), refresh=True)
