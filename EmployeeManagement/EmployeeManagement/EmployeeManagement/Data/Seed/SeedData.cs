using EmployeeManagement.Models.Entities;

namespace EmployeeManagement.Data.Seed
{
    /// <summary>
    /// Sample master data inserted by the migrations (HasData). IDs must stay fixed:
    /// changing them produces a migration that deletes and re-inserts rows.
    /// </summary>
    public static class SeedData
    {
        public static readonly Department[] Departments =
        [
            new() { Id = 1, Name = "Human Resources" },
            new() { Id = 2, Name = "Information Technology" },
            new() { Id = 3, Name = "Finance" },
            new() { Id = 4, Name = "Sales" },
            new() { Id = 5, Name = "Marketing" },
            new() { Id = 6, Name = "Operations" }
        ];

        public static readonly Country[] Countries =
        [
            new() { Id = 1, Name = "India" }
        ];

        public static readonly State[] States =
        [
            new() { Id = 1, Name = "Maharashtra", CountryId = 1 },
            new() { Id = 2, Name = "Karnataka",   CountryId = 1 },
            new() { Id = 3, Name = "Delhi",       CountryId = 1 },
            new() { Id = 4, Name = "Gujarat",     CountryId = 1 },
            new() { Id = 5, Name = "Tamil Nadu",  CountryId = 1 },
            new() { Id = 6, Name = "Telangana",   CountryId = 1 }
        ];

        public static readonly City[] Cities =
        [
            new() { Id = 1,  Name = "Mumbai",        StateId = 1 },
            new() { Id = 2,  Name = "Pune",          StateId = 1 },
            new() { Id = 3,  Name = "Pimpri",        StateId = 1 },
            new() { Id = 4,  Name = "Chinchwad",     StateId = 1 },
            new() { Id = 5,  Name = "Navi Mumbai",   StateId = 1 },
            new() { Id = 6,  Name = "Bengaluru",     StateId = 2 },
            new() { Id = 7,  Name = "Mysuru",        StateId = 2 },
            new() { Id = 8,  Name = "New Delhi",     StateId = 3 },
            new() { Id = 9,  Name = "Ahmedabad",     StateId = 4 },
            new() { Id = 10, Name = "Gandhinagar",   StateId = 4 },
            new() { Id = 11, Name = "Chennai",       StateId = 5 },
            new() { Id = 12, Name = "Hyderabad",     StateId = 6 },
            new() { Id = 13, Name = "Secunderabad",  StateId = 6 }
        ];

        // 411033 and 500003 each map to two cities, to exercise the
        // "multiple cities for one pincode" requirement.
        public static readonly Pincode[] Pincodes =
        [
            new() { Id = 1,  Code = "400001", CityId = 1 },
            new() { Id = 2,  Code = "411001", CityId = 2 },
            new() { Id = 3,  Code = "411033", CityId = 3 },
            new() { Id = 4,  Code = "411033", CityId = 4 },
            new() { Id = 5,  Code = "400703", CityId = 5 },
            new() { Id = 6,  Code = "560001", CityId = 6 },
            new() { Id = 7,  Code = "560066", CityId = 6 },
            new() { Id = 8,  Code = "570001", CityId = 7 },
            new() { Id = 9,  Code = "110001", CityId = 8 },
            new() { Id = 10, Code = "380001", CityId = 9 },
            new() { Id = 11, Code = "382010", CityId = 10 },
            new() { Id = 12, Code = "600001", CityId = 11 },
            new() { Id = 13, Code = "500081", CityId = 12 },
            new() { Id = 14, Code = "500003", CityId = 12 },
            new() { Id = 15, Code = "500003", CityId = 13 }
        ];
    }
}
