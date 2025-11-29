using System;

namespace CargoApi.Application.DTOs.Templates;

public class PagedResultDto<T>
{
    public IEnumerable<T> Items { get; set; }= new List<T>(); // Los ítems de la página actual
    public int TotalCount { get; set; }       // El conteo total de ítems sin paginar
    public int Page { get; set; } = 1;            // La página actual solicitada
    public int PageSize { get; set; } = 10;      // El tamaño de página solicitado
    public int TotalPages =>
        PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}
