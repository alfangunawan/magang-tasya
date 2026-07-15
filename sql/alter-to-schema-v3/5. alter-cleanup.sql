-- =====================================================
-- BREAK LARGE CASCADE CHAINS
-- =====================================================
-- site → cluster
ALTER TABLE pmo_ms.site
DROP CONSTRAINT IF EXISTS fk_site_cluster;

ALTER TABLE pmo_ms.site
ADD CONSTRAINT fk_site_cluster
FOREIGN KEY (cluster_id)
REFERENCES pmo_ms.cluster(id)
ON DELETE RESTRICT;

-- task → site
ALTER TABLE pmo_ms.task
DROP CONSTRAINT IF EXISTS fk_task_site;

ALTER TABLE pmo_ms.task
ADD CONSTRAINT fk_task_site
FOREIGN KEY (site_id)
REFERENCES pmo_ms.site(id)
ON DELETE RESTRICT;

-- task → isp acquisition area
ALTER TABLE pmo_ms.task
DROP CONSTRAINT IF EXISTS fk_task_isp_acquisition_area;

ALTER TABLE pmo_ms.task
ADD CONSTRAINT fk_task_isp_acquisition_area
FOREIGN KEY (isp_acquisition_area_id)
REFERENCES pmo_ms.isp_acquisition_area(id)
ON DELETE RESTRICT;

-- preventive maintenance → site
ALTER TABLE pmo_ms.preventive_maintenance
DROP CONSTRAINT IF EXISTS fk_pm_site;

ALTER TABLE pmo_ms.preventive_maintenance
ADD CONSTRAINT fk_pm_site
FOREIGN KEY (site_id)
REFERENCES pmo_ms.site(id)
ON DELETE RESTRICT;

-- preventive maintenance → task
ALTER TABLE pmo_ms.preventive_maintenance
DROP CONSTRAINT IF EXISTS fk_pm_task;

ALTER TABLE pmo_ms.preventive_maintenance
ADD CONSTRAINT fk_pm_task
FOREIGN KEY (task_id)
REFERENCES pmo_ms.task(id)
ON DELETE RESTRICT;

-- =====================================================
-- PRESERVE AUDIT HISTORY
-- =====================================================
ALTER TABLE pmo_ms.isp_acquisition_device_audit
DROP CONSTRAINT IF EXISTS fk_isp_acquisition_device_audit_user_account;

ALTER TABLE pmo_ms.isp_acquisition_device_audit
ADD CONSTRAINT fk_isp_acquisition_device_audit_user_account
FOREIGN KEY (created_by)
REFERENCES pmo_ms.user_account(id)
ON DELETE RESTRICT;


ALTER TABLE pmo_ms.preventive_maintenance
DROP CONSTRAINT IF EXISTS fk_pm_created_by;

ALTER TABLE pmo_ms.preventive_maintenance
ADD CONSTRAINT fk_pm_created_by
FOREIGN KEY (created_by)
REFERENCES pmo_ms.user_account(id)
ON DELETE RESTRICT;

-- =====================================================
-- ENSURE PM REFERENCES PM TASK
-- =====================================================
CREATE OR REPLACE FUNCTION pmo_ms.enforce_pm_task_type()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pmo_ms.task t
        WHERE t.id = NEW.task_id
        AND t.task_type LIKE 'preventive_maintenance%'
    )
    THEN
        RAISE EXCEPTION
        'preventive_maintenance must reference preventive maintenance task';
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_pm_task_type
ON pmo_ms.preventive_maintenance;

CREATE TRIGGER trg_pm_task_type
BEFORE INSERT OR UPDATE
ON pmo_ms.preventive_maintenance
FOR EACH ROW
EXECUTE FUNCTION pmo_ms.enforce_pm_task_type();

-- =====================================================
-- PREVENT CIRCULAR DEVICE DEPENDENCIES
-- =====================================================
CREATE OR REPLACE FUNCTION pmo_ms.prevent_device_dependency_cycle()
RETURNS trigger
LANGUAGE plpgsql
AS $$
DECLARE
    cycle_found BOOLEAN;
BEGIN

    WITH RECURSIVE dep_tree AS (
        SELECT dependency_id
        FROM pmo_ms.isp_acquisition_device_dependency
        WHERE audit_id = NEW.dependency_id

        UNION

        SELECT d.dependency_id
        FROM pmo_ms.isp_acquisition_device_dependency d
        JOIN dep_tree t
            ON d.audit_id = t.dependency_id
    )
    SELECT TRUE
    INTO cycle_found
    FROM dep_tree
    WHERE dependency_id = NEW.audit_id
    LIMIT 1;

    IF cycle_found THEN
        RAISE EXCEPTION
        'circular device dependency detected';
    END IF;

    RETURN NEW;

END;
$$;

DROP TRIGGER IF EXISTS trg_prevent_device_dependency_cycle
ON pmo_ms.isp_acquisition_device_dependency;

CREATE TRIGGER trg_prevent_device_dependency_cycle
BEFORE INSERT OR UPDATE
ON pmo_ms.isp_acquisition_device_dependency
FOR EACH ROW
EXECUTE FUNCTION pmo_ms.prevent_device_dependency_cycle();