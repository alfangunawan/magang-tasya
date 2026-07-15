BEGIN;

-- =====================================================
-- SET UTC
-- =====================================================
SET TIME ZONE 'UTC';

-- =====================================================
-- SCHEMA
-- =====================================================
CREATE SCHEMA IF NOT EXISTS pmo_ms;

-- =====================================================
-- EXTENSION
-- =====================================================
CREATE EXTENSION IF NOT EXISTS postgis;

-- =====================================================
-- TABLE: USER ACCOUNT
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.user_account (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    email TEXT NOT NULL,
    hashed_password TEXT NOT NULL,
    role TEXT NOT NULL,
    full_name TEXT NOT NULL,
    phone_number TEXT,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    last_logged_at TIMESTAMPTZ,

    CONSTRAINT chk_role
        CHECK (role IN ('developer','manager','admin','supervisor','technician'))
);

CREATE UNIQUE INDEX IF NOT EXISTS idx_user_account_email_unique
    ON pmo_ms.user_account (LOWER(email));

-- =====================================================
-- TABLE: MITRA
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.mitra (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    mitra_name TEXT NOT NULL,
    contact_name TEXT,
    contact_phone TEXT,
    contact_email TEXT,
    contact_address TEXT,
    is_active BOOLEAN NOT NULL
);

-- =====================================================
-- TABLE: CLUSTER
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.cluster (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    region TEXT NOT NULL
);

