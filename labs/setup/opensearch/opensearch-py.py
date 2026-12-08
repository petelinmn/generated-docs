
import os

# the lab node has security off: any user name and password are accepted
os.environ.update(OPENSEARCH_URL="http://localhost:9200", OPENSEARCH_USER="admin", OPENSEARCH_PASSWORD="learn")
