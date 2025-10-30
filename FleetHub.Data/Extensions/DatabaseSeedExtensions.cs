using System.Globalization;
using FleetHub.Data.Entities;
using FleetHub.Data.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FleetHub.Data.Extensions;

public static class DatabaseSeedExtensions
{
    public static void SeedDatabase(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Ensure database is created/migrated (migrations are applied elsewhere in startup)
        // This is a safety net for scenarios without migrations.
        db.Database.EnsureCreated();

        SeedManufacturers(db);
        SeedVehicles(db);
    }

    private static void SeedManufacturers(AppDbContext db)
    {
        // Basic guard for idempotency
        if (db.Manufacturers.Any()) return;

        var manufacturers = new[]
        {
            new Manufacturer {Name = "BMW"},
            new Manufacturer {Name = "Škoda"},
            new Manufacturer {Name = "Audi"},
            new Manufacturer {Name = "Toyota"},
            new Manufacturer {Name = "Volkswagen"},
            new Manufacturer {Name = "Mercedes-Benz"},
            new Manufacturer {Name = "Ford"},
            new Manufacturer {Name = "Hyundai"},
            new Manufacturer {Name = "Kia"},
            new Manufacturer {Name = "Peugeot"},
            new Manufacturer {Name = "Honda"},
            new Manufacturer {Name = "Mercedes"}
        };

        db.Manufacturers.AddRange(manufacturers);
        db.SaveChanges();
    }

