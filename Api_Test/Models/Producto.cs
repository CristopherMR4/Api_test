using System;
using System.Collections.Generic;

namespace Api_Test.Models;

public partial class Producto
{
    public int ProductoId { get; set; }

    public string? CodigoBarra { get; set; }

    public string? Descripcion { get; set; }

    public string? Marca { get; set; }

    public int? IdCategoria { get; set; }

    public decimal? Precio { get; set; }

    //cambio a la propiedad virtual
    public virtual Categoria? oCategoria { get; set; }
}
