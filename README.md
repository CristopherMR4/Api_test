# Api_Test

Proyecto de practica en ASP.NET Core (.NET 8) donde cree una Web API para gestionar productos con un CRUD completo conectado a *SQL Server* mediante *Entity Framework Core*.

## ¿Qué incluye?
- Controlador `ProductoController` con operaciones CRUD (`GET`, `POST`, `PUT`, `DELETE`).
- Manejo de referencias cíclicas en la serialización JSON.
- Política CORS (`MisReglasCors`) configurada en `Program.cs` para permitir peticiones desde clientes externos/web.
- Documentación interactiva con **Swagger** en entorno de desarrollo.

## Endpoints

| Metodo   | Ruta                                  | Funcion |

| `GET`    | `/api/Producto/Lista`                 | Devuelve todos los productos |
| `GET`    | `/api/Producto/Obtener/{idProducto}`  | Busca un producto por su ID |
| `POST`   | `/api/Producto/Guardar`               | Registra un nuevo producto |
| `PUT`    | `/api/Producto/Editar`                | Actualiza un producto existente |
| `DELETE` | `/api/Producto/Eliminar/{idProducto}` | Elimina un producto por su ID |

## Cómo correrlo en local
1. Clona el repo:
   ```bash
   git clone [https://github.com/CristopherMR4/Api_test.git](https://github.com/CristopherMR4/Api_test.git)