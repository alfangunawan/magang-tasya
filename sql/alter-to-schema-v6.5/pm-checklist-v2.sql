BEGIN;

-- =====================================================
-- 1. PLN INFO
-- =====================================================
UPDATE pmo_ms.pm_checklist
SET report_type_1 = 'yes/no'
WHERE step = 'P2TL POTENTIAL';

UPDATE pmo_ms.pm_checklist
SET step = 'DAYA PLN (220 x MCB CAPACITY x JUMLAH PHASE)'
WHERE step = 'PLN POWER';

INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('PLN INFO','VOLTAGE PLN N-G',3,'floating_point','photo','');

-- =====================================================
-- 2. PONDASI & KERANGKENG
-- =====================================================
INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('FOUNDATION & RBS SHELTER','KONDISI ATAP KERANGKENG',6,'ok/nok','photo','');

UPDATE pmo_ms.pm_checklist
SET
    step = CASE
        WHEN step = 'VIEW FOUNDATION & RBS SHELTER' THEN 'VIEW PONDASI RBS/SHELTER'
        WHEN step = 'FOUNDATION SIZE' THEN 'UKURAN PONDASI (m x m)'
        WHEN step = 'FOUNDATION CONDITION' THEN 'KONDISI PONDASI'
        WHEN step = 'PADLOCK CAGE' THEN 'KONDISI GEMBOK KERANGKENG'
        WHEN step = 'CAGE CONDITION' THEN 'KONDISI KERANGKENG'
        WHEN step = 'CAGE DOOR CONDITION' THEN 'KONDISI PINTU KERANGKENG'
        WHEN step = 'CAGE PAINT CONDITION' THEN 'KONDISI CAT KERANGKENG'
        WHEN step = 'CAGE DOOR HINGES CONDITION' THEN 'KONDISI ENGSEL PINTU KERANGKENG'
        WHEN step = 'CAGE RUST CONDITION' THEN 'APAKAH ADA KARAT PADA KERANGKENG?'
        ELSE step
    END,
    report_type_1 = CASE
        WHEN step = 'CAGE RUST CONDITION' THEN 'yes/no'
        ELSE report_type_1
    END
WHERE step IN (
    'VIEW FOUNDATION & RBS SHELTER',
    'FOUNDATION SIZE',
    'FOUNDATION CONDITION',
    'PADLOCK CAGE',
    'CAGE CONDITION',
    'CAGE DOOR CONDITION',
    'CAGE PAINT CONDITION',
    'CAGE DOOR HINGES CONDITION',
    'CAGE RUST CONDITION'
);

UPDATE pmo_ms.pm_checklist
SET is_deleted = TRUE
WHERE scope_section = 'FOUNDATION & RBS SHELTER'
  AND step IN (
    'CLEAN SITE',
    'CLEAN RACK',
    'MEASURE ROOM TEMPERATURE',
    'INDOOR LIGHTING',
    'OUTDOOR LIGHTING'
  );

UPDATE pmo_ms.pm_checklist
SET scope_section = 'PONDASI & KERANGKENG'
WHERE scope_section = 'FOUNDATION & RBS SHELTER';

-- =====================================================
-- 3. GENSET
-- =====================================================
INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('GENSET','GENSET CAPACITY',1,'text','photo',''),
('GENSET','GENSET BRAND / TYPE',1,'text','photo',''),
('GENSET','VIEW ATS (OPEN)',1,'text','photo',''),
('GENSET','VIEW ATS (CLOSE)',1,'text','photo',''),
('GENSET','MERK & TYPE ATS MODULE',1,'text','photo',''),
('GENSET','ARRESTER ATS',1,'ok/nok','photo','');

-- =====================================================
-- 4. POSISI NE
-- =====================================================
UPDATE pmo_ms.pm_checklist
SET is_deleted = TRUE
WHERE scope_section = 'POSISI NE'
  AND step IN ('NE POSITION','PUNCHLIST / FINDING');

-- =====================================================
-- 5. INVERTER
-- =====================================================
UPDATE pmo_ms.pm_checklist
SET is_deleted = TRUE
WHERE scope_section = 'INVERTER'
  AND step IN ('VIEW OF INVERTER','PUNCHLIST / FINDING');

