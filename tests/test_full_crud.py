import urllib.request
import urllib.error
import json
import sys

BASE = "http://localhost:5190"
PASS = 0
FAIL = 0

def req(method, path, body=None, token=None):
    url = BASE + path
    headers = {}
    if token:
        headers["Authorization"] = f"Bearer {token}"
    if body is not None:
        headers["Content-Type"] = "application/json"
        data = json.dumps(body).encode()
    else:
        data = None
    r = urllib.request.Request(url, data=data, headers=headers, method=method)
    try:
        resp = urllib.request.urlopen(r)
        return resp.status, resp.read().decode()
    except urllib.error.HTTPError as e:
        return e.code, e.read().decode()

def check(name, code, body, expected_codes=(200,201)):
    global PASS, FAIL
    ok = code in expected_codes
    status = "PASS" if ok else "FAIL"
    if ok:
        PASS += 1
    else:
        FAIL += 1
    print(f"  [{status}] {name:40s} -> {code}")
    if not ok:
        print(f"         {body[:400]}")
    return ok

# ============= LOGIN =============
code, body = req("POST", "/api/v1/auth/login", {"alias": "admin", "password": "admin123"})
data = json.loads(body)
TOKEN = data["token"]
UID = data["usuarioId"]
print(f"LOGIN OK - userId={UID}, role={data['rolFuncional']}")
print()

# ============= GET LISTING ENDPOINTS =============
print("=" * 60)
print("GET LISTING ENDPOINTS")
print("=" * 60)

get_endpoints = [
    ("Productos", "/api/v1/productos"),
    ("Stock", "/api/v1/inventario/stock"),
    ("Movimientos", "/api/v1/inventario/movimientos"),
    ("Equipos", "/api/v1/equipos/"),
    ("Solicitudes", "/api/v1/solicitudes"),
    ("Salidas", "/api/v1/salidas"),
    ("Compras", "/api/v1/compras"),
    ("Requerimientos", "/api/v1/requerimientos"),
    ("Proveedores", "/api/v1/personas/proveedores/"),
    ("Trabajadores", "/api/v1/personas/trabajadores/"),
    ("Carpetas", "/api/v1/personas/carpetas/"),
    ("Mantenimientos", "/api/v1/mantenimientos/"),
    ("Abastecimientos", "/api/v1/combustible/abastecimientos"),
    ("TanqueEstado", "/api/v1/combustible/tanques"),
]

for name, path in get_endpoints:
    code, body = req("GET", path, token=TOKEN)
    check(f"GET {name}", code, body)

print()

# ============= GET BY ID =============
print("=" * 60)
print("GET BY ID ENDPOINTS")
print("=" * 60)

code, body = req("GET", "/api/v1/productos/148971", token=TOKEN)
check("GET Producto/148971", code, body)

code, body = req("GET", "/api/v1/inventario/movimientos?productoId=148971", token=TOKEN)
check("GET Movimientos/producto=148971", code, body)

code, body = req("GET", "/api/v1/solicitudes/1", token=TOKEN)
# Might be 404 if no solicitud 1 exists, that's expected
check("GET Solicitud/1", code, body, expected_codes=(200, 404))

print()

# ============= POST CREATE ENDPOINTS =============
print("=" * 60)
print("POST CREATE ENDPOINTS")
print("=" * 60)

# -- Crear Solicitud (trabajadorId=1 exists in seed) --
code, body = req("POST", "/api/v1/solicitudes/", {
    "carpetaId": 1,
    "trabajadorId": 1,
    "observacion": "Test solicitud API",
    "detalles": [{"productoId": 148971, "cantidad": 2, "observacion": "test item"}]
}, TOKEN)
check("POST Crear Solicitud", code, body)

# -- Crear Requerimiento (use UID=57761 for valid usuario_solicita_id) --
code, body = req("POST", "/api/v1/requerimientos/", {
    "solicitanteId": UID,
    "observacion": "Test requerimiento API",
    "detalles": [{"productoId": 148971, "cantidad": 5, "observacion": "test req item"}]
}, TOKEN)
check("POST Crear Requerimiento", code, body)

# -- Registrar Compra (proveedorId null) --
code, body = req("POST", "/api/v1/compras/", {
    "proveedorId": None,
    "requerimientoId": None,
    "numeroFactura": "F001-00001",
    "observacion": "Test compra API",
    "detalles": [{"productoId": 148971, "cantidad": 10, "costoUnitario": 5.00}],
    "usuarioId": UID
}, TOKEN)
check("POST Registrar Compra", code, body)

# -- Registrar Compra con proveedor --
code, body = req("POST", "/api/v1/compras/", {
    "proveedorId": 1,
    "requerimientoId": None,
    "numeroFactura": "F001-00002",
    "observacion": "Test compra con proveedor",
    "detalles": [{"productoId": 148971, "cantidad": 5, "costoUnitario": 8.00}],
    "usuarioId": UID
}, TOKEN)
check("POST Registrar Compra (con proveedor)", code, body)

# -- Registrar Salida --
code, body = req("POST", "/api/v1/salidas/", {
    "carpetaId": 1,
    "trabajadorId": 1,
    "observacion": "Test salida API",
    "detalles": [{"productoId": 148971, "cantidad": 1, "costoUnitario": 10.50}],
    "usuarioId": UID
}, TOKEN)
check("POST Registrar Salida", code, body)

