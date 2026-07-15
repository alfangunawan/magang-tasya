DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'uq_site_permit_approval_schema_permit_category'
    ) THEN
        ALTER TABLE pmo_ms.site_permit_approval_schema
        ADD CONSTRAINT uq_site_permit_approval_schema_permit_category
        UNIQUE (permit_category);
    END IF;
END $$;