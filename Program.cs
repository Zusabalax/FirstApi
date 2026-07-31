// Cria um construtor para a aplicação web, lendo as configurações padrão (como appsettings.json) e argumentos de linha de comando (args)
var builder = WebApplication.CreateBuilder(args);

// Adiciona os serviços necessários ao contêiner de injeção de dependência (DI).

// Registra os serviços para uso de controllers (APIs com classes ControllerBase ou Controller)
builder.Services.AddControllers();

// Adiciona o serviço que gera informações sobre os endpoints da API (necessário para o Swagger)
builder.Services.AddEndpointsApiExplorer();

// Adiciona o gerador do documento Swagger/OpenAPI, permitindo criar a documentação interativa
builder.Services.AddSwaggerGen();

// Constrói a aplicação com todos os serviços e configurações registrados
var app = builder.Build();

// Configura o pipeline de execução (middleware) das requisições HTTP.

// Verifica se o ambiente atual é de desenvolvimento
if (app.Environment.IsDevelopment())
{
    // Se for desenvolvimento, adiciona o middleware que gera o JSON do Swagger
    app.UseSwagger();
    // Também adiciona o middleware que serve a interface do Swagger UI para testar os endpoints
    app.UseSwaggerUI();
}

// Adiciona o middleware que redireciona automaticamente requisições HTTP para HTTPS
app.UseHttpsRedirection();

// Adiciona o middleware de autorização (verifica políticas de acesso, se configuradas)
app.UseAuthorization();

// Mapeia as rotas dos controllers, permitindo que as requisições cheguem aos métodos dos controllers
app.MapControllers();

// Inicia a aplicação e começa a ouvir as requisições HTTP
app.Run();