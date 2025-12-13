//using McmApi.Data;
//using McmApi.Services;

//var builder = WebApplication.CreateBuilder(args);

//// Add controllers
//builder.Services.AddControllers();

//dotnet add package Swashbuckle.AspNetCore


//// Add Database and Services
//builder.Services.AddSingleton<Database>();
//builder.Services.AddScoped<ExamenesService>();

//var app = builder.Build();

//// Map controller routes
//app.MapControllers();

//app.Run();




using McmApi.Data;
using McmApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// ➜ Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database + Services (your existing code)
builder.Services.AddSingleton<Database>();
builder.Services.AddScoped<ExamenesService>();

var app = builder.Build();

 //➜ Enable Swagger middleware ONLY in Development
//if  (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//app.UseSwaggerUI();
//}  

app.UseSwagger();
app.UseSwaggerUI();


app.MapControllers();
app.Run();
