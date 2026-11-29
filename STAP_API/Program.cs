using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// SEGREDOS: as chaves verdadeiras ficam em appsettings.Local.json (nao vai para o GitHub)
// ou em variaveis de ambiente (ex.: MongoDB__ConnectionString, Jwt__Key).
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();

if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]) ||
    string.IsNullOrWhiteSpace(builder.Configuration["MongoDB:ConnectionString"]))
{
    throw new InvalidOperationException(
        "Faltam as chaves. Copia appsettings.example.json para appsettings.Local.json " +
        "e preenche Jwt:Key e MongoDB:ConnectionString.");
}

builder.Services.AddSingleton<JwtService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<MongoService>();

// JWT CONFIG
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // OBRIGATÓRIO
app.UseAuthorization();
app.UseStaticFiles();

app.MapControllers();

app.Run();