-- =====================================================
-- 6. GROUNDING
-- =====================================================
UPDATE pmo_ms.pm_checklist
SET is_deleted = TRUE
WHERE scope_section = 'GROUNDING'
  AND step IN ('EGB FROM SHELTER (INDOOR ONLY)','IGB (INDOOR ONLY)');

-- =====================================================
-- 7. SHELTER
-- =====================================================
UPDATE pmo_ms.pm_checklist
SET step = 'DIMENSI (m x m)'
WHERE scope_section = 'SHELTER/RBS'
AND step = 'DIMENSION';

INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('SHELTER/RBS','GROUNDING BAR UTAMA SHELTER',3,'ok/nok','photo',''),
('SHELTER/RBS','UKUR GROUNDING BAR UTAMA SHELTER',3,'floating_point','photo',''),
('SHELTER/RBS','APAKAH ADA KEBOCORAN ATAP SHELTER?',3,'yes/no','',''),
('SHELTER/RBS','KONDISI ATAP SHELTER (PHOTO DARI ATAS)',3,'ok/nok','photo','');

UPDATE pmo_ms.pm_checklist
SET scope_section = 'SHELTER'
WHERE scope_section = 'SHELTER/RBS';

-- =====================================================
-- 8. OTB
-- =====================================================
UPDATE pmo_ms.pm_checklist
SET is_deleted = TRUE
WHERE scope_section = 'OTB'
  AND step IN (
    'VIEW PORT USED + LABEL 1',
    'VIEW PORT USED + LABEL 2',
    'VIEW PORT USED + LABEL 3'
  );

INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('OTB','JUMLAH OTB',6,'integer','',''),
('OTB','DIRECTION OTB',6,'text','photo',''),
('OTB','POSISI OTB',3,'rbs/shelter/wm','','');

-- =====================================================
-- 9. ROUTER
-- =====================================================
UPDATE pmo_ms.pm_checklist
SET is_deleted = TRUE
WHERE scope_section = 'ROUTER'
  AND step = 'MEASURE GROUNDING ROUTER';

INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('ROUTER','JUMLAH ROUTER',6,'integer','',''),
('ROUTER','SERIAL NUMBER ROUTER',6,'text','',''),
('ROUTER','POSISI ROUTER',6,'rbs/shelter/wm','','');

-- =====================================================
-- 10. RBS (RECTIFIER)
-- =====================================================
WITH expected(step) AS (
  VALUES
    ('VIEW DCPDB'), ('SURGE PROTECTION'), ('TYPE OF MODULE  RECTI'),
    ('MODULE CONDITION'), ('TYPE OF BATTERY BANK RECTI'),
    ('NO. OF BATTERY BANK'), ('DC LOAD RECTI 1'), ('DC LOAD RECTI 2'),
    ('DC VOLTAGE RECTI 1'), ('DC VOLTAGE RECTI 2'),
    ('CURRENT LOAD TO BATTERY'),
    ('BATTERY 1 TEST MEASUREMENT (USING BATTERY TESTER)'),
    ('BATTERY 1 TEST SOC'), ('BATTERY 1 TEST SOH'),
    ('BATTERY 2 TEST MEASUREMENT (USING BATTERY TESTER)'),
    ('BATTERY 2 TEST SOC'), ('BATTERY 2 TEST SOH'),
    ('ENVA DC LOW VOLTAGE'),
    ('ENVA RECTIFIER MAINS INPUT / PLN OFF'),
    ('ENVA RECTIFIER FAIL'), ('BATTERY CONDITION'),
    ('ENVA BATTERY NOT IN POSITION'), ('ENVA DOOR OPEN'),
    ('ENVA HIGH TEMP'), ('VIEW RACK OPEN (FRONT)'),
    ('VIEW RACK OPEN (BACK)'), ('EXHAUST FAN (BEFORE CLEANING)'),
    ('EXHAUST FAN (CLEANING PROCESS)'),
    ('EXHAUST FAN (AFTER CLEANING)'),
    ('VIEW GROUNDING RECTIFIER'), ('UKUR GROUNDING RECTIFIER')
)
UPDATE pmo_ms.pm_checklist p
SET is_deleted = TRUE
FROM expected e
WHERE p.step = e.step
  AND p.scope_section = 'RECTIFIER'
  AND p.is_deleted = FALSE;

INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
  ('RECTIFIER','VIEW RACK OPEN (FRONT) - RACK 1',6,'photo','',''),
  ('RECTIFIER','VIEW RACK OPEN (BACK) - RACK 1',6,'photo','',''),
  ('RECTIFIER','TEMPERATURE - RACK 1',1,'floating_point','photo',''),
  ('RECTIFIER','VIEW RACK OPEN (FRONT) - RACK 2',6,'photo','',''),
  ('RECTIFIER','VIEW RACK OPEN (BACK) - RACK 2',6,'photo','',''),
  ('RECTIFIER','TEMPERATURE - RACK 2',1,'floating_point','photo',''),
  ('RECTIFIER','EXHAUST FAN (BEFORE CLEANING) - RACK 1',3,'photo','',''),
  ('RECTIFIER','EXHAUST FAN (CLEANING PROCESS) - RACK 1',3,'photo','',''),
  ('RECTIFIER','EXHAUST FAN (AFTER CLEANING) - RACK 1',3,'photo','',''),
  ('RECTIFIER','VIEW GROUNDING BAR - RACK 1',3,'photo','',''),
  ('RECTIFIER','UKUR GROUNDING BAR - RACK 1',3,'floating_point','photo',''),
  ('RECTIFIER','EXHAUST FAN (BEFORE CLEANING) - RACK 2',3,'photo','',''),
  ('RECTIFIER','EXHAUST FAN (CLEANING PROCESS) - RACK 2',3,'photo','',''),
  ('RECTIFIER','EXHAUST FAN (AFTER CLEANING) - RACK 2',3,'photo','',''),
  ('RECTIFIER','VIEW GROUNDING BAR - RACK 2',3,'photo','',''),
  ('RECTIFIER','UKUR GROUNDING BAR - RACK 2',3,'floating_point','photo','');

UPDATE pmo_ms.pm_checklist
SET scope_section = 'RBS'
WHERE scope_section = 'RECTIFIER';

-- =====================================================
-- 11. UPS
-- =====================================================
INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('UPS','JUMLAH UPS',1,'integer','',''),
('UPS','MCB INPUT CAPACITY',1,'integer','photo',''),
('UPS','LOAD MCB INPUT',1,'floating_point','photo',''),
('UPS','LOKASI UPS',1,'rbs/shelter/wm','','');

-- =====================================================
-- 12. WALL MOUNT
-- =====================================================
INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('WALL MOUNT','JUMLAH WALL MOUNT',6,'integer','',''),
('WALL MOUNT','VIEW WALL MOUNT',1,'photo','','');

-- =====================================================
-- 13. OLT
-- =====================================================
INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('OLT','JUMLAH OLT',3,'integer','',''),
('OLT','MERK OLT',3,'text','photo',''),
('OLT','MODEL OLT',3,'text','photo',''),
('OLT','SERIAL NUMBER OLT',3,'text','photo',''),
('OLT','JUMLAH POWER SOURCE OLT',3,'integer','photo',''),
('OLT','POSISI OLT',3,'rbs/shelter/wm','','');

-- =====================================================
-- 14. PDU
-- =====================================================
INSERT INTO pmo_ms.pm_checklist
(scope_section, step, maintenance_cycle, report_type_1, report_type_2, report_type_3)
VALUES
('PDU PLN','JUMLAH PDU PLN',6,'integer','',''),
('PDU PLN','MCB CAPACITY PDU PLN',6,'integer','photo',''),
('PDU PLN','LOAD MCB PDU PLN',6,'floating_point','photo',''),
('PDU PLN','SISA SLOT PORT KOSONG PDU PLN',6,'floating_point','photo',''),
('PDU PLN','PUNCHLIST / FINDING',6,'text','',''),
('PDU UPS','JUMLAH PDU UPS',6,'integer','',''),
('PDU UPS','SISA SLOT PORT KOSONG PDU UPS',6,'integer','photo',''),
('PDU UPS','PUNCHLIST / FINDING',6,'text','','');

COMMIT;