    private static void SeedVehicles(AppDbContext db)
    {
        // If we already have vehicles, skip. This keeps the seeding idempotent for dev scenarios.
        if (db.Vehicles.Any()) return;

        // Helper to map manufacturer by name
        int GetManufacturerId(string name)
        {
            var m = db.Manufacturers.AsNoTracking().FirstOrDefault(x => x.Name == name)
                    ?? throw new InvalidOperationException(
                        $"Manufacturer '{name}' not found. Run manufacturer seed first.");
            return m.Id;
        }

        var now = DateTime.UtcNow;

        var vehicles = new List<Vehicle>
        {
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("BMW"),
                Model = "3 Series 320d",
                YearOfManufacture = 2019,
                Mileage = 84500,
                FuelType = FuelType.Diesel,
                BodyType = BodyType.Sedan,
                LicensePlate = "5AX 3209",
                Condition = Condition.Used,
                AddedToInventory = now.AddDays(-30),
                Notes = "Servisováno v autorizovaném servisu"
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Škoda"),
                Model = "Octavia Combi 1.6 TDI",
                YearOfManufacture = 2018,
                Mileage = 123400,
                FuelType = FuelType.Diesel,
                BodyType = BodyType.Wagon,
                LicensePlate = "7AC 4162",
                Condition = Condition.Used,
                AddedToInventory = now.AddDays(-12)
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"),
                Model = "A4 Avant 40 TFSI",
                YearOfManufacture = 2020,
                Mileage = 60500,
                FuelType = FuelType.Petrol,
                BodyType = BodyType.Wagon,
                LicensePlate = "2BC 9043",
                Condition = Condition.Used,
                AddedToInventory = now.AddDays(-20)
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Toyota"),
                Model = "Corolla 1.8 Hybrid",
                YearOfManufacture = 2021,
                Mileage = 38000,
                FuelType = FuelType.Hybrid,
                BodyType = BodyType.Hatchback,
                LicensePlate = "8AT 1185",
                Condition = Condition.Used,
                AddedToInventory = now.AddDays(-7)
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"),
                Model = "Passat 2.0 TDI",
                YearOfManufacture = 2017,
                Mileage = 156200,
                FuelType = FuelType.Diesel,
                BodyType = BodyType.Sedan,
                LicensePlate = "6AL 7721",
                Condition = Condition.Used
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Mercedes-Benz"),
                Model = "C 200d",
                YearOfManufacture = 2019,
                Mileage = 91000,
                FuelType = FuelType.Diesel,
                BodyType = BodyType.Sedan,
                LicensePlate = "9AM 3201",
                Condition = Condition.Used
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Ford"),
                Model = "Focus 1.0 EcoBoost",
                YearOfManufacture = 2018,
                Mileage = 112300,
                FuelType = FuelType.Petrol,
                BodyType = BodyType.Hatchback,
                LicensePlate = "3AZ 6459",
                Condition = Condition.Used
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Hyundai"),
                Model = "Tucson 1.6 T-GDi",
                YearOfManufacture = 2022,
                Mileage = 21000,
                FuelType = FuelType.Petrol,
                BodyType = BodyType.SUV,
                LicensePlate = "1BB 9024",
                Condition = Condition.Used
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Ford"), Model = "Focus 1.0 EcoBoost", YearOfManufacture = 2021,
                Mileage = 36033, FuelType = FuelType.Hybrid, BodyType = BodyType.Convertible, LicensePlate = "7WB 7837",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "Jazz 1.5 Hybrid", YearOfManufacture = 2019,
                Mileage = 148114, FuelType = FuelType.Electric, BodyType = BodyType.Sedan, LicensePlate = "8AK 9887",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Mercedes"), Model = "C-Class C200", YearOfManufacture = 2024,
                Mileage = 46163, FuelType = FuelType.Other, BodyType = BodyType.Sedan, LicensePlate = "7TD 1184",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Hyundai"), Model = "i30 1.0 T-GDi", YearOfManufacture = 2019,
                Mileage = 20389, FuelType = FuelType.Petrol, BodyType = BodyType.Convertible, LicensePlate = "6ST 3461",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "Civic 1.5 Turbo", YearOfManufacture = 2019,
                Mileage = 50240, FuelType = FuelType.Petrol, BodyType = BodyType.Other, LicensePlate = "6YX 6137",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Škoda"), Model = "Kamiq 1.0 TSI", YearOfManufacture = 2023,
                Mileage = 49441, FuelType = FuelType.Petrol, BodyType = BodyType.Coupe, LicensePlate = "8VK 7950",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"), Model = "Tiguan 2.0 TDI", YearOfManufacture = 2022,
                Mileage = 27936, FuelType = FuelType.Electric, BodyType = BodyType.Wagon, LicensePlate = "1WY 2680",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("BMW"), Model = "5 Series 520d", YearOfManufacture = 2024,
                Mileage = 34720, FuelType = FuelType.Petrol, BodyType = BodyType.SUV, LicensePlate = "7FQ 8161",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Ford"), Model = "Fiesta 1.0", YearOfManufacture = 2020,
                Mileage = 61101, FuelType = FuelType.Diesel, BodyType = BodyType.SUV, LicensePlate = "8WF 8736",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("BMW"), Model = "X3 xDrive20d", YearOfManufacture = 2018,
                Mileage = 136039, FuelType = FuelType.Diesel, BodyType = BodyType.Convertible,
                LicensePlate = "5OB 5219", Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "CR-V 1.5 Turbo", YearOfManufacture = 2019,
                Mileage = 48329, FuelType = FuelType.Hybrid, BodyType = BodyType.Wagon, LicensePlate = "7CQ 7245",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Mercedes"), Model = "GLC 220d", YearOfManufacture = 2021,
                Mileage = 131536, FuelType = FuelType.Electric, BodyType = BodyType.Coupe, LicensePlate = "6HB 0401",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Mercedes"), Model = "GLC 220d", YearOfManufacture = 2021,
                Mileage = 84500, FuelType = FuelType.Other, BodyType = BodyType.Other, LicensePlate = "8CC 0609",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "HR-V 1.5", YearOfManufacture = 2022,
                Mileage = 112086, FuelType = FuelType.Other, BodyType = BodyType.Wagon, LicensePlate = "6JI 8921",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"), Model = "Golf 1.5 TSI", YearOfManufacture = 2022,
                Mileage = 37508, FuelType = FuelType.Other, BodyType = BodyType.Sedan, LicensePlate = "2GB 4591",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Škoda"), Model = "Octavia 1.5 TSI", YearOfManufacture = 2024,
                Mileage = 127165, FuelType = FuelType.Electric, BodyType = BodyType.SUV, LicensePlate = "5GJ 7220",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "Civic 1.5 Turbo", YearOfManufacture = 2022,
                Mileage = 72952, FuelType = FuelType.Petrol, BodyType = BodyType.Coupe, LicensePlate = "7YS 0806",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"), Model = "A4 40 TFSI", YearOfManufacture = 2018,
                Mileage = 57811, FuelType = FuelType.Other, BodyType = BodyType.Hatchback, LicensePlate = "1AT 2371",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Škoda"), Model = "Superb 2.0 TSI", YearOfManufacture = 2018,
                Mileage = 141915, FuelType = FuelType.Electric, BodyType = BodyType.Convertible,
                LicensePlate = "5TB 1961", Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "CR-V 1.5 Turbo", YearOfManufacture = 2019,
                Mileage = 60288, FuelType = FuelType.Other, BodyType = BodyType.Coupe, LicensePlate = "4LZ 0342",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Škoda"), Model = "Octavia 1.5 TSI", YearOfManufacture = 2024,
                Mileage = 58616, FuelType = FuelType.Other, BodyType = BodyType.Other, LicensePlate = "8OB 6585",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"), Model = "ID.3 Electric", YearOfManufacture = 2021,
                Mileage = 89640, FuelType = FuelType.Petrol, BodyType = BodyType.Convertible, LicensePlate = "2KI 4601",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "Civic 1.5 Turbo", YearOfManufacture = 2024,
                Mileage = 67018, FuelType = FuelType.Other, BodyType = BodyType.Other, LicensePlate = "4OO 6902",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "Civic 1.5 Turbo", YearOfManufacture = 2022,
                Mileage = 13222, FuelType = FuelType.Hybrid, BodyType = BodyType.Coupe, LicensePlate = "7GB 8601",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Kia"), Model = "Sorento 2.2 CRDi", YearOfManufacture = 2020,
                Mileage = 145539, FuelType = FuelType.Petrol, BodyType = BodyType.Hatchback, LicensePlate = "7MC 4791",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Kia"), Model = "Ceed 1.6 CRDi", YearOfManufacture = 2023,
                Mileage = 112195, FuelType = FuelType.Diesel, BodyType = BodyType.Coupe, LicensePlate = "3NW 4494",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"), Model = "A3 35 TFSI", YearOfManufacture = 2023,
                Mileage = 25641, FuelType = FuelType.Hybrid, BodyType = BodyType.Convertible, LicensePlate = "3CT 9554",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "HR-V 1.5", YearOfManufacture = 2020,
                Mileage = 131401, FuelType = FuelType.Hybrid, BodyType = BodyType.SUV, LicensePlate = "3GR 9927",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Škoda"), Model = "Octavia 1.5 TSI", YearOfManufacture = 2024,
                Mileage = 80895, FuelType = FuelType.Electric, BodyType = BodyType.Hatchback, LicensePlate = "4KO 6597",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Ford"), Model = "Fiesta 1.0", YearOfManufacture = 2023,
                Mileage = 95033, FuelType = FuelType.Hybrid, BodyType = BodyType.Hatchback, LicensePlate = "9IA 7543",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Mercedes"), Model = "GLC 220d", YearOfManufacture = 2021,
                Mileage = 85681, FuelType = FuelType.Diesel, BodyType = BodyType.Coupe, LicensePlate = "2TR 8373",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Kia"), Model = "Sorento 2.2 CRDi", YearOfManufacture = 2023,
                Mileage = 18384, FuelType = FuelType.Diesel, BodyType = BodyType.Sedan, LicensePlate = "2NQ 3033",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Ford"), Model = "Mustang 5.0", YearOfManufacture = 2021,
                Mileage = 106099, FuelType = FuelType.Electric, BodyType = BodyType.Sedan, LicensePlate = "3RV 8483",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"), Model = "A3 35 TFSI", YearOfManufacture = 2024,
                Mileage = 65961, FuelType = FuelType.Diesel, BodyType = BodyType.Other, LicensePlate = "5BV 6473",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"), Model = "ID.3 Electric", YearOfManufacture = 2023,
                Mileage = 49046, FuelType = FuelType.Hybrid, BodyType = BodyType.Other, LicensePlate = "1LR 2885",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("BMW"), Model = "X3 xDrive20d", YearOfManufacture = 2022,
                Mileage = 56246, FuelType = FuelType.Diesel, BodyType = BodyType.Hatchback, LicensePlate = "5ID 8113",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"), Model = "A4 40 TFSI", YearOfManufacture = 2022,
                Mileage = 88767, FuelType = FuelType.Other, BodyType = BodyType.Sedan, LicensePlate = "5OJ 4016",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("BMW"), Model = "5 Series 520d", YearOfManufacture = 2019,
                Mileage = 45530, FuelType = FuelType.Petrol, BodyType = BodyType.Wagon, LicensePlate = "8LN 2819",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"), Model = "Q5 40 TDI", YearOfManufacture = 2019,
                Mileage = 89630, FuelType = FuelType.Petrol, BodyType = BodyType.Wagon, LicensePlate = "4FD 3597",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Toyota"), Model = "RAV4 2.5 Hybrid", YearOfManufacture = 2021,
                Mileage = 52516, FuelType = FuelType.Hybrid, BodyType = BodyType.Coupe, LicensePlate = "4JE 3838",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "Civic 1.5 Turbo", YearOfManufacture = 2020,
                Mileage = 48076, FuelType = FuelType.Electric, BodyType = BodyType.Convertible,
                LicensePlate = "9CD 2366", Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Kia"), Model = "Niro Hybrid", YearOfManufacture = 2021,
                Mileage = 123330, FuelType = FuelType.Other, BodyType = BodyType.SUV, LicensePlate = "9LG 3832",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"), Model = "Tiguan 2.0 TDI", YearOfManufacture = 2022,
                Mileage = 102475, FuelType = FuelType.Electric, BodyType = BodyType.Hatchback,
                LicensePlate = "1VY 5617", Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "CR-V 1.5 Turbo", YearOfManufacture = 2023,
                Mileage = 88512, FuelType = FuelType.Petrol, BodyType = BodyType.SUV, LicensePlate = "4KQ 2434",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Hyundai"), Model = "i30 1.0 T-GDi", YearOfManufacture = 2022,
                Mileage = 12279, FuelType = FuelType.Other, BodyType = BodyType.Coupe, LicensePlate = "2BM 9053",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Toyota"), Model = "Camry 2.5", YearOfManufacture = 2022,
                Mileage = 124153, FuelType = FuelType.Petrol, BodyType = BodyType.Coupe, LicensePlate = "3RK 3308",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"), Model = "Passat 2.0 TSI", YearOfManufacture = 2021,
                Mileage = 43371, FuelType = FuelType.Hybrid, BodyType = BodyType.Convertible, LicensePlate = "7ZX 7157",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Ford"), Model = "Mustang 5.0", YearOfManufacture = 2024,
                Mileage = 105372, FuelType = FuelType.Diesel, BodyType = BodyType.Wagon, LicensePlate = "3GJ 4269",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"), Model = "A4 40 TFSI", YearOfManufacture = 2019,
                Mileage = 15878, FuelType = FuelType.Electric, BodyType = BodyType.SUV, LicensePlate = "5UX 1690",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"), Model = "Tiguan 2.0 TDI", YearOfManufacture = 2019,
                Mileage = 109140, FuelType = FuelType.Petrol, BodyType = BodyType.Coupe, LicensePlate = "9UU 1569",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("BMW"), Model = "3 Series 320i", YearOfManufacture = 2019,
                Mileage = 3726, FuelType = FuelType.Other, BodyType = BodyType.Wagon, LicensePlate = "4KH 0072",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"), Model = "Q5 40 TDI", YearOfManufacture = 2024,
                Mileage = 18384, FuelType = FuelType.Electric, BodyType = BodyType.Other, LicensePlate = "9AK 3181",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Hyundai"), Model = "Tucson 1.6 T-GDi", YearOfManufacture = 2022,
                Mileage = 57840, FuelType = FuelType.Electric, BodyType = BodyType.Sedan, LicensePlate = "9CV 0531",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Kia"), Model = "Ceed 1.6 CRDi", YearOfManufacture = 2018,
                Mileage = 105620, FuelType = FuelType.Diesel, BodyType = BodyType.Coupe, LicensePlate = "4DM 3984",
                Condition = Condition.Refurbished, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Audi"), Model = "A4 40 TFSI", YearOfManufacture = 2024,
                Mileage = 148937, FuelType = FuelType.Electric, BodyType = BodyType.Hatchback,
                LicensePlate = "2TV 6566", Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Volkswagen"), Model = "Tiguan 2.0 TDI", YearOfManufacture = 2022,
                Mileage = 121600, FuelType = FuelType.Hybrid, BodyType = BodyType.Sedan, LicensePlate = "7SP 4298",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "CR-V 1.5 Turbo", YearOfManufacture = 2022,
                Mileage = 143806, FuelType = FuelType.Hybrid, BodyType = BodyType.Wagon, LicensePlate = "5CL 2383",
                Condition = Condition.Damaged, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Honda"), Model = "CR-V 1.5 Turbo", YearOfManufacture = 2023,
                Mileage = 81679, FuelType = FuelType.Hybrid, BodyType = BodyType.SUV, LicensePlate = "8YY 9083",
                Condition = Condition.Used, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Hyundai"), Model = "i30 1.0 T-GDi", YearOfManufacture = 2021,
                Mileage = 19724, FuelType = FuelType.Petrol, BodyType = BodyType.Sedan, LicensePlate = "4TF 4882",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            },
            new Vehicle
            {
                ManufacturerId = GetManufacturerId("Toyota"), Model = "Corolla 1.8 Hybrid", YearOfManufacture = 2024,
                Mileage = 32323, FuelType = FuelType.Petrol, BodyType = BodyType.Sedan, LicensePlate = "4BG 5890",
                Condition = Condition.New, AddedToInventory = DateTime.Now
            }
        };

        // Additional safety: ensure license plates are unique before inserting
        var existingPlates = new HashSet<string>(db.Vehicles.AsNoTracking().Select(v => v.LicensePlate));
        var newOnes = vehicles.Where(v => !existingPlates.Contains(v.LicensePlate)).ToList();
        if (newOnes.Count > 0)
        {
            db.Vehicles.AddRange(newOnes);
            db.SaveChanges();
        }
    }
}
