using Fines.Core.Dtos;
using Fines.Core.Enums;
using Fines.Data;
using Fines.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Fines.Tests
{
    public class FinesRepositoryTests
    {
        // Each test gets an isolated in-memory store so they don't share state.
        private static FinesDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<FinesDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new FinesDbContext(options);
        }

        private static FinesDbContext CreateSeededContext()
        {
            var context = CreateContext();

            context.Vehicles.AddRange(
                new VehicleEntity { Id = 1, RegistrationNumber = "ABC123" },
                new VehicleEntity { Id = 2, RegistrationNumber = "XYZ789" },
                new VehicleEntity { Id = 3, RegistrationNumber = "ABC999" });

            context.Customers.AddRange(
                new CustomerEntity { Id = 1, CompanyName = "Acme Corporation Ltd" },
                new CustomerEntity { Id = 2, CompanyName = "Tech Solutions UK" },
                new CustomerEntity { Id = 3, CompanyName = "Global Logistics Services" });

            context.Fines.AddRange(
                new FinesEntity { Id = 1, FineNo = "FN-001", FineDate = new DateTime(2024, 1, 15, 14, 30, 0), FineType = FineType.Speeding, VehicleId = 1, VehicleDriverName = "John Doe", CustomerId = 1 },
                new FinesEntity { Id = 2, FineNo = "FN-002", FineDate = new DateTime(2024, 1, 20, 9, 0, 0), FineType = FineType.Parking, VehicleId = 2, VehicleDriverName = "Jane Smith", CustomerId = 2 },
                new FinesEntity { Id = 3, FineNo = "FN-003", FineDate = new DateTime(2024, 2, 5, 8, 0, 0), FineType = FineType.Speeding, VehicleId = 3, VehicleDriverName = "Bob Johnson", CustomerId = 3 });

            context.SaveChanges();
            return context;
        }

        [Fact]
        public async Task GetFinesAsync_WithNoFilters_ReturnsAllFines()
        {
            using var context = CreateSeededContext();
            var repository = new FinesRepository(context);

            var result = (await repository.GetFinesAsync(new FineFilter())).ToList();

            Assert.Equal(3, result.Count);
        }

        [Fact]
        public async Task GetFinesAsync_WithNoFilters_ProjectsJoinedFields()
        {
            using var context = CreateSeededContext();
            var repository = new FinesRepository(context);

            var result = (await repository.GetFinesAsync(new FineFilter())).ToList();

            var fine = result.Single(f => f.Id == 1);
            Assert.Equal("FN-001", fine.FineNo);
            Assert.Equal(FineType.Speeding, fine.FineType);
            Assert.Equal("ABC123", fine.VehicleRegNo);
            Assert.Equal("John Doe", fine.VehicleDriverName);
            Assert.Equal("Acme Corporation Ltd", fine.CustomerName);
        }

        [Fact]
        public async Task GetFinesAsync_FilteringByFineDate_IgnoresTimeOfDay()
        {
            using var context = CreateSeededContext();
            var repository = new FinesRepository(context);

            var filter = new FineFilter { FineDate = new DateTime(2024, 1, 15, 0, 0, 0) };
            var result = (await repository.GetFinesAsync(filter)).ToList();

            Assert.Single(result);
            Assert.Equal(1, result[0].Id);
        }

        [Fact]
        public async Task GetFinesAsync_FilteringByFineType_ReturnsOnlyThatType()
        {
            using var context = CreateSeededContext();
            var repository = new FinesRepository(context);

            var filter = new FineFilter { FineType = FineType.Speeding };
            var result = (await repository.GetFinesAsync(filter)).ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, f => Assert.Equal(FineType.Speeding, f.FineType));
        }

        [Fact]
        public async Task GetFinesAsync_FilteringByVehicleRegNo_MatchesSubstring()
        {
            using var context = CreateSeededContext();
            var repository = new FinesRepository(context);

            var filter = new FineFilter { VehicleRegNo = "ABC" };
            var result = (await repository.GetFinesAsync(filter)).ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, f => Assert.Contains("ABC", f.VehicleRegNo));
        }

        [Fact]
        public async Task GetFinesAsync_WithMultipleFilters_AppliesAll()
        {
            using var context = CreateSeededContext();
            var repository = new FinesRepository(context);

            var filter = new FineFilter { FineType = FineType.Speeding, VehicleRegNo = "ABC123" };
            var result = (await repository.GetFinesAsync(filter)).ToList();

            Assert.Single(result);
            Assert.Equal(1, result[0].Id);
        }

        [Fact]
        public async Task GetFinesAsync_WhenNothingMatches_ReturnsEmptyCollection()
        {
            using var context = CreateSeededContext();
            var repository = new FinesRepository(context);

            var filter = new FineFilter { VehicleRegNo = "NOPE" };
            var result = await repository.GetFinesAsync(filter);

            Assert.Empty(result);
        }
    }
}
