#!/usr/bin/env bash
# Run on a dedicated Linux ARM64 host, from the directory containing compose.yaml.
set -euo pipefail
export VERSION="${1:?commit required}" MAGICDNS="${2:?MagicDNS FQDN required}"
[[ "$VERSION" =~ ^[a-f0-9]{40}$ && "$MAGICDNS" =~ ^[a-z0-9.-]+\.ts\.net$ ]]
[[ "$(uname -m)" == aarch64 ]]
[[ "$(docker image inspect --format '{{.Architecture}}' "lac-hong:$VERSION")" == arm64 ]]
docker compose config -q
exec 9>.deploy.lock
flock -n 9
previous=$(cat current 2>/dev/null || true)
healthy() {
    for attempt in {1..30}; do
        if curl --silent --fail --max-time 3 -H "Host: $MAGICDNS" http://127.0.0.1:8766/healthz | grep -q '"ok"'; then
            return 0
        fi
        sleep 2
    done
    return 1
}
if docker compose up -d --no-build --pull never && healthy; then
    printf '%s\n' "$VERSION" > current.tmp
    mv current.tmp current
    cp compose.yaml current.yaml
    echo "Ready: $VERSION"
else
    echo "Health check failed" >&2
    docker compose logs --tail 30 rooms >&2 || true
    if [[ "$previous" =~ ^[a-f0-9]{40}$ && -f current.yaml ]]; then
        export VERSION="$previous"
        docker compose -f current.yaml up -d --no-build --pull never
        healthy
        echo "Restored $previous" >&2
    fi
    exit 1
fi
