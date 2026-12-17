SELECT *
FROM orders o
WHERE date_trunc('day', o.created_at) = %(day)s
  AND o.id NOT IN (SELECT s.order_id FROM shipments s)
ORDER BY o.created_at DESC
OFFSET %(offset)s
LIMIT 50;
