using GestorClientesApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 👉 Registramos los servicios de controladores
builder.Services.AddControllers();

// 👉 Registramos Swagger para probar los endpoints
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<ApiRestService>();

var app = builder.Build();

// 👉 Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // lo dejamos comentado para evitar el problema del puerto https

app.UseAuthorization();

// 👉 Aquí mapeamos los controladores (importante)
app.MapControllers();

app.Run();
