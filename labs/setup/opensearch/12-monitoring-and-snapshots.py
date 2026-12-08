
# the small index used by all documents of the module
client.indices.create(index="orders", body={"settings": {"number_of_shards": 1, "number_of_replicas": 1}})
for i in range(1, 4):
    client.index(index="orders", id=str(i), body={"n": i}, params={"refresh": "true"})
