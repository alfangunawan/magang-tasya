BEGIN;

ALTER TABLE pmo_ms.preventive_maintenance
ADD COLUMN IF NOT EXISTS reviewed_at TIMESTAMPTZ;

COMMIT;