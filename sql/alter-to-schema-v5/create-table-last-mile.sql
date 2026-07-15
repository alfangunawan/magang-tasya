-- Ensure extension for geography type exists
CREATE EXTENSION IF NOT EXISTS postgis;

-- Create table if not exists
CREATE TABLE IF NOT EXISTS pmo_ms.last_mile (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    task_id UUID NOT NULL,
    device_audit_id UUID NULL,
    isp_subscription TEXT NULL,
    homepass_name TEXT NULL,
    homepass_phone_number TEXT NULL,
    homepass_coordinate geography(Point, 4326) NOT NULL,
    homepass_address TEXT NULL,
    homepass_number TEXT NULL,
    homepass_detail JSONB NOT NULL,
    remark TEXT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    created_by UUID NOT NULL
);

-- FK: task_id → task.id
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint c
        JOIN pg_class t ON c.conrelid = t.oid
        JOIN pg_namespace n ON t.relnamespace = n.oid
        WHERE c.conname = 'fk_last_mile_task'
          AND t.relname = 'last_mile'
          AND n.nspname = 'pmo_ms'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        ADD CONSTRAINT fk_last_mile_task
        FOREIGN KEY (task_id)
        REFERENCES pmo_ms.task(id)
        ON DELETE CASCADE;
    END IF;
END $$;

-- FK: device_audit_id → isp_acquisition_device_audit.id
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint c
        JOIN pg_class t ON c.conrelid = t.oid
        JOIN pg_namespace n ON t.relnamespace = n.oid
        WHERE c.conname = 'fk_last_mile_device_audit'
          AND t.relname = 'last_mile'
          AND n.nspname = 'pmo_ms'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        ADD CONSTRAINT fk_last_mile_device_audit
        FOREIGN KEY (device_audit_id)
        REFERENCES pmo_ms.isp_acquisition_device_audit(id)
        ON DELETE SET NULL;
    END IF;
END $$;

-- FK: created_by → user_account.id
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint c
        JOIN pg_class t ON c.conrelid = t.oid
        JOIN pg_namespace n ON t.relnamespace = n.oid
        WHERE c.conname = 'fk_last_mile_created_by'
          AND t.relname = 'last_mile'
          AND n.nspname = 'pmo_ms'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        ADD CONSTRAINT fk_last_mile_created_by
        FOREIGN KEY (created_by)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE RESTRICT;
    END IF;
END $$;

-- Indexes
CREATE INDEX IF NOT EXISTS idx_last_mile_task_id
    ON pmo_ms.last_mile (task_id);

CREATE INDEX IF NOT EXISTS idx_last_mile_device_audit_id
    ON pmo_ms.last_mile (device_audit_id);

CREATE INDEX IF NOT EXISTS idx_last_mile_created_by
    ON pmo_ms.last_mile (created_by);

CREATE INDEX IF NOT EXISTS idx_last_mile_homepass_coordinate
    ON pmo_ms.last_mile
    USING GIST (homepass_coordinate);