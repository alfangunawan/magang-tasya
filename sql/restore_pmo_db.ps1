# ─── Config ───────────────────────────────────────────────────────────────────
$DB_USER           = "admin"
$DB_NAME           = "pmo-ms-db-dev"
$DUMP_PREFIX       = "pmo-ms-db-prod_"
$LOCAL_DUMP_DIR    = "."
$CONTAINER_NAME    = "pmo-ms-psql"
$CONTAINER_DUMP_DIR = "/tmp"
# ──────────────────────────────────────────────────────────────────────────────

function Log  { param($msg) Write-Host "[$([datetime]::Now.ToString('yyyy-MM-dd HH:mm:ss'))] $msg" }
function Warn { param($msg) Write-Host "[$([datetime]::Now.ToString('yyyy-MM-dd HH:mm:ss'))] WARN:  $msg" -ForegroundColor Yellow }
function Err  { param($msg) Write-Host "[$([datetime]::Now.ToString('yyyy-MM-dd HH:mm:ss'))] ERROR: $msg" -ForegroundColor Red }

# ── Step 1: Find the latest local dump & copy into container ──────────────────
$localDump = Get-ChildItem -Path $LOCAL_DUMP_DIR -Filter "${DUMP_PREFIX}*.dump" -File |
             Sort-Object LastWriteTime -Descending |
             Select-Object -First 1

if ($null -eq $localDump) {
    Warn "No local dump file found in '${LOCAL_DUMP_DIR}'. Skipping docker cp."
} else {
    Log "Found local dump file: $($localDump.FullName)"
    Log "Copying '$($localDump.Name)' into container '${CONTAINER_NAME}:${CONTAINER_DUMP_DIR}' ..."
    docker cp $localDump.FullName "${CONTAINER_NAME}:${CONTAINER_DUMP_DIR}"
    if ($LASTEXITCODE -ne 0) {
        Err "docker cp failed. Aborting."
        exit 1
    }
    Log "Copy complete."
}

# ── Step 2: Resolve the latest dump inside the container ──────────────────────
$containerDumpPath = docker exec $CONTAINER_NAME `
    bash -c "ls -t ${CONTAINER_DUMP_DIR}/${DUMP_PREFIX}*.dump 2>/dev/null | head -1"

if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($containerDumpPath)) {
    Err "No dump file matching '${DUMP_PREFIX}*.dump' found in container '${CONTAINER_NAME}:${CONTAINER_DUMP_DIR}'. Aborting."
    exit 1
}

$containerDumpPath = $containerDumpPath.Trim()
Log "Using dump file inside container: $containerDumpPath"

# ── Step 3: Drop schema ────────────────────────────────────────────────────────
Log "Dropping schema: pmo_ms (CASCADE)"
docker exec $CONTAINER_NAME `
    psql --username=$DB_USER --dbname=$DB_NAME --command="DROP SCHEMA IF EXISTS pmo_ms CASCADE;"

if ($LASTEXITCODE -ne 0) {
    Err "Failed to drop schema. Aborting."
    exit 1
}

# ── Step 4: Restore ────────────────────────────────────────────────────────────
Log "Restoring into database: $DB_NAME (user: $DB_USER)"
docker exec $CONTAINER_NAME `
    pg_restore `
        --username=$DB_USER `
        --dbname=$DB_NAME `
        --clean `
        --if-exists `
        --no-owner `
        --no-privileges `
        --verbose `
        $containerDumpPath

if ($LASTEXITCODE -ne 0) {
    Err "pg_restore failed."
    exit 1
}

Log "Restore completed successfully."