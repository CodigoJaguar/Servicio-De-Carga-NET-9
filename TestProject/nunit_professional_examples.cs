using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using FluentAssertions;
using TestProject.Interfaces;
using TestProject.Clases;

// ============= 1. PRUEBAS DE SERVICIOS DE NEGOCIO =============
[TestFixture]
public class OrderServiceTests
{
    private Mock<IOrderRepository> _mockRepository;
    private Mock<IEmailService> _mockEmailService;
    private OrderService _orderService;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IOrderRepository>();
        _mockEmailService = new Mock<IEmailService>();
        _orderService = new OrderService(_mockRepository.Object, _mockEmailService.Object);
    }

    [Test]
    public async Task CreateOrder_ValidOrder_ReturnsOrderId()
    {
        // Arrange
        var order = new Order { CustomerId = 1, Amount = 100.50m };
        _mockRepository.Setup(x => x.SaveAsync(It.IsAny<Order>()))
                      .ReturnsAsync(123);

        // Act
        var result = await _orderService.CreateOrderAsync(order);

        // Assert
        Assert.That(result, Is.EqualTo(123));
        _mockRepository.Verify(x => x.SaveAsync(order), Times.Once);
        _mockEmailService.Verify(x => x.SendOrderConfirmationAsync(order), Times.Once);
    }

    [Test]
    public void CreateOrder_NullOrder_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.ThrowsAsync<ArgumentNullException>(() => 
            _orderService.CreateOrderAsync(null));
    }

    [TestCase(0)]
    [TestCase(-10)]
    public void CreateOrder_InvalidAmount_ThrowsValidationException(decimal amount)
    {
        // Arrange
        var order = new Order { CustomerId = 1, Amount = amount };

        // Act & Assert
        var ex = Assert.ThrowsAsync<ValidationException>(() => 
            _orderService.CreateOrderAsync(order));
        Assert.That(ex.Message, Does.Contain("Amount must be greater than zero"));
    }
}

// ============= 2. PRUEBAS DE CONTROLADORES WEB API =============
[TestFixture]
public class ProductsControllerTests
{
    private Mock<IProductService> _mockService;
    private ProductsController _controller;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<IProductService>();
        _controller = new ProductsController(_mockService.Object);
    }

    [Test]
    public async Task GetProduct_ExistingId_ReturnsOkWithProduct()
    {
        // Arrange
        var productId = 1;
        var product = new Product { Id = productId, Name = "Test Product" };
        _mockService.Setup(x => x.GetByIdAsync(productId))
                   .ReturnsAsync(product);

        // Act
        var result = await _controller.GetProduct(productId);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        Assert.That(okResult.StatusCode, Is.EqualTo(200));
        
        var returnedProduct = okResult.Value as Product;
        Assert.That(returnedProduct.Id, Is.EqualTo(productId));
    }

    [Test]
    public async Task GetProduct_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        _mockService.Setup(x => x.GetByIdAsync(999))
                   .ReturnsAsync((Product)null);

        // Act
        var result = await _controller.GetProduct(999);

        // Assert
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }
}

// ============= 3. PRUEBAS CON ENTITY FRAMEWORK =============
[TestFixture]
public class ProductRepositoryTests
{
    private DbContextOptions<AppDbContext> _dbOptions;
    private AppDbContext _context;
    private ProductRepository _repository;

    [SetUp]
    public void Setup()
    {
        _dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new AppDbContext(_dbOptions);
        _repository = new ProductRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context?.Dispose();
    }

    [Test]
    public async Task GetActiveProducts_ReturnsOnlyActiveProducts()
    {
        // Arrange
        await _context.Products.AddRangeAsync(
            new Product { Name = "Active1", IsActive = true },
            new Product { Name = "Active2", IsActive = true },
            new Product { Name = "Inactive", IsActive = false }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetActiveProductsAsync();

        // Assert
        Assert.That(result.Count(), Is.EqualTo(2));
        Assert.That(result.All(p => p.IsActive), Is.True);
    }
}

// ============= 4. PRUEBAS DE VALIDACIÓN =============
[TestFixture]
public class UserValidatorTests
{
    private UserValidator _validator;

    [SetUp]
    public void Setup()
    {
        _validator = new UserValidator();
    }

