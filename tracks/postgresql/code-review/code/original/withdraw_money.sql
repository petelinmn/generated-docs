-- 1. The service reads the balance and checks that it covers the amount.
SELECT balance FROM accounts WHERE id = %(id)s;

-- 2. The service writes the new balance it has calculated (balance - amount).
UPDATE accounts SET balance = %(new_balance)s WHERE id = %(id)s;

-- 3. The service records the operation.
INSERT INTO ledger (account_id, amount) VALUES (%(id)s, -%(amount)s);
