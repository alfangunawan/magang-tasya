#!/usr/bin/env bash

# =====================================================
# DEFAULTS
# =====================================================

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

CSPROJ_PATH="${1:-$SCRIPT_DIR/src/Persada.Pmo.ManagedService.WebApp/Persada.Pmo.ManagedService.WebApp.csproj}"
DOCKERFILE_PATH="${2:-$SCRIPT_DIR/src/Persada.Pmo.ManagedService.WebApp/Dockerfile}"
IMAGE_NAME="${3:-persada-pmo-managed-service}"
REGISTRY="${4:-ghcr.io/persada-itdev/persada-pmo-managed-service}"

MAIN_BRANCH="main"

# =====================================================
# SAFETY
# =====================================================

set -euo pipefail

# =====================================================
# FUNCTIONS
# =====================================================

assert_command() {
    local name="$1"

    if ! command -v "$name" &>/dev/null; then
        echo "ERROR: $name is not installed or not in PATH." >&2
        exit 1
    fi
}

require_file() {
    local path="$1"

    if [[ ! -f "$path" ]]; then
        echo "ERROR: File not found: $path" >&2
        exit 1
    fi
}

ensure_git_clean() {
    if [[ -n "$(git status --porcelain)" ]]; then
        echo "ERROR: Git working tree is not clean." >&2
        echo "Commit or stash changes before running this script." >&2
        exit 1
    fi
}

ensure_version_node() {
    if ! grep -q '<Version>' "$CSPROJ_PATH"; then
        echo "WARNING: <Version> not found. Creating one."

        if ! grep -q '<PropertyGroup>' "$CSPROJ_PATH"; then
            echo "ERROR: No <PropertyGroup> found in csproj." >&2
            exit 1
        fi

        sed -i \
            's|<PropertyGroup>|<PropertyGroup>\n    <Version>0.0.0</Version>|1' \
            "$CSPROJ_PATH"
    fi
}

get_version() {
    grep -oP '(?<=<Version>)[^<]+' "$CSPROJ_PATH" | head -n1
}

update_version() {
    local new_version="$1"

    sed -i \
        "s|<Version>[^<]*</Version>|<Version>${new_version}</Version>|" \
        "$CSPROJ_PATH"
}

push_image() {
    local tag="$1"

    docker push "$tag"
}

git_checkout_main() {
    echo ""
    echo "=========================================="
    echo "CHECKOUT MAIN"
    echo "=========================================="

    git checkout "$MAIN_BRANCH"
}

git_pull_latest() {
    echo ""
    echo "=========================================="
    echo "GIT PULL"
    echo "=========================================="

    git pull origin "$MAIN_BRANCH"
}

docker_build() {
    echo ""
    echo "=========================================="
    echo "BUILD"
    echo "=========================================="

    docker build \
        -f "$DOCKERFILE_PATH" \
        -t "${IMAGE_NAME}:${NEW_VERSION}" \
        .
}

docker_tag() {
    echo ""
    echo "=========================================="
    echo "TAG"
    echo "=========================================="

    docker tag \
        "${IMAGE_NAME}:${NEW_VERSION}" \
        "${REGISTRY}:${NEW_VERSION}"
}

docker_push() {
    echo ""
    echo "=========================================="
    echo "PUSH"
    echo "=========================================="

    if ! push_image "${REGISTRY}:${NEW_VERSION}"; then
        echo "WARNING: Push failed. Attempting docker login..." >&2

        docker login ghcr.io

        echo ""
        echo "=========================================="
        echo "PUSH (RETRY)"
        echo "=========================================="

        push_image "${REGISTRY}:${NEW_VERSION}"
    fi
}

git_commit_version() {
    echo ""
    echo "=========================================="
    echo "COMMIT VERSION"
    echo "=========================================="

    git add "$CSPROJ_PATH"

    git commit -m "chore: bump version"
}

git_push_commit() {
    echo ""
    echo "=========================================="
    echo "PUSH COMMIT"
    echo "=========================================="

    git push origin "$MAIN_BRANCH"
}

git_create_tag() {
    local tag_name="v${NEW_VERSION}"

    echo ""
    echo "=========================================="
    echo "CREATE TAG"
    echo "=========================================="

    if git rev-parse "$tag_name" >/dev/null 2>&1; then
        echo "ERROR: Tag already exists: $tag_name" >&2
        exit 1
    fi

    git tag "$tag_name"
}

git_push_tag() {
    local tag_name="v${NEW_VERSION}"

    echo ""
    echo "=========================================="
    echo "PUSH TAG"
    echo "=========================================="

    git push origin "$tag_name"
}

# =====================================================
# PRECHECKS
# =====================================================

assert_command "git"
assert_command "docker"

require_file "$CSPROJ_PATH"
require_file "$DOCKERFILE_PATH"

ensure_git_clean

# =====================================================
# STEP 1 - CHECKOUT MAIN
# =====================================================

git_checkout_main

# =====================================================
# STEP 2 - PULL LATEST
# =====================================================

git_pull_latest

# =====================================================
# VERSION
# =====================================================

ensure_version_node

CURRENT_VERSION="$(get_version)"

echo ""
echo "=========================================="
echo "VERSION"
echo "=========================================="

echo "Current version: $CURRENT_VERSION"
echo ""

read -rp "Enter new version: " NEW_VERSION

if [[ -z "${NEW_VERSION// }" ]]; then
    echo "ERROR: No version entered." >&2
    exit 1
fi

if [[ "$CURRENT_VERSION" == "$NEW_VERSION" ]]; then
    echo "ERROR: New version is same as current version." >&2
    exit 1
fi

echo ""
echo "Updating version to: $NEW_VERSION"

update_version "$NEW_VERSION"

# =====================================================
# STEP 3 - BUILD
# =====================================================

docker_build

# =====================================================
# STEP 4 - PUSH IMAGE
# =====================================================

docker_tag
docker_push

# =====================================================
# STEP 5 - COMMIT
# =====================================================

git_commit_version
git_push_commit

# =====================================================
# STEP 6 - TAG
# =====================================================

git_create_tag
git_push_tag

# =====================================================
# DONE
# =====================================================

echo ""
echo "=========================================="
echo "DONE"
echo "=========================================="

echo "Version : $NEW_VERSION"
echo "Image   : ${REGISTRY}:${NEW_VERSION}"
echo "Tag     : v${NEW_VERSION}"

echo ""
echo "Build and release completed successfully."