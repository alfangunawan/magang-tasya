CREATE SCHEMA IF NOT EXISTS pmo_ms;

-- =========================================================
-- UNIQUE INDEX
-- Prevent duplicate assessment by same approver
-- =========================================================
CREATE UNIQUE INDEX IF NOT EXISTS uq_site_permit_assessment_permit_id_assessed_by
ON pmo_ms.site_permit_assessment (
    permit_id,
    assessed_by
);

-- =========================================================
-- VALIDATE ASSESSOR EXISTS IN APPROVAL LINE
-- =========================================================
CREATE OR REPLACE FUNCTION pmo_ms.validate_site_permit_assessment()
RETURNS trigger
LANGUAGE plpgsql
AS $$
DECLARE
    v_approval_line UUID[];
BEGIN

    SELECT sp.approval_line
    INTO v_approval_line
    FROM pmo_ms.site_permit sp
    WHERE sp.id = NEW.permit_id;

    IF v_approval_line IS NULL THEN
        RAISE EXCEPTION
            'Permit does not exist for permit_id: %',
            NEW.permit_id;
    END IF;

    IF NOT (
        NEW.assessed_by = ANY(v_approval_line)
    ) THEN
        RAISE EXCEPTION
            'User % is not part of approval_line for permit %',
            NEW.assessed_by,
            NEW.permit_id;
    END IF;

    RETURN NEW;

END;
$$;

-- =========================================================
-- TRIGGER
-- =========================================================
DO $$
BEGIN

    IF NOT EXISTS (
        SELECT 1
        FROM pg_trigger
        WHERE tgname = 'trg_validate_site_permit_assessment'
    ) THEN

        CREATE TRIGGER trg_validate_site_permit_assessment
        BEFORE INSERT ON pmo_ms.site_permit_assessment
        FOR EACH ROW
        EXECUTE FUNCTION pmo_ms.validate_site_permit_assessment();

    END IF;

END $$;