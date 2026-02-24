using Microsoft.EntityFrameworkCore;
using RentCarApp.Data;
using RentCarApp.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Tambahkan Services ke Container
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=RentCar.db"));

var app = builder.Build(); // <--- Variabel 'app' dibuat di sini

// 2. Konfigurasi HTTP Request Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 3. SEED DATA (Pengisian Data Mobil Otomatis)
// Cari bagian ini di Program.cs Anda
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RentCarApp.Data.AppDbContext>();
    context.Database.EnsureCreated(); // Membuat tabel otomatis

    if (!context.MsCar.Any())
    {
        context.MsCar.AddRange(
            new MsCar
            {
                Car_id = Guid.NewGuid().ToString(),
                name = "Toyota Avanza MT",
                model = "Avanza",
                year = 2023,
                license_plate = "B 1234 ABC",
                image_url = "avanza.jpg",
                transmission = "Manual",
                number_of_car_seats = 7,
                price_per_day = 550000,
                status = 1
            },
            new MsCar
            {
                Car_id = Guid.NewGuid().ToString(),
                name = "Daihatsu Alya AT",
                model = "Alya",
                year = 2019,
                license_plate = "D 5678 XYZ",
                image_url = "alya.jpg",
                transmission = "Automatic",
                number_of_car_seats = 5,
                price_per_day = 300000,
                status = 1
            },
            // TAMBAHKAN INI AGAR HR-V MUNCUL
            new MsCar
            {
                Car_id = Guid.NewGuid().ToString(),
                name = "Honda HR-V AT",
                model = "HR-V",
                year = 2023,
                license_plate = "L 9999 HRV",
                image_url = "hrv.jpg",
                transmission = "Automatic",
                number_of_car_seats = 5,
                price_per_day = 900000,
                status = 1
            }
        );
        context.SaveChanges();
    }
}
app.Run(); // <--- Aplikasi dinyalakan