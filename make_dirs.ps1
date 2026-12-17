$BASE = 'C:\Users\Carlos Pinco\Pictures\GASOLINERIA- PATRICK\BACKEND-API'

$dirs = @(
  'src\Modules\Seguridad\Seguridad.Infrastructure\Persistence\Configurations',
  'src\Modules\Catalogo\Catalogo.Domain\Entities',
  'src\Modules\Catalogo\Catalogo.Application\Productos\ListarProductos',
  'src\Modules\Catalogo\Catalogo.Application\Productos\ObtenerProducto',
  'src\Modules\Catalogo\Catalogo.Application\Productos\CrearProducto',
  'src\Modules\Catalogo\Catalogo.Application\Categorias',
  'src\Modules\Catalogo\Catalogo.Infrastructure\Persistence\Configurations',
  'src\Modules\Personas\Personas.Domain\Entities',
  'src\Modules\Personas\Personas.Application\Trabajadores',
  'src\Modules\Personas\Personas.Application\Carpetas',
  'src\Modules\Personas\Personas.Infrastructure\Persistence\Configurations',
  'src\Modules\Inventario\Inventario.Domain\Entities',
  'src\Modules\Inventario\Inventario.Application\Stock',
  'src\Modules\Inventario\Inventario.Application\Entradas',
  'src\Modules\Inventario\Inventario.Infrastructure\Persistence\Configurations',
  'src\Modules\Almacen\Almacen.Domain\Solicitudes',
  'src\Modules\Almacen\Almacen.Domain\Salidas',
  'src\Modules\Almacen\Almacen.Application\Solicitudes',
  'src\Modules\Almacen\Almacen.Application\Salidas',
  'src\Modules\Almacen\Almacen.Infrastructure\Persistence\Configurations',
  'src\Modules\Compras\Compras.Domain\Entities',
  'src\Modules\Compras\Compras.Application\Requerimientos',
  'src\Modules\Compras\Compras.Infrastructure\Persistence\Configurations',
  'src\Modules\Maquinaria\Maquinaria.Domain\Entities',
  'src\Modules\Maquinaria\Maquinaria.Application\Equipos',
  'src\Modules\Maquinaria\Maquinaria.Application\Mantenimientos',
  'src\Modules\Maquinaria\Maquinaria.Infrastructure\Persistence\Configurations',
  'src\Modules\Combustible\Combustible.Domain\Entities',
  'src\Modules\Combustible\Combustible.Application\Tanques',
  'src\Modules\Combustible\Combustible.Application\Abastecimientos',
  'src\Modules\Combustible\Combustible.Infrastructure\Persistence\Configurations'
)

foreach ($d in $dirs) {
  New-Item -ItemType Directory -Force -Path "$BASE\$d" | Out-Null
}
Write-Host 'Directories created OK'
