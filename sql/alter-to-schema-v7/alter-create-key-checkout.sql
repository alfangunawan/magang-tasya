CREATE SCHEMA IF NOT EXISTS pmo_ms;

CREATE TABLE IF NOT EXISTS pmo_ms.site_key_checkout (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    full_name TEXT NOT NULL,
    phone_number TEXT NOT NULL,
    company_name TEXT NOT NULL,
    email TEXT NOT NULL,
    ktp_photo TEXT NOT NULL,
    nik TEXT NOT NULL,
    purpose_visit TEXT NOT NULL,
    site_id TEXT NOT NULL,
    checkout_number TEXT UNIQUE NOT NULL,

    status TEXT NOT NULL DEFAULT 'pending'
        CHECK (status IN ('pending', 'checked_out', 'returned', 'rejected', 'cancelled')),

    requested_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    est_checkout_date TIMESTAMPTZ NOT NULL,
    est_return_date TIMESTAMPTZ NOT NULL,

    act_checkout_date TIMESTAMPTZ NULL,
    act_return_date TIMESTAMPTZ NULL,

    site_coordinators UUID[],
    checkout_details JSONB,
    return_details JSONB
);

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_site_key_checkout_site_id'
    ) THEN
        ALTER TABLE pmo_ms.site_key_checkout
        ADD CONSTRAINT fk_site_key_checkout_site_id
        FOREIGN KEY (site_id)
        REFERENCES pmo_ms.site(id);
    END IF;
END $$;
