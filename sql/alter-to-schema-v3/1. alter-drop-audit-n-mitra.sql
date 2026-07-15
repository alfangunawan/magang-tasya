BEGIN;

-- =====================================================
-- DROP AUDIT INDEXES
-- =====================================================
DROP INDEX IF EXISTS pmo_ms.idx_audit_created_by;
DROP INDEX IF EXISTS pmo_ms.idx_audit_task;
DROP INDEX IF EXISTS pmo_ms.idx_audit_mitra;
DROP INDEX IF EXISTS pmo_ms.idx_audit_site;
DROP INDEX IF EXISTS pmo_ms.idx_audit_exact_coordinate;

-- =====================================================
-- DROP AUDIT TABLE
-- =====================================================
DROP TABLE IF EXISTS pmo_ms.audit;

-- =====================================================
-- DROP FK FROM SITE -> MITRA
-- =====================================================
ALTER TABLE IF EXISTS pmo_ms.site
    DROP CONSTRAINT IF EXISTS fk_site_mitra;

-- =====================================================
-- DROP SITE MITRA INDEX
-- =====================================================
DROP INDEX IF EXISTS pmo_ms.idx_site_mitra;

-- =====================================================
-- DROP MITRA COLUMN FROM SITE
-- =====================================================
ALTER TABLE IF EXISTS pmo_ms.site
    DROP COLUMN IF EXISTS mitra_id;

-- =====================================================
-- DROP MITRA TABLE
-- =====================================================
DROP TABLE IF EXISTS pmo_ms.mitra;

COMMIT;