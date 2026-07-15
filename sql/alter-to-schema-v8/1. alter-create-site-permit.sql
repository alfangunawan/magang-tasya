CREATE SCHEMA IF NOT EXISTS pmo_ms;

CREATE TABLE IF NOT EXISTS pmo_ms.site_permit_applicant (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    scope TEXT NOT NULL
        CHECK (scope IN ('fm', 'non_fm')),
    full_name TEXT NOT NULL,
    email TEXT NOT NULL,
    phone_number TEXT NOT NULL,
    nik TEXT NOT NULL,
    ktp_photo TEXT NOT NULL,
    company_name TEXT NOT NULL,
    company_id_card_photo TEXT NOT NULL,
    purpose_visit TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS pmo_ms.site_permit (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    applicant_id UUID NOT NULL, -- FK
    permit_number TEXT UNIQUE NOT NULL,
    permit_category TEXT NOT NULL,
    approval_line UUID[] NOT NULL DEFAULT '{}',
    site_id TEXT NOT NULL,
    status TEXT NOT NULL DEFAULT 'pending'
        CHECK (status IN ('pending', 'approved', 'rejected', 'cancelled')),
    requested_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    valid_from TIMESTAMPTZ NOT NULL,
    valid_to TIMESTAMPTZ NOT NULL
);

CREATE TABLE IF NOT EXISTS pmo_ms.site_permit_approval_schema (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    permit_category TEXT UNIQUE NOT NULL,
    approval_line UUID[] NOT NULL DEFAULT '{}'
);

CREATE TABLE IF NOT EXISTS pmo_ms.site_permit_assessment (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    permit_id UUID NOT NULL, -- FK
    assessment_result TEXT NOT NULL
        CHECK (assessment_result IN ('approved', 'rejected')),
    assessed_by UUID NOT NULL, -- FK
    assessed_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);



DO $$
BEGIN

    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_site_permit_applicant_id'
        AND connamespace = 'pmo_ms'::regnamespace
    ) THEN
        ALTER TABLE pmo_ms.site_permit
        ADD CONSTRAINT fk_site_permit_applicant_id
        FOREIGN KEY (applicant_id)
        REFERENCES pmo_ms.site_permit_applicant(id)
        ON DELETE CASCADE;
    END IF;


    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_site_permit_assessment_permit_id'
        AND connamespace = 'pmo_ms'::regnamespace
    ) THEN
        ALTER TABLE pmo_ms.site_permit_assessment
        ADD CONSTRAINT fk_site_permit_assessment_permit_id
        FOREIGN KEY (permit_id)
        REFERENCES pmo_ms.site_permit(id)
        ON DELETE CASCADE;
    END IF;

    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_site_permit_assessment_assessed_by'
        AND connamespace = 'pmo_ms'::regnamespace
    ) THEN
        ALTER TABLE pmo_ms.site_permit_assessment
        ADD CONSTRAINT fk_site_permit_assessment_assessed_by
        FOREIGN KEY (assessed_by)
        REFERENCES pmo_ms.user_account(id);
    END IF;


END $$;
