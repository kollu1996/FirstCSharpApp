using Microsoft.EntityFrameworkCore;
using Sample.Data;
using Sample.Model;
using System;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();

// CRUD (minimal APIs)
app.MapGet("/api/person", async (AppDbContext db) => await db.Person.ToListAsync());

app.MapPost("/api/people", async (Person p, AppDbContext db) =>
{
    db.Person.Add(p);
    await db.SaveChangesAsync();
    return "Added Person to DB Successfully";
});

app.Run();
