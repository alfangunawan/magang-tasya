BEGIN;

-- Add nullable permit_id column if it does not exist
ALTER TABLE pmo_ms.site_key_checkout
ADD COLUMN IF NOT EXISTS permit_id UUID;

-- Add FK constraint if it does not exist
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_site_key_checkout_permit_id'
    ) THEN
        ALTER TABLE pmo_ms.site_key_checkout
        ADD CONSTRAINT fk_site_key_checkout_permit_id
        FOREIGN KEY (permit_id)
        REFERENCES pmo_ms.site_permit(id);
    END IF;
END
$$;

COMMIT;