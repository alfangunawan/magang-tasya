-- 1. Drop existing role constraint
ALTER TABLE pmo_ms.user_account
DROP CONSTRAINT IF EXISTS chk_role;

-- 2. Recreate with 'sales'
ALTER TABLE pmo_ms.user_account
ADD CONSTRAINT chk_role
CHECK (
    role = ANY (
        ARRAY[
            'developer',
            'manager',
            'admin',
            'supervisor',
            'technician',
            'sales',
            'guest'
        ]
    )
);

-- 3. Add access_groups column
ALTER TABLE pmo_ms.user_account
ADD COLUMN IF NOT EXISTS access_groups text[] NOT NULL DEFAULT ARRAY[]::text[];