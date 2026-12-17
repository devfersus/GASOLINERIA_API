import urllib.request
import urllib.error
import json

BASE = "http://localhost:5190"

def req(method, path, body=None, token=None):
    url = BASE + path
    headers = {}
    if token: headers["Authorization"] = f"Bearer {token}"
    if body: headers["Content-Type"] = "application/json"
    data = json.dumps(body).encode() if body else None
    r = urllib.request.Request(url, data=data, headers=headers, method=method)
    try:
        resp = urllib.request.urlopen(r)
        return resp.status, resp.read().decode()
    except urllib.error.HTTPError as e:
        return e.code, e.read().decode()

code, body = req("POST", "/api/v1/auth/login", {"alias": "admin", "password": "admin123"})
data = json.loads(body)
TOKEN = data["token"]
UID = data["usuarioId"]

# 1. Solicitud POST error
print("=== SOLICITUD POST ===")
code, body = req("POST", "/api/v1/solicitudes/", {
    "carpetaId": 1, "trabajadorId": 1, "observacion": "Test",
    "detalles": [{"productoId": 148971, "cantidad": 2, "observacion": "t"}]
}, TOKEN)
print(f"Code: {code}")
print(body[:800])
print()

# 2. Equipo POST error
print("=== EQUIPO POST ===")
code, body = req("POST", "/api/v1/equipos/", {
    "codigo": "TEST-002", "nombre": "Equipo Test 2", "clase": "VEHICULO",
    "tipo": "CAMIONETA", "medida": "KM", "lecturaActual": 0, "intervaloMantenimiento": 5000
}, TOKEN)
print(f"Code: {code}")
print(body[:800])
print()

# 3. Producto PUT error
print("=== PRODUCTO PUT ===")
code, body = req("PUT", "/api/v1/productos/148971", {
    "nombre": "Updated", "codigo": "UPD-001", "costo": 10, "precio": 15,
    "unidadMedidaId": 1, "categoriaId": 1, "controlStock": True, "activo": True
}, TOKEN)
print(f"Code: {code}")
print(body[:800])
print()

# 4. Equipo PUT error
print("=== EQUIPO PUT ===")
code, body = req("PUT", "/api/v1/equipos/1", {
    "codigo": "EQ-UPD", "nombre": "Equipo Updated", "clase": "VEHICULO",
    "tipo": "CAMIONETA", "medida": "KM", "lecturaActual": 100, "intervaloMantenimiento": 5000
}, TOKEN)
print(f"Code: {code}")
print(body[:800])
print()

# 5. Check proveedor endpoint schema
print("=== PROVEEDOR POST (check body format) ===")
code, body = req("POST", "/api/v1/personas/proveedores/", {
    "nombre": "Proveedor CRUD Test", "ruc": "20111222333",
    "direccion": "Av Test 123", "telefono": "999888777"
}, TOKEN)
print(f"Code: {code}")
print(body[:800])
print()
