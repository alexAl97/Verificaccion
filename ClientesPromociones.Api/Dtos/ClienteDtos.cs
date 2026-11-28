namespace ClientesPromociones.Api.Dtos; 

public record ClienteDto(
    int Id, 
    string Nombre, 
    string Email, 
    bool Activo
);

public record CrearClienteDto(
    string ? Nombre, 
    string ? Email
);

public record PaginaDto<T>
(
  int Total,
  int Pagina,
  int Tamaño,
  IEnumerable<T> datos
); 

