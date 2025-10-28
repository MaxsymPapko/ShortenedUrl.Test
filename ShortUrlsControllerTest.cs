using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Controllers;
using UrlShortener.Api.Models;
using UrlShortener.Api.Data;
using Xunit;

namespace UrlShortener.Test
{
	public class ShortUrlsControllerTests
	{
		[Fact]
		public async Task GetAll_ReturnsAllShortUrls()
		{
			// Arrange
			var options = new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			using var context = new ApplicationDbContext(options);

			context.ShortUrls.Add(new ShortUrl
			{
				Id = 1,
				OriginalUrl = "https://github.com/MaxsymPapko",
				ShortCode = "abc123",
				CreatedById = "test-user",
				CreatedAt = DateTime.UtcNow
			});
			context.SaveChanges();

			var userManager = GetMockUserManager(); // потрібно мати мок UserManager
			var controller = new ShortUrlsController(context, userManager);

			// Act
			var actionResult = await controller.GetAll();
			var okResult = actionResult as OkObjectResult;

			// Assert
			Assert.NotNull(okResult);
			var list = okResult?.Value as List<ShortUrl>;
			Assert.NotNull(list);
			Assert.True(list.Count > 0);
		}

		// Метод для мока UserManager
		private static UserManager<ApplicationUser> GetMockUserManager()
		{
			var store = new Mock<IUserStore<ApplicationUser>>();
			return new UserManager<ApplicationUser>(
				store.Object, null, null, null, null, null, null, null, null);
		}
	}
}
