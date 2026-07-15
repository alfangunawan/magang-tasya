CREATE SCHEMA IF NOT EXISTS pmo_ms;

CREATE TABLE IF NOT EXISTS pmo_ms.site_smartlock_token_checkout (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    full_name TEXT NOT NULL,
    phone_number TEXT NOT NULL,
    company_name TEXT NOT NULL,
    email TEXT NOT NULL,
    ktp_photo TEXT NOT NULL,
    nik TEXT NOT NULL,
    on_site_selfie_photo TEXT NOT NULL,
    purpose_visit TEXT NOT NULL,
    site_id TEXT NOT NULL,
    checkout_number TEXT UNIQUE NOT NULL,

    status TEXT NOT NULL DEFAULT 'pending'
        CHECK (status IN ('pending', 'checked_out', 'rejected', 'cancelled')),

    requested_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    checkout_date_for TIMESTAMPTZ NOT NULL,
    checkout_date_at TIMESTAMPTZ NULL
);

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_site_smartlock_token_checkout_site_id'
    ) THEN
        ALTER TABLE pmo_ms.site_smartlock_token_checkout
        ADD CONSTRAINT fk_site_smartlock_token_checkout_site_id
        FOREIGN KEY (site_id)
        REFERENCES pmo_ms.site(id);
    END IF;
END $$;
