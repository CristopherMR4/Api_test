using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api_Test.Models;
using Microsoft.AspNetCore.Cors;

namespace Api_Test.Controllers
{
    [EnableCors("MisReglasCors")]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        public readonly DbapiContext _dbContext;

        public ProductoController( DbapiContext _context)
        {
            _dbContext = _context;
        }



        [HttpGet]
        [Route("Lista")]
        public IActionResult GetLista() {
        
        List<Producto> lista = new List<Producto>();

            try
            {
                lista = _dbContext.Productos.Include(c => c.oCategoria).ToList();

                return StatusCode(StatusCodes.Status200OK, new { mensaje = "ok", Response = lista });
            }
            catch (Exception ex) {

                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = ex.Message, Response = lista });

            }
            
        }
        //EndPoint Obtener
        [HttpGet]
        [Route("Obtener/{idProducto:int}")]
        public IActionResult GetObtener(int idProducto)
        {

            Producto oProducto = _dbContext.Productos.Find(idProducto);


            try
            {

                oProducto = _dbContext.Productos.Include(c =>c.oCategoria).Where(p => p.ProductoId == idProducto).FirstOrDefault();


                if (oProducto == null)
                {

                    return BadRequest("Producto no Obtenido");

                }

                return StatusCode(StatusCodes.Status200OK, new { mensaje = "ok", Response =  oProducto});
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = ex.Message, Response = oProducto });

            }

        }
        //Guardar
        [HttpPost]
        [Route("Guardar")]
        public IActionResult PostGuardar([FromBody]Producto objeto)
        {
            try
            {
                _dbContext.Productos.Add(objeto);
                _dbContext.SaveChanges();

                return StatusCode(StatusCodes.Status200OK, new { mensaje = "OK" });
            }
            catch (Exception ex) {

                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = ex.Message });
            }
        }
        //Edit
        [HttpPut]
        [Route("Editar")]
        public IActionResult PutEditar([FromBody] Producto objeto)
        {
            Producto oProducto = _dbContext.Productos.Find(objeto.ProductoId);

            if (oProducto == null) {

                return BadRequest("Producto no Encontrado");
            
            }

            try
            {
                oProducto.CodigoBarra = objeto.CodigoBarra is null ? oProducto.CodigoBarra: objeto.CodigoBarra;
                oProducto.Descripcion = objeto.Descripcion is null ? oProducto.Descripcion : objeto.Descripcion;
                oProducto.Marca = objeto.Marca is null ? oProducto.Marca : objeto.Marca;
                oProducto.IdCategoria = objeto.IdCategoria is null ? oProducto.IdCategoria : objeto.IdCategoria;
                oProducto.Precio = objeto.Precio is null ? oProducto.Precio : objeto.Precio;


                _dbContext.Productos.Update(oProducto);
                _dbContext.SaveChanges();

                return StatusCode(StatusCodes.Status200OK, new { mensaje = "OK" });
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = ex.Message });
            }
        }

        [HttpDelete]
        [Route("Eliminar/{idProducto:int}")]
        public IActionResult Eliminar(int idProducto)
        {
            Producto    oProducto = _dbContext.Productos.Find(idProducto);


            if (oProducto == null) {

                return BadRequest("Producto no encontrado");
            
            }

            try
            {
                _dbContext.Productos.Remove(oProducto);
                _dbContext.SaveChanges();

                return StatusCode(StatusCodes.Status200OK, new { mensaje = "OK" });

            }
            
            catch (Exception ex) { 
            
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = ex.Message });
            
            }
        }

    }
}
