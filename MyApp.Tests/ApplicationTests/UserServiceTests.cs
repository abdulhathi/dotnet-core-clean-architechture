using FluentAssertions;
using Moq;
using MyApp.Application.Interfaces;
using MyApp.Application.Services;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;
using Xunit;

namespace MyApp.Tests.ApplicationTests;

public class UserServiceTests
{
    [Fact]
    public async Task AddUserAsync_ShouldThrow_WhenEmailEmpty()
    {
        var repo = new Mock<IUserRepository>();
        var service = new UserService(repo.Object);
        var user = new User { Name = "John", Email = "" };

        var act = async () => await service.AddUserAsync(user);
        await Assert.ThrowsAsync<ArgumentException>(act);
    }

    [Fact]
    public async Task GetAllUsersAsync_ReturnsEmpty_WhenRepoEmpty()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<User>());
        var service = new UserService(repo.Object);

        var result = await service.GetAllUsersAsync();
        result.Should().BeEmpty();
    }
}
