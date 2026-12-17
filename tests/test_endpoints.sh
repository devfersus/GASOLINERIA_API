#!/bin/bash
BASE="http://localhost:5190"

# Login
RESP=$(curl -s "$BASE/api/v1/auth/login" -H "Content-Type: application/json" -d '{"alias":"admin","password":"admin123"}')
TOKEN=$(echo "$RESP" | python3 -c "import sys,json; print(json.load(sys.stdin)['token'])" 2>/dev/null)

if [ -z "$TOKEN" ]; then
  echo "FAIL: Could not get token"
  echo "Response: $RESP"
  exit 1
fi
echo "LOGIN OK - Token obtained"
echo ""

AUTH="Authorization: Bearer $TOKEN"

# === GET LISTING ENDPOINTS ===
echo "=== GET LISTING ENDPOINTS ==="
test_get() {
  local name=$1
  local path=$2
  local code=$(curl -s -o /tmp/resp_body.json -w "%{http_code}" "$BASE$path" -H "$AUTH")
  if [ "$code" = "200" ]; then
    echo "  $name: $code OK"
  else
    echo "  $name: $code FAIL"
    head -c 200 /tmp/resp_body.json
    echo ""
  fi
}

test_get "Productos" "/api/v1/productos"
test_get "Stock" "/api/v1/inventario/stock"
test_get "Movimientos" "/api/v1/inventario/movimientos"
test_get "Equipos" "/api/v1/maquinaria/equipos"
test_get "Solicitudes" "/api/v1/solicitudes"
test_get "Salidas" "/api/v1/salidas"
test_get "Compras" "/api/v1/compras"
test_get "Requerimientos" "/api/v1/requerimientos"
test_get "Proveedores" "/api/v1/proveedores"
test_get "Trabajadores" "/api/v1/trabajadores"
test_get "Carpetas" "/api/v1/carpetas"
test_get "Mantenimientos" "/api/v1/maquinaria/mantenimientos"
test_get "Abastecimientos" "/api/v1/combustible/abastecimientos"
test_get "TanqueEstado" "/api/v1/combustible/tanques/estado"
echo ""

# === POST CREATE ENDPOINTS ===
echo "=== POST CREATE ENDPOINTS ==="
test_post() {
  local name=$1
  local path=$2
  local body=$3
  local code=$(curl -s -o /tmp/resp_body.json -w "%{http_code}" "$BASE$path" -H "$AUTH" -H "Content-Type: application/json" -d "$body")
  if [ "$code" = "200" ] || [ "$code" = "201" ]; then
    echo "  $name: $code OK"
    head -c 300 /tmp/resp_body.json
    echo ""
  else
    echo "  $name: $code FAIL"
    head -c 500 /tmp/resp_body.json
    echo ""
  fi
}

# Crear Solicitud
test_post "Crear Solicitud" "/api/v1/solicitudes" '{"carpetaId":1,"trabajadorId":1,"observacion":"Test solicitud","detalles":[{"productoId":148971,"cantidad":2,"observacion":"test"}]}'

# Crear Requerimiento
test_post "Crear Requerimiento" "/api/v1/requerimientos" '{"solicitanteId":1,"observacion":"Test requerimiento","detalles":[{"productoId":148971,"cantidad":5,"observacion":"test req"}]}'

# Registrar Salida
test_post "Registrar Salida" "/api/v1/salidas" '{"carpetaId":1,"trabajadorId":1,"observacion":"Test salida","detalles":[{"productoId":148971,"cantidad":1,"costoUnitario":10.50}],"usuarioId":57761}'

# Registrar Compra
test_post "Registrar Compra" "/api/v1/compras" '{"proveedorId":null,"observacion":"Test compra","detalles":[{"productoId":148971,"cantidad":10,"costoUnitario":5.00}],"usuarioId":57761}'

# Crear Equipo
test_post "Crear Equipo" "/api/v1/maquinaria/equipos" '{"codigo":"TEST-001","nombre":"Equipo Test","clase":"VEHICULO","tipo":"CAMIONETA","medida":"KM","lecturaActual":0,"intervaloMantenimiento":5000}'

echo ""
echo "=== DONE ==="
