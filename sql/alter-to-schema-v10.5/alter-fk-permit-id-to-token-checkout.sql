BEGIN;

-- Add nullable acknowledge_at column if it does not exist
ALTER TABLE pmo_ms.site_smartlock_token_checkout
ADD COLUMN IF NOT EXISTS acknowledge_at TIMESTAMPTZ;

-- Add nullable acknowledge_by column if it does not exist
ALTER TABLE pmo_ms.site_smartlock_token_checkout
ADD COLUMN IF NOT EXISTS acknowledge_by UUID;

-- Add nullable permit_id column if it does not exist
ALTER TABLE pmo_ms.site_smartlock_token_checkout
ADD COLUMN IF NOT EXISTS permit_id UUID;

-- Add FK constraint for acknowledge_by if it does not exist
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_site_smartlock_token_checkout_acknowledge_by'
    ) THEN
        ALTER TABLE pmo_ms.site_smartlock_token_checkout
        ADD CONSTRAINT fk_site_smartlock_token_checkout_acknowledge_by
        FOREIGN KEY (acknowledge_by)
        REFERENCES pmo_ms.user_account(id);
    END IF;
END
$$;

-- Add FK constraint for permit_id if it does not exist
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_site_smartlock_token_checkout_permit_id'
    ) THEN
        ALTER TABLE pmo_ms.site_smartlock_token_checkout
        ADD CONSTRAINT fk_site_smartlock_token_checkout_permit_id
        FOREIGN KEY (permit_id)
        REFERENCES pmo_ms.site_permit(id);
    END IF;
END
$$;

COMMIT;