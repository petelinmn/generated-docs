-- One statement: the guard, the debit and the journal record succeed or fail together.
WITH debited AS (
    UPDATE accounts
    SET balance = balance - %(amount)s
    WHERE id = %(id)s AND %(amount)s > 0 AND balance >= %(amount)s
    RETURNING id
)
INSERT INTO ledger (account_id, amount)
SELECT id, -%(amount)s FROM debited
RETURNING account_id;
