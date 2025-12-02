
using CoursesMongoDB.Data;
using CoursesMongoDB.Models;

namespace CoursesMongoDB
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            MongoCRUD db = new MongoCRUD("CourseCatalog");




            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            //app.MapPost("/course", async (Courses course) =>
            //{
            //    var testdb = await db.AddCourse("Courses", course);
            //    return Results.Ok(testdb);

            //});
            //Post - add
            app.MapPost("/course", async (Courses course) =>
            {
                var record = await db.AddCourse("Courses", course);
                return Results.Ok(record);
            });
            //GETall

            app.MapGet("/courses", async () =>
            {
                var couses = await db.GetAllCourse("Courses");
                return Results.Ok(couses);
            });
            //Get by ID
            app.MapGet("/Course/{id}", async (string id) =>
            {
                var course = await db.GetCourse("Courses", id);

                if (course == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(course);
            });

            //Update
            app.MapPut("/course/{id}", async (string id, Courses updatedCourse) =>
            {
                var existingCourse = await db.GetCourse("Courses", id);
                if (existingCourse == null)
                {
                    return Results.NotFound();
                }

                updatedCourse.Id = existingCourse.Id;

                var result = await db.UpdatedCourse("Courses", id, updatedCourse);
                return Results.Ok(result);
            });

            //Delete
            app.MapDelete("/Course/{id}", async (string id) =>
            {
                var course = await db.DeleteCourse("Courses", id);
                return Results.Ok(course);
            });

            app.Run();
        }
    }
}
