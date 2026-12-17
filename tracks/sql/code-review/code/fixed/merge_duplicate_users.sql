BEGIN;

-- the oldest user of every address stays (the address compared ignoring case)
CREATE TEMP TABLE remap AS
SELECT u.id AS old_id, k.id AS new_id
FROM users u
JOIN (
    SELECT id, lower(email) AS email_key,
           ROW_NUMBER() OVER (PARTITION BY lower(email) ORDER BY created_at, id) AS rn
    FROM users
    WHERE email IS NOT NULL
) k ON k.email_key = lower(u.email) AND k.rn = 1
WHERE u.id <> k.id;

UPDATE orders
SET user_id = (SELECT new_id FROM remap WHERE old_id = orders.user_id)
WHERE user_id IN (SELECT old_id FROM remap);

DELETE FROM users WHERE id IN (SELECT old_id FROM remap);

DROP TABLE remap;

COMMIT;
