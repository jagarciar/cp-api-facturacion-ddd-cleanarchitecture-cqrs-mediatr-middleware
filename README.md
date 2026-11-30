# API de gestión de órdenes — caso de estudio

Proyecto de práctica para preparar una prueba técnica de .NET. Implementa una API para crear, consultar y actualizar órdenes, aplicando conceptos de DDD, Clean Architecture, CQRS, MediatR, AutoMapper, Entity Framework Core y middleware de excepciones.

## Objetivos de aprendizaje

- Identificar la responsabilidad de cada capa y cómo se comunican sin acoplar el dominio a la infraestructura.
- Seguir el recorrido de una solicitud desde el controller hasta el handler, el repositorio y la base de datos.
- Configurar con EF Core una relación uno-a-muchos entre una entidad y una colección de entidades relacionadas.
- Entender las navegaciones de EF Core, el acceso a una colección mediante un campo privado y la carga eager con `Include`.
- Centralizar el tratamiento de excepciones con middleware ASP.NET Core.

## Estructura y responsabilidades

La solución está en `OrderManagement/` y contiene estos proyectos:

| Proyecto | Responsabilidad |
| --- | --- |
| `OrderManagement.Domain` | Entidades, reglas e invariantes del dominio. No depende de EF Core ni de ASP.NET Core. |
| `OrderManagement.Application` | Casos de uso, comandos/consultas, handlers, DTOs, mapeos y contrato del repositorio. |
| `OrderManagement.Infraestructure` | Persistencia con EF Core y SQL Server; implementa el repositorio definido por Application. |
| `OrderManagement.API` | Punto de entrada HTTP: controllers, configuración de dependencias y middleware. |

### Flujo de una solicitud

Por ejemplo, al crear una orden:

1. `OrdersController` recibe el `POST` y envía el comando `CommandCreateOrder` mediante `IMediator`.
2. MediatR encuentra `CommandCreateOrderHandler` en Application.
3. AutoMapper construye la entidad `Order` y sus entidades `OrderItem`; el constructor de dominio valida los datos y calcula el total.
4. El handler llama a `IOrderRepository`; la implementación `OrderRepository` agrega la orden y guarda los cambios con `OrderDbContext`.
5. AutoMapper convierte el resultado a `OrderResponse`, que el controller devuelve como `201 Created`.

Las consultas siguen el mismo patrón CQRS: `QueryGetAllOrders` y `QueryGetOrderById` tienen handlers propios. La actualización de estado se representa con `CommandUpdateStatusOrder`.

## Relación uno-a-muchos con EF Core

Una orden tiene una colección de líneas de pedido (`OrderItem`). La colección está protegida para que el resto de la aplicación no pueda modificarla directamente:

```csharp
private readonly List<OrderItem> _orderItems = [];
public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();
```

El constructor de `Order` agrega las líneas recibidas al campo `_orderItems`, valida que exista al menos una y calcula `TotalAmount` como la suma de `Quantity * UnitPrice`.

La relación se configura en `OrderDbContext.OnModelCreating`:

```csharp
entity.HasMany(e => e.OrderItems)
      .WithOne()
      .HasForeignKey("OrderId");

entity.Navigation(e => e.OrderItems)
      .UsePropertyAccessMode(PropertyAccessMode.Field);
```

Cómo leer esta configuración:

- `HasMany(e => e.OrderItems)` declara que una orden puede tener muchas líneas. `OrderItems` es la navegación de colección en el lado `Order` (entidad principal).
- `WithOne()` declara que cada línea pertenece a una orden y que `OrderItem` no expone una navegación inversa a `Order`.
- `HasForeignKey("OrderId")` configura la clave foránea. `OrderItem` tiene la propiedad `OrderId`; su setter privado permite que EF Core la gestione sin hacerla modificable desde fuera del dominio.
- `UsePropertyAccessMode(PropertyAccessMode.Field)` permite que EF Core materialice y gestione la colección a través del campo `_orderItems`, manteniendo la propiedad pública de solo lectura.

El repositorio usa `Include(o => o.OrderItems)` al consultar órdenes para cargar sus líneas junto con la orden. Al crear, EF Core puede persistir la gráfica de entidades agregada a `Orders`.

En esta misma configuración se definen la clave primaria, el índice único para `OrderNumber` y la precisión decimal de `TotalAmount` y `UnitPrice`.

