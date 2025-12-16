using LibraryApi.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------
// 1. Konfiguracja DbContext (SQLite + ConnectionString)
// ------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=library.db"
    )
);

// ------------------------------------------------------
// 2. Kontrolery + ustawienia JSON
//    - wy³¹czamy camelCase (u¿ywamy atrybutów JsonPropertyName)
// ------------------------------------------------------
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.PropertyNamingPolicy = null;
        opts.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.Never;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ------------------------------------------------------
// 3. Inicjalizacja bazy danych
//    UWAGA: kasujemy bazê przy ka¿dym starcie i odtwarzamy z migracji.
//    Dziêki temu kolejne uruchomienia testów Elm bêd¹ zawsze startowa³y od
//    pustej bazy, bez "œmieci" z poprzednich testów.
// ------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Usuwa plik library.db jeœli istnieje
    db.Database.EnsureDeleted();

    // Tworzy bazê wg migracji (InitialCreate itd.)
    db.Database.Migrate();
}

// ------------------------------------------------------
// 4. Potok HTTP
// ------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// jeœli wolisz bez HTTPS, mo¿esz usun¹æ tê liniê
app.UseHttpsRedirection();

// statyczne pliki – tu trafi index.html + main.js z testami
app.UseStaticFiles();

app.UseAuthorization();

// mapowanie kontrolerów /authors, /books, /copies itd.
app.MapControllers();

app.Run();