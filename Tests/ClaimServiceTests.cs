using Microsoft.EntityFrameworkCore;
using CMCS.Models;
using CMCS.Data;
using CMCS.Services;
using Xunit;

namespace CMCS.Tests
{
	public class ClaimServiceTests
	{
		private readonly ApplicationDbContext _context;
		private readonly ClaimService _claimService;

		public ClaimServiceTests()
		{
			var options = new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase(databaseName: "TestDatabase")
				.Options;

			_context = new ApplicationDbContext(options);
			_claimService = new ClaimService(_context);
		}

		[Fact]
		public async Task SubmitClaim_ValidClaim_ReturnsSuccess()
		{
			// Arrange
			var claim = new Claim
			{
				LecturerId = "LEC001",
				HoursWorked = 40,
				HourlyRate = 200,
				AdditionalNotes = "Test claim"
			};

			// Act
			var result = await _claimService.SubmitClaimAsync(claim);

			// Assert
			Assert.True(result.Success);
			Assert.Equal(ClaimStatus.Pending, claim.Status);
		}

		[Fact]
		public async Task SubmitClaim_InvalidHours_ReturnsError()
		{
			// Arrange
			var claim = new Claim
			{
				LecturerId = "LEC001",
				HoursWorked = 0, // Invalid hours
				HourlyRate = 200
			};

			// Act
			var result = await _claimService.SubmitClaimAsync(claim);

			// Assert
			Assert.False(result.Success);
			Assert.Contains("Hours worked must be", result.ErrorMessage);
		}

		[Fact]
		public async Task ApproveClaim_ValidClaim_UpdatesStatus()
		{
			// Arrange
			var claim = new Claim
			{
				LecturerId = "LEC001",
				HoursWorked = 40,
				HourlyRate = 200,
				Status = ClaimStatus.Pending
			};
			_context.Claims.Add(claim);
			await _context.SaveChangesAsync();

			// Act
			var result = await _claimService.ApproveClaimAsync(claim.Id, "COORD001");

			// Assert
			Assert.True(result.Success);
			Assert.Equal(ClaimStatus.Approved, claim.Status);
			Assert.NotNull(claim.DecisionDate);
		}

		[Fact]
		public async Task CalculateTotalAmount_CorrectCalculation()
		{
			// Arrange
			var claim = new Claim
			{
				HoursWorked = 40,
				HourlyRate = 200
			};

			// Act
			var total = claim.TotalAmount;

			// Assert
			Assert.Equal(8000, total);
		}
	}
}