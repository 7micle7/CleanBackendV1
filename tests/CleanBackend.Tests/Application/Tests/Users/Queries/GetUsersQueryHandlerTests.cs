using AutoMapper;
using CleanBackend.Application.Common.Pagination;
using CleanBackend.Application.Interfaces;
using CleanBackend.Application.Users.Dtos;
using CleanBackend.Application.Users.Queries.GetAllUsers;
using CleanBackend.Domain.Entities;
using Moq;

namespace CleanBackend.Tests.Application.Tests.Users.Queries;

public class GetUsersQueryHandlerTests
{
    private readonly Mock<IUserRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetUsersQueryHandler _handler;

    public GetUsersQueryHandlerTests()
    {
        _mockRepository = new Mock<IUserRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetUsersQueryHandler(_mockRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ReturnsPagedResult()
    {
        // Arrange
        var query = new GetUsersQuery(Page: 1, PageSize: 10, Search: null);
        var users = new List<User>
        {
            new() { Id = 1, Name = "John", Surname = "Doe", Email = "john@example.com", Password = "hash1", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Name = "Jane", Surname = "Smith", Email = "jane@example.com", Password = "hash2", CreatedAt = DateTime.UtcNow }
        };
        var userDtos = new List<UserDto>
        {
            new() { Id = 1, Name = "John", Surname = "Doe", Email = "john@example.com", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Name = "Jane", Surname = "Smith", Email = "jane@example.com", CreatedAt = DateTime.UtcNow }
        };

        _mockRepository
            .Setup(r => r.GetPagedAsync(query.Page, query.PageSize, query.Search))
            .ReturnsAsync((users.AsReadOnly(), 2));

        _mockMapper
            .Setup(m => m.Map<IReadOnlyList<UserDto>>(It.IsAny<IReadOnlyList<User>>()))
            .Returns(userDtos.AsReadOnly());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(2, result.Items.Count);
        _mockRepository.Verify(r => r.GetPagedAsync(query.Page, query.PageSize, query.Search), Times.Once);
        _mockMapper.Verify(m => m.Map<IReadOnlyList<UserDto>>(It.IsAny<IReadOnlyList<User>>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithSearch_ReturnsFilteredResults()
    {
        // Arrange
        var searchTerm = "John";
        var query = new GetUsersQuery(Page: 1, PageSize: 10, Search: searchTerm);
        var users = new List<User>
        {
            new() { Id = 1, Name = "John", Surname = "Doe", Email = "john@example.com", Password = "hash1", CreatedAt = DateTime.UtcNow }
        };
        var userDtos = new List<UserDto>
        {
            new() { Id = 1, Name = "John", Surname = "Doe", Email = "john@example.com", CreatedAt = DateTime.UtcNow }
        };

        _mockRepository
            .Setup(r => r.GetPagedAsync(query.Page, query.PageSize, searchTerm))
            .ReturnsAsync((users.AsReadOnly(), 1));

        _mockMapper
            .Setup(m => m.Map<IReadOnlyList<UserDto>>(It.IsAny<IReadOnlyList<User>>()))
            .Returns(userDtos.AsReadOnly());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal("John", result.Items[0].Name);
        _mockRepository.Verify(r => r.GetPagedAsync(query.Page, query.PageSize, searchTerm), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyResults_ReturnsEmptyPagedResult()
    {
        // Arrange
        var query = new GetUsersQuery(Page: 1, PageSize: 10, Search: null);
        var emptyUsers = new List<User>().AsReadOnly();
        var emptyUserDtos = new List<UserDto>().AsReadOnly();

        _mockRepository
            .Setup(r => r.GetPagedAsync(query.Page, query.PageSize, query.Search))
            .ReturnsAsync((emptyUsers, 0));

        _mockMapper
            .Setup(m => m.Map<IReadOnlyList<UserDto>>(It.IsAny<IReadOnlyList<User>>()))
            .Returns(emptyUserDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
    }

    [Fact]
    public async Task Handle_WithDifferentPageSize_ReturnsCorrectPagination()
    {
        // Arrange
        var query = new GetUsersQuery(Page: 2, PageSize: 5, Search: null);
        var users = new List<User>
        {
            new() { Id = 6, Name = "User6", Surname = "Test", Email = "user6@example.com", Password = "hash6", CreatedAt = DateTime.UtcNow },
            new() { Id = 7, Name = "User7", Surname = "Test", Email = "user7@example.com", Password = "hash7", CreatedAt = DateTime.UtcNow }
        };
        var userDtos = new List<UserDto>
        {
            new() { Id = 6, Name = "User6", Surname = "Test", Email = "user6@example.com", CreatedAt = DateTime.UtcNow },
            new() { Id = 7, Name = "User7", Surname = "Test", Email = "user7@example.com", CreatedAt = DateTime.UtcNow }
        };

        _mockRepository
            .Setup(r => r.GetPagedAsync(query.Page, query.PageSize, query.Search))
            .ReturnsAsync((users.AsReadOnly(), 12));

        _mockMapper
            .Setup(m => m.Map<IReadOnlyList<UserDto>>(It.IsAny<IReadOnlyList<User>>()))
            .Returns(userDtos.AsReadOnly());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(12, result.TotalCount);
        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(2, result.Items.Count);
    }

    [Fact]
    public async Task Handle_WithPage1_ReturnsFirstPageResults()
    {
        // Arrange
        var query = new GetUsersQuery(Page: 1, PageSize: 3, Search: null);
        var users = new List<User>
        {
            new() { Id = 1, Name = "User1", Surname = "Test", Email = "user1@example.com", Password = "hash1", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Name = "User2", Surname = "Test", Email = "user2@example.com", Password = "hash2", CreatedAt = DateTime.UtcNow },
            new() { Id = 3, Name = "User3", Surname = "Test", Email = "user3@example.com", Password = "hash3", CreatedAt = DateTime.UtcNow }
        };
        var userDtos = new List<UserDto>
        {
            new() { Id = 1, Name = "User1", Surname = "Test", Email = "user1@example.com", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Name = "User2", Surname = "Test", Email = "user2@example.com", CreatedAt = DateTime.UtcNow },
            new() { Id = 3, Name = "User3", Surname = "Test", Email = "user3@example.com", CreatedAt = DateTime.UtcNow }
        };

        _mockRepository
            .Setup(r => r.GetPagedAsync(query.Page, query.PageSize, query.Search))
            .ReturnsAsync((users.AsReadOnly(), 10));

        _mockMapper
            .Setup(m => m.Map<IReadOnlyList<UserDto>>(It.IsAny<IReadOnlyList<User>>()))
            .Returns(userDtos.AsReadOnly());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.TotalCount);
        Assert.Equal(1, result.Page);
        Assert.Equal(3, result.PageSize);
        Assert.Equal(3, result.Items.Count);
    }

    [Fact]
    public async Task Handle_WithNullSearch_PassesNullToRepository()
    {
        // Arrange
        var query = new GetUsersQuery(Page: 1, PageSize: 10, Search: null);
        var emptyUsers = new List<User>().AsReadOnly();
        var emptyUserDtos = new List<UserDto>().AsReadOnly();

        _mockRepository
            .Setup(r => r.GetPagedAsync(query.Page, query.PageSize, null))
            .ReturnsAsync((emptyUsers, 0));

        _mockMapper
            .Setup(m => m.Map<IReadOnlyList<UserDto>>(It.IsAny<IReadOnlyList<User>>()))
            .Returns(emptyUserDtos);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _mockRepository.Verify(r => r.GetPagedAsync(query.Page, query.PageSize, null), Times.Once);
    }
}