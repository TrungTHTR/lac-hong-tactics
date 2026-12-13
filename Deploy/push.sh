#!/usr/bin/env bash
set -euo pipefail
[[ "$MAGICDNS" =~ ^[a-z0-9.-]+\.ts\.net$ && "$SSH_USER" =~ ^[a-z_][a-z0-9_-]*$ ]]
[[ "$GITHUB_SHA" =~ ^[a-f0-9]{40}$ ]]
umask 077
dir=$(mktemp -d)
trap 'rm -rf "$dir"' EXIT
printf '%s\n' "$SSH_PRIVATE_KEY" > "$dir/key"
printf '%s\n' "$SSH_KNOWN_HOSTS" > "$dir/hosts"
unset SSH_PRIVATE_KEY SSH_KNOWN_HOSTS
connect=(ssh -o BatchMode=yes -o ConnectTimeout=20 -o IdentitiesOnly=yes -o StrictHostKeyChecking=yes
         -o UserKnownHostsFile="$dir/hosts" -i "$dir/key" "$SSH_USER@$MAGICDNS")
"${connect[@]}" 'set -eu; test "$(uname -m)" = aarch64; docker compose version; mkdir -p ~/lac-hong'
docker save "lac-hong:$GITHUB_SHA" | gzip -1 | "${connect[@]}" 'docker load'
tar -C Deploy -cf - compose.yaml activate.sh | "${connect[@]}" 'tar -xf - -C ~/lac-hong'
"${connect[@]}" "cd ~/lac-hong && bash activate.sh $GITHUB_SHA $MAGICDNS"
curl --fail --silent --show-error --retry 3 --max-time 15 "https://$MAGICDNS/healthz"
