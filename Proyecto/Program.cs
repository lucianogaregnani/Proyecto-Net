using Proyecto;

Producto producto1 = new Producto
{
    Id = 1,
    Descripcion = "Laptop",
    Precio = 999.99,
    UrlImagen = "https://example.com/laptop.jpg"
};

Producto producto2 = new Producto
{
    Id = 2,
    Descripcion = "Smartphone",
    Precio = 499.99,
    UrlImagen = "https://example.com/smartphone.jpg"
};

Ciudad ciudad1 = new Ciudad
{
    Id = 1,
    Nombre = "Ciudad de México",
};

Cliente cliente1 = new Cliente
{
    Id = 1,
    Nombre = "Juan",
    Apellido = "Pérez",
    Telefono = "123456789",
    Direccion = "Calle Falsa 123",
    Activo = true,
    Ciudad = ciudad1,
    Sexo = Sexo.Masculino
};

Comprobante comprobante1 = new Comprobante
{
    Fecha = DateTime.Now,
    TotalCantidad = 1499,
    TotalPrecio = 1499.98,
    Producto = producto1
};

Orden orden1 = new Orden
{
    Id = 1,
    Producto = producto2,
    Cliente = cliente1,
    Fecha = DateTime.Now,
    Precio = 12323.45m
};

Console.WriteLine($"Producto: {producto1.Descripcion}, Precio: {producto1.Precio}");
Console.WriteLine($"Cliente: {cliente1.Nombre} {cliente1.Apellido}, Ciudad: {cliente1.Ciudad.Nombre}");
Console.WriteLine($"Comprobante Fecha: {comprobante1.Fecha}, Total Cantidad: {comprobante1.TotalCantidad}, Total Precio: {comprobante1.TotalPrecio}");
Console.WriteLine($"Orden ID: {orden1.Id}, Producto: {orden1.Producto.Descripcion}, Cliente: {orden1.Cliente.Nombre} {orden1.Cliente.Apellido}, Fecha: {orden1.Fecha}, Precio: {orden1.Precio}");
Console.WriteLine("Esto es una prueba de Github");