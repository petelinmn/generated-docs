SELECT c.id, c.name, COUNT(o.id) AS paid_orders, COALESCE(SUM(o.total_cents), 0) AS revenue
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id AND o.status = 'paid'
WHERE c.deleted_at IS NULL
GROUP BY c.id, c.name
ORDER BY revenue DESC, c.name;
