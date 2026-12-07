#!/usr/bin/env bash
# MongoDB (sohbet notları + Langflow mesajları) yedeği. Kullanım:  ./scripts/mongo-yedek.sh
# Şifre .env dosyasından (MONGO_PASSWORD) okunur, ekrana yazılmaz.
set -euo pipefail
cd "$(dirname "$0")/.."
set -a; . ./.env; set +a
mkdir -p yedekler
dosya="yedekler/mongo-$(date +%Y%m%d-%H%M%S).archive.gz"
docker exec siparislab-mongo mongodump --username siparislab --password "$MONGO_PASSWORD" \
  --authenticationDatabase admin --db siparislab_chat --archive --gzip > "$dosya"
echo "Yedek alındı: $dosya"
# Geri yükleme:  docker exec -i siparislab-mongo mongorestore --username siparislab --password "$MONGO_PASSWORD" \
#                  --authenticationDatabase admin --archive --gzip --drop < yedekler/<dosya>
