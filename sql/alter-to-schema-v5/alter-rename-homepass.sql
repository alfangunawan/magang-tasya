DO $$
BEGIN
    -- home_owner_name → homepass_name
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'last_mile'
          AND column_name = 'home_owner_name'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        RENAME COLUMN home_owner_name TO homepass_name;
    END IF;

    -- home_owner_phone_number → homepass_phone_number
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'last_mile'
          AND column_name = 'home_owner_phone_number'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        RENAME COLUMN home_owner_phone_number TO homepass_phone_number;
    END IF;

    -- home_coordinate → homepass_coordinate
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'last_mile'
          AND column_name = 'home_coordinate'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        RENAME COLUMN home_coordinate TO homepass_coordinate;
    END IF;

    -- home_address → homepass_address
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'last_mile'
          AND column_name = 'home_address'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        RENAME COLUMN home_address TO homepass_address;
    END IF;

    -- home_number → homepass_number
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'last_mile'
          AND column_name = 'home_number'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        RENAME COLUMN home_number TO homepass_number;
    END IF;

    -- home_detail → homepass_detail
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'last_mile'
          AND column_name = 'home_detail'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        RENAME COLUMN home_detail TO homepass_detail;
    END IF;

    -- internet_service_provider → isp_subscription
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'last_mile'
          AND column_name = 'internet_service_provider'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        RENAME COLUMN internet_service_provider TO isp_subscription;
    END IF;

    -- remark column
    IF NOT EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'pmo_ms'
          AND table_name = 'last_mile'
          AND column_name = 'remark'
    ) THEN
        ALTER TABLE pmo_ms.last_mile
        ADD COLUMN remark TEXT NULL;
    END IF;

    -- index: idx_last_mile_home_coordinate → idx_last_mile_homepass_coordinate
    IF EXISTS (
        SELECT 1
        FROM pg_class c
        JOIN pg_namespace n ON n.oid = c.relnamespace
        WHERE c.relkind = 'i'
          AND c.relname = 'idx_last_mile_home_coordinate'
          AND n.nspname = 'pmo_ms'
    ) THEN
        ALTER INDEX pmo_ms.idx_last_mile_home_coordinate
        RENAME TO idx_last_mile_homepass_coordinate;
    END IF;

END $$;