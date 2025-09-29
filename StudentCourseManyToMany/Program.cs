using APIManytoManysln.Domain;
using Microsoft.EntityFrameworkCore;
using StuCouAPI.Infrastructure;
using StudentCouAPI.Application;
using StudentCourseAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<StudentCourseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Stu7Cou")));
builder.Services.AddScoped<IStdCou<Student, int>, StudentRepository>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<IStdCou<Course, int>, CourseRepository>();
builder.Services.AddScoped<CourseService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
