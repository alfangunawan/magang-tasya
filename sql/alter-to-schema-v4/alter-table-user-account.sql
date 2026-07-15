-- 1. Update chk_role constraint to include 'guest'
DO $$
BEGIN
    -- Drop existing constraint if it exists
    IF EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'chk_role'
    ) THEN
        ALTER TABLE pmo_ms.user_account
        DROP CONSTRAINT chk_role;
    END IF;

    -- Recreate constraint with 'guest'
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
                'guest'
            ]::text[]
        )
    );
END $$;


-- 2. Add 'scope' column (nullable) with constraint
DO $$
BEGIN
    -- Add column if not exists
    IF NOT EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'user_account'
          AND column_name = 'scope'
    ) THEN
        ALTER TABLE pmo_ms.user_account
        ADD COLUMN scope text NULL;
    END IF;

    -- Add constraint if not exists
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'chk_user_account_scope'
    ) THEN
        ALTER TABLE pmo_ms.user_account
        ADD CONSTRAINT chk_user_account_scope
        CHECK (
            scope IS NULL OR
            scope = ANY (
                ARRAY[
                    'managed_service',
                    'isp_acquisition'
                ]::text[]
            )
        );
    END IF;
END $$;


-- 3. Add 'ref_id' column (nullable uuid)
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'user_account'
          AND column_name = 'ref_id'
    ) THEN
        ALTER TABLE pmo_ms.user_account
        ADD COLUMN ref_id uuid NULL;
    END IF;
END $$;