# -- Crear Equipo --
code, body = req("POST", "/api/v1/equipos/", {
    "codigo": "TEST-CRUD-001",
    "nombre": "Equipo CRUD Test",
    "clase": "VEHICULO",
    "tipo": "CAMIONETA",
    "medida": "KM",
    "lecturaActual": 0,
    "intervaloMantenimiento": 5000
}, TOKEN)
check("POST Crear Equipo", code, body)

# -- Crear Proveedor --
code, body = req("POST", "/api/v1/personas/proveedores/", {
    "razonSocial": "Proveedor CRUD Test",
    "ruc": "20111222333",
    "direccion": "Av Test 123",
    "telefono": "999888777"
}, TOKEN)
check("POST Crear Proveedor", code, body)

# -- Crear Trabajador --
code, body = req("POST", "/api/v1/personas/trabajadores/", {
    "nombre": "Juan CRUD Test",
    "dni": "77665544",
    "cargo": "Operador",
    "carpetaId": 1
}, TOKEN)
check("POST Crear Trabajador", code, body)

# -- Crear Carpeta --
code, body = req("POST", "/api/v1/personas/carpetas/", {
    "nombre": "Carpeta CRUD Test"
}, TOKEN)
check("POST Crear Carpeta", code, body)

# -- Registrar Entrada (inventario) --
code, body = req("POST", "/api/v1/inventario/entradas", {
    "productoId": 148971,
    "cantidad": 20,
    "costoUnitario": 3.50,
    "observacion": "Entrada test API",
    "usuarioId": UID
}, TOKEN)
check("POST Registrar Entrada", code, body)

print()

# ============= PUT UPDATE ENDPOINTS =============
print("=" * 60)
print("PUT UPDATE ENDPOINTS")
print("=" * 60)

# -- Actualizar Producto --
code, body = req("PUT", "/api/v1/productos/148971", {
    "nombre": "Producto Test Updated",
    "codigo": "PROD-TEST-001",
    "costo": 10.00,
    "precio": 15.00,
    "unidadMedidaId": 1,
    "categoriaId": 1,
    "controlStock": True,
    "activo": True
}, TOKEN)
check("PUT Actualizar Producto/148971", code, body)

# -- Actualizar Equipo (need a valid equipo id) --
code, body = req("PUT", "/api/v1/equipos/1", {
    "codigo": "EQ-UPD-001",
    "nombre": "Equipo Actualizado",
    "clase": "VEHICULO",
    "tipo": "CAMIONETA",
    "medida": "KM",
    "lecturaActual": 100,
    "intervaloMantenimiento": 5000
}, TOKEN)
check("PUT Actualizar Equipo/1", code, body)

# -- Actualizar Trabajador --
code, body = req("PUT", "/api/v1/personas/trabajadores/1", {
    "nombre": "Trabajador Actualizado",
    "dni": "12345678",
    "cargo": "Supervisor",
    "carpetaId": 1
}, TOKEN)
check("PUT Actualizar Trabajador/1", code, body)

# -- Actualizar Carpeta --
code, body = req("PUT", "/api/v1/personas/carpetas/1", {
    "nombre": "ADONAI Actualizada"
}, TOKEN)
check("PUT Actualizar Carpeta/1", code, body)

print()

# ============= TRANSICIONES (SOLICITUD) =============
print("=" * 60)
print("SOLICITUD STATE TRANSITIONS")
print("=" * 60)

# Get the latest solicitud
code, body = req("GET", "/api/v1/solicitudes?estado=PENDIENTE", token=TOKEN)
if code == 200:
    data = json.loads(body)
    items = data.get("items", [])
    if items:
        sol_id = items[0]["id"]
        print(f"  Found PENDIENTE solicitud: {sol_id}")

        # Aceptar
        code, body = req("POST", f"/api/v1/solicitudes/{sol_id}/transicion", {
            "accion": "Aceptar",
            "usuarioId": UID
        }, TOKEN)
        check(f"POST Aceptar Solicitud/{sol_id}", code, body)

        # Aprobar
        code, body = req("POST", f"/api/v1/solicitudes/{sol_id}/transicion", {
            "accion": "Aprobar",
            "usuarioId": UID
        }, TOKEN)
        check(f"POST Aprobar Solicitud/{sol_id}", code, body)
    else:
        print("  No PENDIENTE solicitudes found, skipping transitions")
else:
    print(f"  Could not list solicitudes: {code}")

print()

# ============= DELETE/ANULAR ENDPOINTS =============
print("=" * 60)
print("DELETE/ANULAR ENDPOINTS")
print("=" * 60)

# Get latest salida to anular
code, body = req("GET", "/api/v1/salidas", token=TOKEN)
if code == 200:
    data = json.loads(body)
    items = data.get("items", [])
    activas = [i for i in items if not i.get("anulada", True) and i.get("estado") == "ACTIVA"]
    if activas:
        sal_id = activas[-1]["id"]
        code, body = req("DELETE", f"/api/v1/salidas/{sal_id}", token=TOKEN)
        check(f"DELETE Anular Salida/{sal_id}", code, body)
    else:
        print("  No active salidas to anular")

print()

# ============= SUMMARY =============
print("=" * 60)
total = PASS + FAIL
print(f"RESULTS: {PASS}/{total} passed, {FAIL} failed")
print("=" * 60)
