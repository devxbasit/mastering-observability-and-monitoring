using Microsoft.AspNetCore.Mvc;

namespace OTEL.AccountsApi.Api.v1;

[Route("api/v1/accounts")]
[ApiController]
public class ManageAccountsController: ControllerBase
{
    public ManageAccountsController()
    {
    }
    
    // Todo: 
    // Implement Sql Server;
    // Implement Rabbitmq consumer;
}