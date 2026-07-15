-- =====================================================
-- CLEANUP: rename legacy siteinfo → siteteam
-- (constraints + indexes)
-- =====================================================

DO $$
BEGIN

-- -------------------------
-- Constraints
-- -------------------------

IF EXISTS (
    SELECT 1 FROM pg_constraint
    WHERE conname = 'fk_siteinfo_site'
) THEN
    ALTER TABLE pmo_ms.site_team
        RENAME CONSTRAINT fk_siteinfo_site TO fk_siteteam_site;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_constraint
    WHERE conname = 'fk_siteinfo_site_manager'
) THEN
    ALTER TABLE pmo_ms.site_team
        RENAME CONSTRAINT fk_siteinfo_site_manager TO fk_siteteam_site_manager;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_constraint
    WHERE conname = 'fk_siteinfo_ops_leader'
) THEN
    ALTER TABLE pmo_ms.site_team
        RENAME CONSTRAINT fk_siteinfo_ops_leader TO fk_siteteam_ops_leader;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_constraint
    WHERE conname = 'fk_siteinfo_spv'
) THEN
    ALTER TABLE pmo_ms.site_team
        RENAME CONSTRAINT fk_siteinfo_spv TO fk_siteteam_spv;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_constraint
    WHERE conname = 'fk_siteinfo_fm_1'
) THEN
    ALTER TABLE pmo_ms.site_team
        RENAME CONSTRAINT fk_siteinfo_fm_1 TO fk_siteteam_fm_1;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_constraint
    WHERE conname = 'fk_siteinfo_fm_2'
) THEN
    ALTER TABLE pmo_ms.site_team
        RENAME CONSTRAINT fk_siteinfo_fm_2 TO fk_siteteam_fm_2;
END IF;

-- -------------------------
-- Indexes
-- -------------------------

IF EXISTS (
    SELECT 1 FROM pg_class
    WHERE relname = 'idx_siteinfo_site_manager'
    AND relkind = 'i'
) THEN
    ALTER INDEX pmo_ms.idx_siteinfo_site_manager
        RENAME TO idx_siteteam_site_manager;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_class
    WHERE relname = 'idx_siteinfo_ops_leader'
    AND relkind = 'i'
) THEN
    ALTER INDEX pmo_ms.idx_siteinfo_ops_leader
        RENAME TO idx_siteteam_ops_leader;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_class
    WHERE relname = 'idx_siteinfo_spv'
    AND relkind = 'i'
) THEN
    ALTER INDEX pmo_ms.idx_siteinfo_spv
        RENAME TO idx_siteteam_spv;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_class
    WHERE relname = 'idx_siteinfo_fm_1'
    AND relkind = 'i'
) THEN
    ALTER INDEX pmo_ms.idx_siteinfo_fm_1
        RENAME TO idx_siteteam_fm_1;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_class
    WHERE relname = 'idx_siteinfo_fm_2'
    AND relkind = 'i'
) THEN
    ALTER INDEX pmo_ms.idx_siteinfo_fm_2
        RENAME TO idx_siteteam_fm_2;
END IF;

IF EXISTS (
    SELECT 1 FROM pg_class
    WHERE relname = 'idx_siteinfo_site'
    AND relkind = 'i'
) THEN
    ALTER INDEX pmo_ms.idx_siteinfo_site
        RENAME TO idx_siteteam_site;
END IF;

END $$;