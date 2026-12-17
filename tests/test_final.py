import urllib.request
import urllib.error
import json

BASE = "http://localhost:5190"
PASS = 0
FAIL = 0

def req(method, path, body=None, token=None):
    url = BASE + path
    headers = {}
    if token: headers["Authorization"] = f"Bearer {token}"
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

def check(name, code, body, expected_codes=(200, 201, 204)):
    global PASS, FAIL
    ok = code in expected_codes
    status = "PASS" if ok else "FAIL"
    if ok: PASS += 1
    else: FAIL += 1
    print(f"  [{status}] {name:45s} -> {code}")
    if not ok:
        print(f"         {body[:500]}")
    return ok

# ============= LOGIN =============
code, body = req("POST", "/api/v1/auth/login", {"alias": "admin", "password": "admin123"})
data = json.loads(body)
TOKEN = data["token"]
UID = data["usuarioId"]
print(f"LOGIN OK - userId={UID}, role={data['rolFuncional']}")
print()

# ============= GET LISTING ENDPOINTS (14 endpoints) =============
print("=" * 65)
print("GET LISTING ENDPOINTS")
print("=" * 65)
for name, path in [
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
]:
    code, body = req("GET", path, token=TOKEN)
    check(f"GET {name}", code, body, expected_codes=(200,))
print()

# ============= GET BY ID =============
print("=" * 65)
print("GET BY ID ENDPOINTS")
print("=" * 65)
code, body = req("GET", "/api/v1/productos/148971", token=TOKEN)
check("GET Producto/148971", code, body, expected_codes=(200,))

code, body = req("GET", "/api/v1/inventario/movimientos?productoId=148971", token=TOKEN)
check("GET Movimientos/productoId=148971", code, body, expected_codes=(200,))
print()

# ============= POST CREATE ENDPOINTS =============
print("=" * 65)
print("POST CREATE ENDPOINTS")
print("=" * 65)

# Crear Solicitud
code, body = req("POST", "/api/v1/solicitudes/", {
    "carpetaId": 1, "trabajadorId": 1, "observacion": "Test solicitud final",
    "detalles": [{"productoId": 148971, "cantidad": 2, "observacion": "test"}]
}, TOKEN)
check("POST Crear Solicitud", code, body)

# Crear Requerimiento (use UID for valid FK)
code, body = req("POST", "/api/v1/requerimientos/", {
    "solicitanteId": UID, "observacion": "Test requerimiento final",
    "detalles": [{"productoId": 148971, "cantidad": 5, "observacion": "test req"}]
}, TOKEN)
check("POST Crear Requerimiento", code, body)

# Registrar Compra (proveedor null)
code, body = req("POST", "/api/v1/compras/", {
    "proveedorId": None, "requerimientoId": None, "numeroFactura": "F001-99001",
    "observacion": "Test compra final",
    "detalles": [{"productoId": 148971, "cantidad": 10, "costoUnitario": 5.00}],
    "usuarioId": UID
}, TOKEN)
check("POST Registrar Compra (sin proveedor)", code, body)

# Registrar Compra (con proveedor)
code, body = req("POST", "/api/v1/compras/", {
    "proveedorId": 1, "requerimientoId": None, "numeroFactura": "F001-99002",
    "observacion": "Test compra con prov",
    "detalles": [{"productoId": 148971, "cantidad": 5, "costoUnitario": 8.00}],
    "usuarioId": UID
}, TOKEN)
check("POST Registrar Compra (con proveedor)", code, body)

# Registrar Salida
code, body = req("POST", "/api/v1/salidas/", {
    "carpetaId": 1, "trabajadorId": 1, "observacion": "Test salida final",
    "detalles": [{"productoId": 148971, "cantidad": 1, "costoUnitario": 10.50}],
    "usuarioId": UID
}, TOKEN)
check("POST Registrar Salida", code, body)

# Crear Equipo (use correct field names: medidaControl, not medida)
code, body = req("POST", "/api/v1/equipos/", {
    "codigo": "TEST-FINAL-01", "nombre": "Equipo Final Test",
    "clase": "VEHICULO", "tipo": "CAMIONETA",
    "medidaControl": "km", "lecturaActual": 0,
    "intervaloMantenimiento": 5000, "consumoCombustibleRef": None
}, TOKEN)
check("POST Crear Equipo", code, body)

# Crear Proveedor
code, body = req("POST", "/api/v1/personas/proveedores/", {
    "nombre": "Proveedor Final Test", "ruc": "20999888777",
    "direccion": "Av Final 456", "telefono": "111222333"
}, TOKEN)
check("POST Crear Proveedor", code, body)

# Crear Trabajador
code, body = req("POST", "/api/v1/personas/trabajadores/", {
    "nombre": "Pedro Final Test", "dni": "55443322",
    "cargo": "Soldador", "carpetaId": 1
}, TOKEN)
check("POST Crear Trabajador", code, body)

