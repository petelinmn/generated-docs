SELECT o.id, o.created_at, o.total
FROM orders o
WHERE o.created_at >= %(day)s
  AND o.created_at < %(day)s + interval '1 day'
  AND NOT EXISTS (SELECT 1 FROM shipments s WHERE s.order_id = o.id)
  AND (o.created_at, o.id) < (%(after_created)s::timestamptz, %(after_id)s::bigint)
ORDER BY o.created_at DESC, o.id DESC
LIMIT 50;
