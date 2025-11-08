#!/bin/bash

# Impeller SDK Downloader
# Downloads Impeller release binaries from Google Cloud Storage
# URL pattern: https://storage.googleapis.com/flutter_infra_release/flutter/$FLUTTER_SHA/$PLATFORM_ARCH/impeller_sdk.zip
# (This was hacked together with Claude Code. - DA)

set -e

# Color output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
BASE_URL="https://storage.googleapis.com/flutter_infra_release/flutter"
ENGINE_REPO="https://github.com/flutter/flutter.git"
PLATFORMS=(
    "linux-arm64"
    "linux-x64"
    "windows-arm64"
    "windows-x64"
    "darwin-arm64"
    "darwin-x64"
    "android-arm64",
    "android-arm",
    "android-x86",
    "android-x64"
)

# Default output directory
OUTPUT_DIR="./impeller_downloads"

# Helper functions
print_info() {
    echo -e "${BLUE}INFO:${NC} $1"
}

print_success() {
    echo -e "${GREEN}SUCCESS:${NC} $1"
}

print_error() {
    echo -e "${RED}ERROR:${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}WARNING:${NC} $1"
}

usage() {
    cat << EOF
Usage: $0 <command> [options]

Commands:
    list [--limit N]           List available Flutter engine commit SHAs
    download <SHA> [options]   Download Impeller SDK for specific SHA
    latest [options]           Download Impeller SDK for the latest SHA

Download Options:
    --platform PLATFORM        Download specific platform (e.g., linux-x64)
    --all                      Download all platforms
    --output DIR               Output directory (default: ./impeller_downloads)
    --extract                  Extract files after download (default: false)
    --keep-zip                 Keep zip file after extraction (default: delete)

List Options:
    --limit N                  Limit number of SHAs to show (default: 10)

Supported Platforms:
    linux-arm64, linux-x64, windows-arm64, windows-x64,
    darwin-arm64, darwin-x64, android-arm64, android-arm, android-x86, android-x64

Examples:
    $0 list --limit 20
    $0 download 202506d686e317862d81548b8afcae9c9eecaa90 --platform linux-x64
    $0 download 202506d686e317862d81548b8afcae9c9eecaa90 --all --extract
    $0 latest --platform darwin-arm64 --extract

EOF
    exit 1
}

# List available engine commits
list_commits() {
    local limit="${1:-10}"

    print_info "Fetching Flutter engine commits..."

    if ! command -v git &> /dev/null; then
        print_error "git is not installed. Please install git to use this feature."
        exit 1
    fi

    echo ""
    echo "Latest Flutter Engine Commits:"
    echo "==============================="

    # Get commits from the engine repository
    git ls-remote "$ENGINE_REPO" HEAD | awk '{print $1}' | while read -r sha; do
        echo "$sha (HEAD)"
    done

    echo ""
    echo "Recent tagged releases:"
    git ls-remote --tags "$ENGINE_REPO" | grep -v '\^{}' | tail -n "$limit" | awk '{print $1 "\t" $2}' | sed 's|refs/tags/||' | while IFS=$'\t' read -r sha tag; do
        echo "$sha  ($tag)"
    done
}

# Get the latest engine commit SHA
get_latest_sha() {
    if ! command -v git &> /dev/null; then
        print_error "git is not installed. Please install git to use this feature."
        exit 1
    fi

    git ls-remote "$ENGINE_REPO" HEAD | awk '{print $1}'
}

# Check if a platform is valid
is_valid_platform() {
    local platform="$1"
    for p in "${PLATFORMS[@]}"; do
        if [[ "$p" == "$platform" ]]; then
            return 0
        fi
    done
    return 1
}

# Get library extension based on platform
get_lib_extension() {
    local platform="$1"
    case "$platform" in
        windows-*)
            echo "dll"
            ;;
        darwin-*)
            echo "dylib"
            ;;
        linux-*|android-*)
            echo "so"
            ;;
        *)
            echo "so"
            ;;
    esac
}

# Check if URL exists (returns 200 status)
check_url_exists() {
    local url="$1"
    local http_code

    http_code=$(curl -s -o /dev/null -w "%{http_code}" -I "$url")

    if [[ "$http_code" == "200" ]]; then
        return 0
    else
        return 1
    fi
}

# Download Impeller SDK for a specific platform
download_platform() {
    local sha="$1"
    local platform="$2"
    local output_dir="$3"
    local extract="${4:-false}"
    local keep_zip="${5:-false}"

    local url="${BASE_URL}/${sha}/${platform}/impeller_sdk.zip"
    local platform_dir="${output_dir}/${platform}"
    local zip_file="${platform_dir}/impeller_sdk.zip"

    # Create output directory
    mkdir -p "$platform_dir"

    print_info "Checking availability: ${platform}"

    # Check if URL exists
    if ! check_url_exists "$url"; then
        print_error "SDK not available for ${platform} at SHA ${sha}"
        print_error "URL: $url"
        return 1
    fi

    print_info "Downloading ${platform}..."

    # Download the file
    if curl -f -L "$url" -o "$zip_file" --progress-bar; then
        local file_size=$(du -h "$zip_file" | cut -f1)
        print_success "Downloaded ${platform} (${file_size})"

        # Extract if requested
        if [[ "$extract" == "true" ]]; then
            print_info "Extracting ${platform}..."

            if unzip -q "$zip_file" -d "$platform_dir"; then
                print_success "Extracted to ${platform_dir}"

                # Show extracted files
                local lib_ext=$(get_lib_extension "$platform")
                if [[ -f "${platform_dir}/include/impeller.h" ]]; then
                    print_info "  - include/impeller.h"
                fi
                if [[ -f "${platform_dir}/lib/impeller.${lib_ext}" ]] || [[ -f "${platform_dir}/lib/libimpeller.${lib_ext}" ]]; then
                    print_info "  - lib/impeller.${lib_ext}"
                fi

                # Remove zip if not keeping
                if [[ "$keep_zip" != "true" ]]; then
                    rm "$zip_file"
                    print_info "Removed zip file"
                fi
            else
                print_error "Failed to extract ${platform}"
                return 1
            fi
        fi

        return 0
    else
        print_error "Failed to download ${platform}"
        print_error "URL: $url"
        return 1
    fi
}

