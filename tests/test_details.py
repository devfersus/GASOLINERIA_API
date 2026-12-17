import urllib.request
import urllib.error
import json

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
        return resp.status, resp.read().decode()
    except urllib.error.HTTPError as e:
        return e.code, e.read().decode()

# Login
code, body = req("POST", "/api/v1/auth/login", {"alias": "admin", "password": "admin123"})
TOKEN = json.loads(body)["token"]

# Full error for Solicitud
print("=== SOLICITUD POST FULL ERROR ===")
code, body = req("POST", "/api/v1/solicitudes", {
    "carpetaId": 1,
    "trabajadorId": 1,
    "observacion": "Test solicitud",
    "detalles": [{"productoId": 148971, "cantidad": 2, "observacion": "test"}]
}, TOKEN)
print(f"Code: {code}")
print(body[:1000])
print()

# Full error for Requerimiento
print("=== REQUERIMIENTO POST FULL ERROR ===")
code, body = req("POST", "/api/v1/requerimientos", {
    "solicitanteId": 1,
    "observacion": "Test requerimiento",
    "detalles": [{"productoId": 148971, "cantidad": 5, "observacion": "test"}]
}, TOKEN)
print(f"Code: {code}")
print(body[:1000])
print()

# Full error for Salida
print("=== SALIDA POST FULL ERROR ===")
code, body = req("POST", "/api/v1/salidas", {
    "carpetaId": 1,
    "trabajadorId": 1,
    "observacion": "Test salida",
    "detalles": [{"productoId": 148971, "cantidad": 1, "costoUnitario": 10.50}],
    "usuarioId": 57761
}, TOKEN)
print(f"Code: {code}")
print(body[:1000])
print()

# Full error for Compra
print("=== COMPRA POST FULL ERROR ===")
code, body = req("POST", "/api/v1/compras", {
    "proveedorId": None,
    "observacion": "Test compra",
    "detalles": [{"productoId": 148971, "cantidad": 10, "costoUnitario": 5.00}],
    "usuarioId": 57761
}, TOKEN)
print(f"Code: {code}")
print(body[:1000])
print()