    [TestCase("test@example.com", true)]
    [TestCase("invalid-email", false)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public void ValidateEmail_VariousInputs_ReturnsExpectedResult(string email, bool expected)
    {
        // Act
        var result = _validator.IsValidEmail(email);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void ValidateUser_CompleteValidUser_ReturnsNoErrors()
    {
        // Arrange
        var user = new User 
        { 
            Name = "John Doe", 
            Email = "john@example.com", 
            Age = 25 
        };

        // Act
        var errors = _validator.Validate(user);

        // Assert
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void ValidateUser_InvalidUser_ReturnsExpectedErrors()
    {
        // Arrange
        var user = new User { Name = "", Email = "invalid", Age = -1 };

        // Act
        var errors = _validator.Validate(user);

        // Assert
        Assert.That(errors.Count, Is.EqualTo(3));
        Assert.That(errors, Does.Contain("Name is required"));
        Assert.That(errors, Does.Contain("Invalid email format"));
        Assert.That(errors, Does.Contain("Age must be positive"));
    }
}

// ============= 5. PRUEBAS ASÍNCRONAS CON HTTP CLIENT =============
[TestFixture]
public class ExternalApiServiceTests
{
    private Mock<HttpMessageHandler> _mockHandler;
    private HttpClient _httpClient;
    private ExternalApiService _service;

    [SetUp]
    public void Setup()
    {
        _mockHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHandler.Object)
        {
            BaseAddress = new Uri("https://api.example.com/")
        };
        _service = new ExternalApiService(_httpClient);
    }

    [Test]
    public async Task GetWeatherData_ValidCity_ReturnsWeatherInfo()
    {
        // Arrange
        var expectedJson = "{\"temperature\": 25, \"city\": \"Madrid\"}";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(expectedJson, Encoding.UTF8, "application/json")
        };

        _mockHandler.Setup(x => x.SendAsync(
            It.IsAny<HttpRequestMessage>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetWeatherAsync("Madrid");

        // Assert
        Assert.That(result.Temperature, Is.EqualTo(25));
        Assert.That(result.City, Is.EqualTo("Madrid"));
    }

    [Test]
    public void GetWeatherData_HttpException_ThrowsServiceException()
    {
        // Arrange
        _mockHandler.Setup(x => x.SendAsync(
            It.IsAny<HttpRequestMessage>(),
            It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Network error"));

        // Act & Assert
        var ex = Assert.ThrowsAsync<ServiceException>(() => 
            _service.GetWeatherAsync("InvalidCity"));
        
        Assert.That(ex.Message, Does.Contain("Failed to fetch weather data"));
    }
}

// ============= 6. PRUEBAS CON MÚLTIPLES CASOS DE DATOS =============
[TestFixture]
public class CalculatorTests
{
    private Calculator _calculator;

    [SetUp]
    public void Setup()
    {
        _calculator = new Calculator();
    }

    [TestCaseSource(nameof(DivisionTestCases))]
    public void Divide_VariousInputs_ReturnsCorrectResult(decimal dividend, decimal divisor, decimal expected)
    {
        // Act
        var result = _calculator.Divide(dividend, divisor);

        // Assert
        Assert.That(result, Is.EqualTo(expected).Within(0.001m));
    }

    private static IEnumerable<TestCaseData> DivisionTestCases()
    {
        yield return new TestCaseData(10m, 2m, 5m).SetName("Normal Division");
        yield return new TestCaseData(7m, 3m, 2.333m).SetName("Division with Decimals");
        yield return new TestCaseData(0m, 5m, 0m).SetName("Zero Dividend");
    }

    [Test]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));
    }
}

// ============= 7. PRUEBAS DE INTEGRACIÓN SIMPLES =============
[TestFixture]
[Category("Integration")]
public class DatabaseIntegrationTests
{
    private IServiceProvider _serviceProvider;
    private IUserService _userService;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        // Setup DI container con base de datos de prueba
        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("TestDb"));
        services.AddScoped<IUserService, UserService>();
        
        _serviceProvider = services.BuildServiceProvider();
        _userService = _serviceProvider.GetRequiredService<IUserService>();
    }

    [Test]
    public async Task CreateUser_ValidUser_PersistsToDatabase()
    {
        // Arrange
        var user = new User { Name = "Integration Test User", Email = "test@integration.com" };

        // Act
        var userId = await _userService.CreateUserAsync(user);

        // Assert
        Assert.That(userId, Is.GreaterThan(0));
        
        var savedUser = await _userService.GetUserAsync(userId);
        Assert.That(savedUser.Name, Is.EqualTo(user.Name));
        Assert.That(savedUser.Email, Is.EqualTo(user.Email));
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _serviceProvider?.Dispose();
    }
}

// ============= 8. PRUEBAS CON FLUENT ASSERTIONS (ALTERNATIVA MODERNA) =============
[TestFixture]
public class FluentAssertionExamples
{
    [Test]
    public void Collection_Operations_WithFluentAssertions()
    {
        // Arrange
        var numbers = new List<int> { 1, 2, 3, 4, 5 };

        // Act & Assert con FluentAssertions (más legible)
        numbers.Should().HaveCount(5)
               .And.Contain(x => x > 3)
               .And.BeInAscendingOrder();

        numbers.Should().NotBeEmpty()
               .And.OnlyContain(x => x > 0);
    }

    [Test]
    public void String_Operations_WithFluentAssertions()
    {
        // Arrange
        var text = "Hello World";

        // Act & Assert
        text.Should().StartWith("Hello")
            .And.EndWith("World")
            .And.Contain("lo Wo")
            .And.HaveLength(11);
    }
}