## Middleware de excepciones

`ExceptionMiddleware` envuelve la ejecución del siguiente componente de la canalización (`_next`). Si una excepción no es manejada en una capa inferior, el middleware la registra y responde en JSON:

| Excepción | Código HTTP actual |
| --- | ---: |
| `ExceptionDomain` | 400 Bad Request |
| `ExceptionApplication` | 400 Bad Request |
| Cualquier otra `Exception` | 500 Internal Server Error |

La respuesta tiene la forma `{ "error": "mensaje" }`. El middleware se registra en `Program.cs` con `app.UseMiddleware<ExceptionMiddleware>()`, antes de los controllers, para que pueda interceptar excepciones de los endpoints. Como punto de discusión para una prueba técnica, en producción conviene no devolver al cliente `ex.Message` para errores inesperados: puede revelar detalles internos; se puede responder con un mensaje genérico y conservar el detalle únicamente en los logs.

## Endpoints

La ruta base es `/api/orders`:

| Método | Ruta | Uso |
| --- | --- | --- |
| `GET` | `/api/orders` | Lista las órdenes con sus líneas. |
| `GET` | `/api/orders/{id}` | Obtiene una orden por su GUID. |
| `POST` | `/api/orders` | Crea una orden y devuelve `201 Created`. |
| `PUT` | `/api/orders/{id}` | Actualiza el estado; el ID de la ruta debe coincidir con el del cuerpo. |

Ejemplo de cuerpo para crear una orden (los valores del enum corresponden a `Created = 0`, `InProgress = 1`, `Completed = 2`, `Cancelled = 3`):

```json
{
  "orderNumber": "ORD-1001",
  "date": "2026-11-30",
  "status": 0,
  "orderItems": [
    {
      "productId": "2f1e6e2d-752f-4ec3-9bc5-bb8f46c950a7",
      "quantity": 2,
      "unitPrice": 19.95
    }
  ]
}
```

Ejemplo de cuerpo para actualizar el estado:

```json
{
  "id": "GUID-DE-LA-ORDEN",
  "status": 1
}
```

En caso de que la orden solicitada para actualizar no exista, la aplicación lanza `ExceptionApplication` y el middleware actualmente la traduce a HTTP 400. La consulta por ID devuelve 404 cuando no encuentra la orden.

## Requisitos y ejecución

- SDK de .NET 10 (los proyectos apuntan a `net10.0`).
- SQL Server LocalDB, usado por la cadena de conexión actual.
- Herramienta de línea de comandos `dotnet-ef` para aplicar migraciones desde terminal.

La cadena `DefaultConnection` está en `OrderManagement/OrderManagement.API/appsettings.json` y contiene una ruta de archivo local. Ajústala a una ruta válida en tu equipo (o configura tu propio SQL Server) antes de ejecutar la aplicación.

Desde la raíz del repositorio, restaura y aplica la migración inicial:

```powershell
dotnet restore .\OrderManagement\OrderManagement.slnx
dotnet ef database update --project .\OrderManagement\OrderManagement.Infraestructure --startup-project .\OrderManagement\OrderManagement.API
```

Inicia la API:

```powershell
dotnet run --project .\OrderManagement\OrderManagement.API
```

En entorno Development se publica el documento OpenAPI. La solución contiene una migración inicial en `OrderManagement.Infraestructure/Migrations/`.

## Temas para repasar en una entrevista

1. ¿Qué ventajas ofrece una navegación de colección de solo lectura respaldada por un campo privado frente a un `List<T>` público?
2. ¿Qué expresan `HasMany`, `WithOne` y `HasForeignKey`? ¿Qué cambiaría si `OrderItem` tuviera una navegación `Order`?
3. ¿Por qué las consultas incluyen `Include`? ¿Qué diferencia hay entre carga eager, explícita y lazy?
4. ¿Cómo persiste EF Core una entidad raíz con entidades relacionadas nuevas en la misma gráfica?
5. ¿Por qué los handlers dependen de `IOrderRepository` en lugar de `OrderDbContext` directamente?
6. ¿Qué responsabilidad tiene el middleware y qué códigos HTTP deberían corresponder a errores de dominio, recursos inexistentes y errores inesperados?
7. ¿Qué validaciones, pruebas unitarias/integración y ajustes de seguridad agregarías antes de llevar esta API a producción?
