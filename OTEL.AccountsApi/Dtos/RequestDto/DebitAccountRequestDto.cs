namespace OTEL.AccountsApi.Dtos.RequestDto;

public class DebitAccountRequestDto
{
    public Guid FromAccount { get; set; }
    public decimal AmountInEuro { get; set; }
}