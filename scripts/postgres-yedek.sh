#!/usr/bin/env bash
# PostgreSQL (projemdb) yedeği. Kullanım:  ./scripts/postgres-yedek.sh
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p yedekler
dosya="yedekler/projemdb-$(date +%Y%m%d-%H%M%S).sql.gz"
docker exec siparislab-db pg_dump -U postgres projemdb | gzip > "$dosya"
echo "Yedek alındı: $dosya"
# Geri yükleme:  gunzip -c yedekler/<dosya> | docker exec -i siparislab-db psql -U postgres projemdb
