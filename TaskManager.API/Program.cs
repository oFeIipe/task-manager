using Microsoft.AspNetCore.Mvc;
using TaskManager.Communication.Response;
using System.Text.Json.Serialization;
using TaskManager.Communication.Enums;
using TaskManager.Communication.Model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return new BadRequestObjectResult(new ResponseErrorsJson(errors));
        };
    });

builder.Services.AddSingleton<List<TaskModel>>(new List<TaskModel>
{
    new TaskModel
    {
        Id = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"),
        Name = "Tarefa 1",
        Description = "Descrição da tarefa 1",
        Priority = Priority.High,
        DueDate = DateTime.UtcNow.AddDays(7),
        Status = Status.Pending,
        CreatedAt = DateTime.UtcNow.AddHours(-3),
        UpdatedAt = DateTime.UtcNow.AddHours(-3)
    },
    new TaskModel
    {
        Id = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"),
        Name = "Tarefa 2",
        Description = "Descrição da tarefa 2",
        Priority = Priority.Medium,
        DueDate = DateTime.UtcNow.AddDays(14),
        Status =Status.InProgress,
        CreatedAt = DateTime.UtcNow.AddHours(-3),
        UpdatedAt = DateTime.UtcNow.AddHours(-3)
    },
    new TaskModel
    {
        Id = Guid.Parse("d0e1f2a3-b4c5-6789-defa-890123456789"),
        Name = "Tarefa 3",
        Description = "Descrição da tarefa 3",
        Priority = Priority.Low,
        DueDate = DateTime.UtcNow.AddDays(10),
        Status =Status.Completed,
        CreatedAt = DateTime.UtcNow.AddHours(-3),
        UpdatedAt = DateTime.UtcNow.AddHours(-3)
    }
});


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

app.Run();
