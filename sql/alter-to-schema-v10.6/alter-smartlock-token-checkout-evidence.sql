ALTER TABLE pmo_ms.site_smartlock_token_checkout
ADD COLUMN IF NOT EXISTS checkout_evidence TEXT[] NOT NULL DEFAULT ARRAY[]::TEXT[];

ALTER TABLE pmo_ms.site_smartlock_token_checkout
ADD COLUMN IF NOT EXISTS checkout_evidence_submitted_at TIMESTAMPTZ;