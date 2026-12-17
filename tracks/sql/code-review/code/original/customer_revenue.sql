SELECT c.id, c.name, COUNT(*) AS paid_orders, SUM(o.total_cents) AS revenue
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.status = 'paid' AND c.deleted_at IS NULL
GROUP BY c.id
ORDER BY revenue DESC;
