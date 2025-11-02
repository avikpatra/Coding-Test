public static class SwaggerConfig
{
    /// <summary>
    /// Adds Swagger generator to DI.
    /// Keep minimal configuration here; additional configuration can be added in Program.cs if required.
    /// </summary>
    public static void AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen();
    }

    /// <summary>
    /// Configures the Swagger middleware pipeline.
    /// </summary>
    public static void UseSwaggerUI(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Premium API V1");
        });
    }
}