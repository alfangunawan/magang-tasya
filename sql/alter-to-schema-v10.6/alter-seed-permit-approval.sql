INSERT INTO pmo_ms.site_permit_approval_schema (
    permit_category,
    approval_line
)
VALUES
(
    'rollout_fo',
    ARRAY[
        '019ea4db-a74c-718e-865f-40d4964358d2'::uuid,
        '019e463e-d52e-7922-ae9b-8d1323aee3d3'::uuid
    ]
),
(
    'rollout_cme',
    ARRAY[
        '019ea4dc-4e5c-73e3-9a4f-a34a33834e0c'::uuid,
        '019e463e-d52e-7922-ae9b-8d1323aee3d3'::uuid
    ]
),
(
    'rollout_datacom',
    ARRAY[
        '019ea4dd-1ccb-7006-b5f5-17fb9d5fef72'::uuid,
        '019e463e-d52e-7922-ae9b-8d1323aee3d3'::uuid
    ]
),
(
    'rollout_olt',
    ARRAY[
        '019ea4dd-c5a3-7a2c-98f6-61a417f20675'::uuid,
        '019e463e-d52e-7922-ae9b-8d1323aee3d3'::uuid
    ]
)
ON CONFLICT (permit_category)
DO UPDATE
SET approval_line = EXCLUDED.approval_line;