-- =====================================================
-- TABLE: SITE
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.site (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    site_category TEXT NOT NULL,
    site_type TEXT,
    status TEXT NOT NULL,
    tlp_id TEXT,
    tlp_name TEXT,
    daop_kai TEXT,
    address TEXT,
    exact_coordinate GEOGRAPHY(Point, 4326) NOT NULL,
    cluster_id TEXT NOT NULL,
    mitra_id UUID,

    CONSTRAINT chk_site_status
        CHECK (status IN ('tbd', 'offline', 'online')),

    CONSTRAINT fk_site_cluster
        FOREIGN KEY (cluster_id)
        REFERENCES pmo_ms.cluster(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_site_mitra
        FOREIGN KEY (mitra_id)
        REFERENCES pmo_ms.mitra(id)
        ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS idx_site_cluster
    ON pmo_ms.site (cluster_id);

CREATE INDEX IF NOT EXISTS idx_site_mitra
    ON pmo_ms.site (mitra_id);

CREATE INDEX IF NOT EXISTS idx_site_exact_coordinate
    ON pmo_ms.site
    USING GIST (exact_coordinate);

-- =====================================================
-- TABLE: SITE INFO
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.site_team (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    site_manager UUID NOT NULL,
    ops_leader UUID,
    spv UUID,
    fm_1 UUID,
    fm_2 UUID,
    site_id TEXT NOT NULL,

    CONSTRAINT fk_siteinfo_site
        FOREIGN KEY (site_id)
        REFERENCES pmo_ms.site(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_siteinfo_site_manager
        FOREIGN KEY (site_manager)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_siteinfo_ops_leader
        FOREIGN KEY (ops_leader)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE SET NULL,

    CONSTRAINT fk_siteinfo_spv
        FOREIGN KEY (spv)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE SET NULL,

    CONSTRAINT fk_siteinfo_fm_1
        FOREIGN KEY (fm_1)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE SET NULL,

    CONSTRAINT fk_siteinfo_fm_2
        FOREIGN KEY (fm_2)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS idx_siteinfo_site_manager
    ON pmo_ms.site_team (site_manager);

CREATE INDEX IF NOT EXISTS idx_siteinfo_ops_leader
    ON pmo_ms.site_team (ops_leader);

CREATE INDEX IF NOT EXISTS idx_siteinfo_spv
    ON pmo_ms.site_team (spv);

CREATE INDEX IF NOT EXISTS idx_siteinfo_fm_1
    ON pmo_ms.site_team (fm_1);

CREATE INDEX IF NOT EXISTS idx_siteinfo_fm_2
    ON pmo_ms.site_team (fm_2);

CREATE INDEX IF NOT EXISTS idx_siteinfo_site
    ON pmo_ms.site_team (site_id);

-- =====================================================
-- TABLE: TASK
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.task (
    id UUID PRIMARY KEY DEFAULT uuidv7(),

    task_type TEXT NOT NULL,
    site_id TEXT NOT NULL,
    title TEXT NOT NULL,
    description TEXT NOT NULL,
    priority TEXT NOT NULL,
    status TEXT NOT NULL DEFAULT 'pending',
    due_date DATE NOT NULL,
    special_instructions TEXT,
    started_at TIMESTAMPTZ,
    completed_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    assigned_by UUID,
    assigned_to UUID[] NOT NULL DEFAULT '{}',
    delegated_spv_to UUID[] NOT NULL DEFAULT '{}',

    CONSTRAINT chk_task_type
        CHECK (task_type IN ('audit','preventive_maintenance_1', 'preventive_maintenance_3', 'preventive_maintenance_6')),

    CONSTRAINT chk_task_priority
        CHECK (priority IN ('low','medium','high','critical')),

    CONSTRAINT chk_task_status
        CHECK (status IN ('pending','in_progress','completed','cancelled')),

    CONSTRAINT chk_task_completed_status
        CHECK (
            completed_at IS NULL
            OR status = 'completed'
        ),

    CONSTRAINT fk_task_site
        FOREIGN KEY (site_id)
        REFERENCES pmo_ms.site(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_task_assigned_by
        FOREIGN KEY (assigned_by)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS idx_task_site
    ON pmo_ms.task (site_id);

CREATE INDEX IF NOT EXISTS idx_task_assigned_by
    ON pmo_ms.task (assigned_by);

-- =====================================================
-- TABLE: AUDIT
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.audit (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    category_device TEXT NOT NULL,
    device_name TEXT NOT NULL,
    audit_detail JSONB NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    created_by UUID NOT NULL,
    task_id UUID NOT NULL,
    mitra_id UUID NOT NULL,
    exact_coordinate GEOGRAPHY(Point, 4326) NOT NULL,
    site_id TEXT NOT NULL,
    approval_status TEXT NOT NULL DEFAULT 'pending',
    approval_remark TEXT,

    CONSTRAINT chk_audit_approval_status
        CHECK (
            approval_status IN ('pending','rejected','approved')
        ),

    CONSTRAINT fk_audit_created_by
        FOREIGN KEY (created_by)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_audit_task
        FOREIGN KEY (task_id)
        REFERENCES pmo_ms.task(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_audit_mitra
        FOREIGN KEY (mitra_id)
        REFERENCES pmo_ms.mitra(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_audit_site
        FOREIGN KEY (site_id)
        REFERENCES pmo_ms.site(id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_audit_created_by
    ON pmo_ms.audit (created_by);

CREATE INDEX IF NOT EXISTS idx_audit_task
    ON pmo_ms.audit (task_id);

CREATE INDEX IF NOT EXISTS idx_audit_mitra
    ON pmo_ms.audit (mitra_id);

CREATE INDEX IF NOT EXISTS idx_audit_site
    ON pmo_ms.audit (site_id);

CREATE INDEX IF NOT EXISTS idx_audit_exact_coordinate
    ON pmo_ms.audit
    USING GIST (exact_coordinate);

-- =====================================================
-- TABLE: PM CHECKLIST
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.pm_checklist (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    scope_section TEXT NOT NULL,
    step TEXT NOT NULL,
    maintenance_scopes TEXT[] NOT NULL DEFAULT '{}',
    maintenance_cycle INTEGER NOT NULL,
    report_type_1 TEXT NOT NULL,
    report_type_2 TEXT NOT NULL,
    report_type_3 TEXT NOT NULL
);

-- =====================================================
-- TABLE: PREVENTIVE MAINTENANCE
-- =====================================================
CREATE TABLE IF NOT EXISTS pmo_ms.preventive_maintenance (
    id UUID PRIMARY KEY DEFAULT uuidv7(),
    task_id UUID NOT NULL,
    site_id TEXT NOT NULL,
    maintenance_details JSONB NOT NULL,
    scope_section TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    created_by UUID NOT NULL,
    approval_status TEXT NOT NULL DEFAULT 'pending',
    approval_remark TEXT,

    CONSTRAINT chk_pm_approval_status
        CHECK (
            approval_status IN ('drafting','pending','rejected','approved')
        ),

    CONSTRAINT fk_pm_task
        FOREIGN KEY (task_id)
        REFERENCES pmo_ms.task(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_pm_site
        FOREIGN KEY (site_id)
        REFERENCES pmo_ms.site(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_pm_created_by
        FOREIGN KEY (created_by)
        REFERENCES pmo_ms.user_account(id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_pm_task
    ON pmo_ms.preventive_maintenance (task_id);

CREATE INDEX IF NOT EXISTS idx_pm_site
    ON pmo_ms.preventive_maintenance (site_id);

CREATE INDEX IF NOT EXISTS idx_pm_created_by
    ON pmo_ms.preventive_maintenance (created_by);

COMMIT;