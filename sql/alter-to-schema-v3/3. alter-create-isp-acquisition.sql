BEGIN;

-- =====================================================
-- UPDATE TASK TYPE ENUM (CHECK CONSTRAINT)
-- =====================================================

-- -- migrate old task type
-- UPDATE pmo_ms.task
-- SET task_type = 'audit_isp_acquisition'
-- WHERE task_type = 'audit';

ALTER TABLE pmo_ms.task
DROP CONSTRAINT IF EXISTS chk_task_type;

ALTER TABLE pmo_ms.task
ADD CONSTRAINT chk_task_type
CHECK (
    task_type IN (
        'audit_isp_acquisition',
        'preventive_maintenance_1',
        'preventive_maintenance_3',
        'preventive_maintenance_6'
    )
);

-- =====================================================
-- TABLE: ISP ACQUISITION
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.isp_acquisition (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    isp_name TEXT NOT NULL,
    contact_name TEXT,
    contact_phone TEXT,
    contact_email TEXT,
    contact_address TEXT,
    is_active BOOLEAN NOT NULL
);

-- =====================================================
-- TABLE: ISP ACQUISITION AREA
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.isp_acquisition_area (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    name TEXT NOT NULL,
    address TEXT,
    exact_coordinate GEOGRAPHY(Point, 4326) NOT NULL,
    isp_acquisition_id UUID NOT NULL,

    CONSTRAINT fk_isp_acquisition_area_isp_acquisition
        FOREIGN KEY (isp_acquisition_id)
        REFERENCES pmo_ms.isp_acquisition(id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_isp_acquisition_area_isp_acquisition_id
ON pmo_ms.isp_acquisition_area (isp_acquisition_id);

CREATE INDEX IF NOT EXISTS idx_isp_acquisition_area_exact_coordinate
ON pmo_ms.isp_acquisition_area
USING GIST (exact_coordinate);

-- =====================================================
-- TABLE: ISP ACQUISITION DEVICE AUDIT
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.isp_acquisition_device_audit (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    task_id UUID NOT NULL,
    audit_area_id UUID NOT NULL,
    device_category TEXT NOT NULL,
    device_name TEXT NOT NULL,
    audit_details JSONB NOT NULL,
    exact_coordinate GEOGRAPHY(Point, 4326) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    created_by UUID NOT NULL,

    CONSTRAINT fk_isp_acquisition_device_audit_task
        FOREIGN KEY (task_id)
        REFERENCES pmo_ms.task(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_isp_acquisition_device_audit_area
        FOREIGN KEY (audit_area_id)
        REFERENCES pmo_ms.isp_acquisition_area(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_isp_acquisition_device_audit_user_account
        FOREIGN KEY (created_by)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_isp_acquisition_device_audit_task_id
ON pmo_ms.isp_acquisition_device_audit (task_id);

CREATE INDEX IF NOT EXISTS idx_isp_acquisition_device_audit_area_id
ON pmo_ms.isp_acquisition_device_audit (audit_area_id);

CREATE INDEX IF NOT EXISTS idx_isp_acquisition_device_audit_created_by
ON pmo_ms.isp_acquisition_device_audit (created_by);

CREATE INDEX IF NOT EXISTS idx_isp_acquisition_device_audit_exact_coordinate
ON pmo_ms.isp_acquisition_device_audit
USING GIST (exact_coordinate);

-- =====================================================
-- TABLE: ISP ACQUISITION DEVICE DEPENDENCY
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.isp_acquisition_device_dependency (
    audit_id UUID NOT NULL,
    dependency_id UUID NOT NULL,

    PRIMARY KEY (audit_id, dependency_id),

    CONSTRAINT fk_isp_acquisition_device_dependency_source
        FOREIGN KEY (audit_id)
        REFERENCES pmo_ms.isp_acquisition_device_audit(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_isp_acquisition_device_dependency_target
        FOREIGN KEY (dependency_id)
        REFERENCES pmo_ms.isp_acquisition_device_audit(id)
        ON DELETE RESTRICT,

    CONSTRAINT chk_isp_acquisition_device_dependency_no_self
        CHECK (audit_id <> dependency_id)
);

COMMIT;