# Crear Carpeta
code, body = req("POST", "/api/v1/personas/carpetas/", {
    "nombre": "Carpeta Final Test"
}, TOKEN)
check("POST Crear Carpeta", code, body)

# Registrar Entrada (inventario)
code, body = req("POST", "/api/v1/inventario/entradas", {
    "productoId": 148971, "cantidad": 20, "costoUnitario": 3.50,
    "observacion": "Entrada final test", "usuarioId": UID
}, TOKEN)
check("POST Registrar Entrada", code, body)

# Ajustar Stock
code, body = req("POST", "/api/v1/inventario/ajustes", {
    "productoId": 148971, "nuevaCantidad": 100.0,
    "observacion": "Ajuste test", "usuarioId": UID
}, TOKEN)
check("POST Ajustar Stock", code, body)
print()

# ============= PUT UPDATE ENDPOINTS =============
print("=" * 65)
print("PUT UPDATE ENDPOINTS")
print("=" * 65)

# Actualizar Producto (include ALL required fields)
code, body = req("PUT", "/api/v1/productos/148971", {
    "codigo": "PROD-UPD-001", "nombre": "Producto Actualizado",
    "descripcion": "Desc test", "costo": 10.00, "precio": 15.00,
    "precioMinimo": 8.00, "unidadMedidaId": 1606, "categoriaId": 7316,
    "subcategoriaId": None, "marcaId": None,
    "afectacionIgv": "G", "controlStock": True, "activo": True
}, TOKEN)
check("PUT Actualizar Producto/148971", code, body)

# Actualizar Equipo (use correct field names)
code, body = req("PUT", "/api/v1/equipos/1", {
    "nombre": "Equipo Actualizado", "clase": "EQUIPO", "tipo": "COMPRESORA",
    "medidaControl": "h ", "intervaloMantenimiento": 500,
    "consumoCombustibleRef": 2.5, "activo": True
}, TOKEN)
check("PUT Actualizar Equipo/1", code, body)

# Actualizar Trabajador
code, body = req("PUT", "/api/v1/personas/trabajadores/1", {
    "nombre": "Trabajador Actualizado", "dni": "12345678",
    "cargo": "Supervisor", "carpetaId": 1
}, TOKEN)
check("PUT Actualizar Trabajador/1", code, body)

# Actualizar Carpeta
code, body = req("PUT", "/api/v1/personas/carpetas/1", {
    "nombre": "ADONAI Actualizada"
}, TOKEN)
check("PUT Actualizar Carpeta/1", code, body)

# Actualizar Categoria (id=7316 from seed data)
code, body = req("PUT", "/api/v1/categorias/7316", {
    "nombre": "General Actualizada"
}, TOKEN)
check("PUT Actualizar Categoria/7316", code, body)
print()

# ============= SOLICITUD TRANSITIONS =============
print("=" * 65)
print("SOLICITUD STATE TRANSITIONS")
print("=" * 65)

code, body = req("GET", "/api/v1/solicitudes?estado=PENDIENTE", token=TOKEN)
if code == 200:
    data = json.loads(body)
    items = data.get("items", [])
    if items:
        sol_id = items[0]["id"]
        print(f"  Using PENDIENTE solicitud: {sol_id}")

        # Aceptar
        code, body = req("POST", f"/api/v1/solicitudes/{sol_id}/transicion",
            {"accion": "Aceptar", "usuarioId": UID}, TOKEN)
        check(f"POST Aceptar Solicitud/{sol_id}", code, body)

        # Aprobar
        code, body = req("POST", f"/api/v1/solicitudes/{sol_id}/transicion",
            {"accion": "Aprobar", "usuarioId": UID}, TOKEN)
        check(f"POST Aprobar Solicitud/{sol_id}", code, body)
    else:
        print("  No PENDIENTE solicitudes found")

print()

# ============= DELETE/ANULAR =============
print("=" * 65)
print("DELETE/ANULAR ENDPOINTS")
print("=" * 65)

# Get requerimientos to anular
code, body = req("GET", "/api/v1/requerimientos", token=TOKEN)
if code == 200:
    data = json.loads(body)
    items = data.get("items", [])
    pendientes = [i for i in items if i.get("estado") == "PENDIENTE"]
    if pendientes:
        req_id = pendientes[-1]["id"]
        code, body = req("DELETE", f"/api/v1/requerimientos/{req_id}", token=TOKEN)
        check(f"DELETE Anular Requerimiento/{req_id}", code, body)
    else:
        print("  No PENDIENTE requerimientos to anular")

print()

# ============= SUMMARY =============
print("=" * 65)
total = PASS + FAIL
print(f"RESULTS: {PASS}/{total} passed, {FAIL} failed")
if FAIL == 0:
    print("ALL TESTS PASSED!")
else:
    print(f"{FAIL} test(s) need attention")
print("=" * 65)