# Download for all platforms
download_all_platforms() {
    local sha="$1"
    local output_dir="$2"
    local extract="$3"
    local keep_zip="$4"

    local success_count=0
    local fail_count=0

    print_info "Downloading all platforms for SHA: ${sha}"
    echo ""

    for platform in "${PLATFORMS[@]}"; do
        if download_platform "$sha" "$platform" "$output_dir" "$extract" "$keep_zip"; then
            ((success_count++))
        else
            ((fail_count++))
        fi
        echo ""
    done

    echo "==============================="
    print_success "Successfully downloaded: ${success_count} platforms"
    if [[ $fail_count -gt 0 ]]; then
        print_warning "Failed downloads: ${fail_count} platforms"
    fi
}

# Main command handling
main() {
    if [[ $# -eq 0 ]]; then
        usage
    fi

    local command="$1"
    shift

    case "$command" in
        list)
            local limit=10
            while [[ $# -gt 0 ]]; do
                case "$1" in
                    --limit)
                        limit="$2"
                        shift 2
                        ;;
                    *)
                        print_error "Unknown option: $1"
                        usage
                        ;;
                esac
            done
            list_commits "$limit"
            ;;

        download)
            if [[ $# -eq 0 ]]; then
                print_error "SHA is required for download command"
                usage
            fi

            local sha="$1"
            shift

            local platform=""
            local download_all=false
            local extract=false
            local keep_zip=false
            local output_dir="$OUTPUT_DIR"

            while [[ $# -gt 0 ]]; do
                case "$1" in
                    --platform)
                        platform="$2"
                        if ! is_valid_platform "$platform"; then
                            print_error "Invalid platform: $platform"
                            echo "Valid platforms: ${PLATFORMS[*]}"
                            exit 1
                        fi
                        shift 2
                        ;;
                    --all)
                        download_all=true
                        shift
                        ;;
                    --output)
                        output_dir="$2"
                        shift 2
                        ;;
                    --extract)
                        extract=true
                        shift
                        ;;
                    --keep-zip)
                        keep_zip=true
                        shift
                        ;;
                    *)
                        print_error "Unknown option: $1"
                        usage
                        ;;
                esac
            done

            if [[ -z "$platform" && "$download_all" != "true" ]]; then
                print_error "Either --platform or --all must be specified"
                usage
            fi

            if [[ -n "$platform" && "$download_all" == "true" ]]; then
                print_error "Cannot specify both --platform and --all"
                usage
            fi

            if [[ "$download_all" == "true" ]]; then
                download_all_platforms "$sha" "$output_dir" "$extract" "$keep_zip"
            else
                download_platform "$sha" "$platform" "$output_dir" "$extract" "$keep_zip"
            fi
            ;;

        latest)
            local platform=""
            local download_all=false
            local extract=false
            local keep_zip=false
            local output_dir="$OUTPUT_DIR"

            while [[ $# -gt 0 ]]; do
                case "$1" in
                    --platform)
                        platform="$2"
                        if ! is_valid_platform "$platform"; then
                            print_error "Invalid platform: $platform"
                            echo "Valid platforms: ${PLATFORMS[*]}"
                            exit 1
                        fi
                        shift 2
                        ;;
                    --all)
                        download_all=true
                        shift
                        ;;
                    --output)
                        output_dir="$2"
                        shift 2
                        ;;
                    --extract)
                        extract=true
                        shift
                        ;;
                    --keep-zip)
                        keep_zip=true
                        shift
                        ;;
                    *)
                        print_error "Unknown option: $1"
                        usage
                        ;;
                esac
            done

            if [[ -z "$platform" && "$download_all" != "true" ]]; then
                print_error "Either --platform or --all must be specified"
                usage
            fi

            if [[ -n "$platform" && "$download_all" == "true" ]]; then
                print_error "Cannot specify both --platform and --all"
                usage
            fi

            print_info "Fetching latest engine commit SHA..."
            local sha=$(get_latest_sha)
            print_success "Latest SHA: ${sha}"
            echo ""

            if [[ "$download_all" == "true" ]]; then
                download_all_platforms "$sha" "$output_dir" "$extract" "$keep_zip"
            else
                download_platform "$sha" "$platform" "$output_dir" "$extract" "$keep_zip"
            fi
            ;;

        *)
            print_error "Unknown command: $command"
            usage
            ;;
    esac
}

# Run main function
main "$@"