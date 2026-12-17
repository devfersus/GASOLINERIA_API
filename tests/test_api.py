import urllib.request
import urllib.error
import json
import sys

BASE = "http://localhost:5190"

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
        code = resp.status
        body_text = resp.read().decode()
        return code, body_text
    except urllib.error.HTTPError as e:
        body_text = e.read().decode()
        return e.code, body_text

# Login
code, body = req("POST", "/api/v1/auth/login", {"alias": "admin", "password": "admin123"})
if code != 200:
    print(f"LOGIN FAILED: {code}")
    print(body[:300])
    sys.exit(1)

data = json.loads(body)
TOKEN = data["token"]
print(f"LOGIN OK - userId={data['usuarioId']}, role={data['rolFuncional']}")
print()

# === GET LISTING ENDPOINTS ===
print("=== GET LISTING ENDPOINTS ===")
get_endpoints = [
    ("Productos", "/api/v1/productos"),
    ("Stock", "/api/v1/inventario/stock"),
    ("Movimientos", "/api/v1/inventario/movimientos"),
    ("Equipos", "/api/v1/maquinaria/equipos"),
    ("Solicitudes", "/api/v1/solicitudes"),
    ("Salidas", "/api/v1/salidas"),
    ("Compras", "/api/v1/compras"),
    ("Requerimientos", "/api/v1/requerimientos"),
    ("Proveedores", "/api/v1/proveedores"),
    ("Trabajadores", "/api/v1/trabajadores"),
    ("Carpetas", "/api/v1/carpetas"),
    ("Mantenimientos", "/api/v1/maquinaria/mantenimientos"),
    ("Abastecimientos", "/api/v1/combustible/abastecimientos"),
    ("TanqueEstado", "/api/v1/combustible/tanques/estado"),
]

for name, path in get_endpoints:
    code, body = req("GET", path, token=TOKEN)
    status = "OK" if code == 200 else "FAIL"
    extra = ""
    if code != 200:
        extra = f" - {body[:200]}"
    print(f"  {name:20s} {code} {status}{extra}")

print()

# === GET BY ID ENDPOINTS ===
print("=== GET BY ID ENDPOINTS ===")
get_id_endpoints = [
    ("Producto/148971", "/api/v1/productos/148971"),
    ("Movimientos/148971", "/api/v1/inventario/movimientos?productoId=148971"),
]
for name, path in get_id_endpoints:
    code, body = req("GET", path, token=TOKEN)
    status = "OK" if code == 200 else "FAIL"
    extra = ""
    if code != 200:
        extra = f" - {body[:200]}"
    print(f"  {name:20s} {code} {status}{extra}")

print()

# === POST CREATE ENDPOINTS ===
print("=== POST CREATE ENDPOINTS ===")

# Crear Solicitud
code, body = req("POST", "/api/v1/solicitudes", {
    "carpetaId": 1,
    "trabajadorId": 1,
    "observacion": "Test solicitud API",
    "detalles": [{"productoId": 148971, "cantidad": 2, "observacion": "test item"}]
}, TOKEN)
print(f"  {'Crear Solicitud':20s} {code} {'OK' if code in (200,201) else 'FAIL'}")
if code not in (200, 201):
    print(f"    {body[:500]}")

# Crear Requerimiento
code, body = req("POST", "/api/v1/requerimientos", {
    "solicitanteId": 1,
    "observacion": "Test requerimiento API",
    "detalles": [{"productoId": 148971, "cantidad": 5, "observacion": "test req"}]
}, TOKEN)
print(f"  {'Crear Requerimiento':20s} {code} {'OK' if code in (200,201) else 'FAIL'}")
if code not in (200, 201):
    print(f"    {body[:500]}")

# Registrar Salida
code, body = req("POST", "/api/v1/salidas", {
    "carpetaId": 1,
    "trabajadorId": 1,
    "observacion": "Test salida API",
    "detalles": [{"productoId": 148971, "cantidad": 1, "costoUnitario": 10.50}],
    "usuarioId": 57761
}, TOKEN)
print(f"  {'Registrar Salida':20s} {code} {'OK' if code in (200,201) else 'FAIL'}")
if code not in (200, 201):
    print(f"    {body[:500]}")

# Registrar Compra
code, body = req("POST", "/api/v1/compras", {
    "proveedorId": None,
    "observacion": "Test compra API",
    "detalles": [{"productoId": 148971, "cantidad": 10, "costoUnitario": 5.00}],
    "usuarioId": 57761
}, TOKEN)
print(f"  {'Registrar Compra':20s} {code} {'OK' if code in (200,201) else 'FAIL'}")
if code not in (200, 201):
    print(f"    {body[:500]}")

# Crear Equipo
code, body = req("POST", "/api/v1/maquinaria/equipos", {
    "codigo": "TEST-API-001",
    "nombre": "Equipo Test API",
    "clase": "VEHICULO",
    "tipo": "CAMIONETA",
    "medida": "KM",
    "lecturaActual": 0,
    "intervaloMantenimiento": 5000
}, TOKEN)
print(f"  {'Crear Equipo':20s} {code} {'OK' if code in (200,201) else 'FAIL'}")
if code not in (200, 201):
    print(f"    {body[:500]}")

# Crear Proveedor
code, body = req("POST", "/api/v1/proveedores", {
    "razonSocial": "Proveedor Test API",
    "ruc": "20123456789",
    "direccion": "Av. Test 123",
    "telefono": "999888777"
}, TOKEN)
print(f"  {'Crear Proveedor':20s} {code} {'OK' if code in (200,201) else 'FAIL'}")
if code not in (200, 201):
    print(f"    {body[:500]}")

# Crear Trabajador
code, body = req("POST", "/api/v1/trabajadores", {
    "nombre": "Juan",
    "apellido": "Test API",
    "dni": "99887766",
    "cargo": "Operador",
    "carpetaId": 1
}, TOKEN)
print(f"  {'Crear Trabajador':20s} {code} {'OK' if code in (200,201) else 'FAIL'}")
if code not in (200, 201):
    print(f"    {body[:500]}")

# Crear Carpeta
code, body = req("POST", "/api/v1/carpetas", {
    "nombre": "Carpeta Test API",
    "descripcion": "Test"
}, TOKEN)
print(f"  {'Crear Carpeta':20s} {code} {'OK' if code in (200,201) else 'FAIL'}")
if code not in (200, 201):
    print(f"    {body[:500]}")

print()
print("=== TESTS COMPLETE ===")
