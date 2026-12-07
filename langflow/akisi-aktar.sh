#!/usr/bin/env bash
# langflow/siparis-asistani.json yedeğini çalışan Langflow'a içe aktarır (elle "Import" yerine).
# Gerekli: .env içinde LANGFLOW_API_KEY. Kullanım:  ./langflow/akisi-aktar.sh
# Aktarımdan sonra Langflow'da OpenAI kutusunun ve Mongo kutularının gizli alanlarını (api_key, sifre) yeniden gir:
# yedek dosyada bilerek boştur.
set -euo pipefail
cd "$(dirname "$0")/.."
set -a; . ./.env; set +a
curl -fsS -X POST "http://localhost:7860/api/v1/flows/upload/" \
  -H "x-api-key: ${LANGFLOW_API_KEY}" \
  -F "file=@langflow/siparis-asistani.json;type=application/json" >/dev/null
echo "Akış içe aktarıldı. Yeni akış kimliğini Langflow adres çubuğundan al ve LANGFLOW_FLOW_ID'e yaz."
