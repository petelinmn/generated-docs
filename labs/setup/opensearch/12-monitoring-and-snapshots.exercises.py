# after: basics
# the snapshot that the first exercise asks you to take
client.snapshot.create(repository="local", snapshot="snap-2", body={"indices": "orders"}, params={"wait_for_completion": "true"})
