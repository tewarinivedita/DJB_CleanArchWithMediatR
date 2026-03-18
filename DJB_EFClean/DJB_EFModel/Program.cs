using DJB_Api;
//using DJB_Core.Entities;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAppDI();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

//List<ProductEntity> products = new List<ProductEntity>();
//app.MapGet("/Products", () => { return products; });

//app.MapPost("/Products", (ProductEntity p) => { products.Add(p); });

//app.MapPut("/Product/{id}", (int iden, ProductEntity newProduct) =>
//{
//    int index = products.FindIndex(p => p.Id == iden);
//    if (index < 0)
//        return Results.NotFound();
//    products[index] = newProduct;
//    return Results.Ok();
//});

//app.MapDelete("/Product/{id}", (int id) => {

//    int count = products.RemoveAll(p => p.Id == id);
//    if (count > 0) return Results.Ok();
//    return Results.NotFound();
//});

app.Run();
