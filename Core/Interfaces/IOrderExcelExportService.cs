using Core.Dto;

namespace Core.Interfaces;

public interface IOrderExcelExportService
{
    byte[] ExportOrders(
        DateOnly date,
        IReadOnlyCollection<OrderDto> orders,
        string templatePath
    );
}