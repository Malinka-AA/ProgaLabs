using Lab6;
using Moq;
using NUnit.Framework;

namespace Lab6.Tests;

[TestFixture]
public class BankAccountTests
{
    private Mock<ITransactionLogger> _mockLogger = null!;
    private BankAccount _account = null!;

    [SetUp]
    public void SetUp()
    {
        _mockLogger = new Mock<ITransactionLogger>();
        _account = new BankAccount("123", 100, _mockLogger.Object);
    }

    [Test]
    public void Constructor_DefaultBalance()
    {
        BankAccount account = new BankAccount("123");

        Assert.That(account.GetBalance(), Is.EqualTo(0));
    }

    [TestCase(0)]
    [TestCase(100)]
    [TestCase(12.5)]
    public void Constructor_ValidBalance(double balance)
    {
        BankAccount account = new BankAccount("123", balance);

        Assert.That(account.GetBalance(), Is.EqualTo(balance));
    }

    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    [TestCase(double.NegativeInfinity)]
    public void Constructor_InvalidBalance(double balance)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new BankAccount("123", balance));
    }

    [Test]
    public void Deposit_ValidAmount()
    {
        // Arrange
        double amount = 50.5;

        // Act
        _account.Deposit(amount);

        // Assert
        Assert.That(_account.GetBalance(), Is.EqualTo(150.5));

        _mockLogger.Verify(
            logger => logger.Log("123", "Deposit", amount),
            Times.Once());

        _mockLogger.VerifyNoOtherCalls();
    }

    [TestCase(0)]
    [TestCase(-10)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    [TestCase(double.NegativeInfinity)]
    public void Deposit_InvalidAmount(double amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _account.Deposit(amount));

        Assert.That(_account.GetBalance(), Is.EqualTo(100));

        _mockLogger.VerifyNoOtherCalls();
    }

    [Test]
    public void Deposit_Overflow()
    {
        BankAccount account = new BankAccount(
            "123", double.MaxValue, _mockLogger.Object);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => account.Deposit(double.MaxValue));

        Assert.That(account.GetBalance(), Is.EqualTo(double.MaxValue));

        _mockLogger.VerifyNoOtherCalls();
    }

    [TestCase(40, 60)]
    [TestCase(100, 0)]
    [TestCase(0.5, 99.5)]
    public void Withdraw_ValidAmount(double amount, double expectedBalance)
    {
        _account.Withdraw(amount);

        Assert.That(_account.GetBalance(), Is.EqualTo(expectedBalance));

        _mockLogger.Verify(
            logger => logger.Log("123", "Withdraw", amount),
            Times.Once());

        _mockLogger.VerifyNoOtherCalls();
    }

    [Test]
    public void Withdraw_InsufficientFunds()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => _account.Withdraw(101));

        Assert.That(exception!.Message, Is.EqualTo("Insufficient funds"));

        Assert.That(_account.GetBalance(), Is.EqualTo(100));

        _mockLogger.VerifyNoOtherCalls();
    }

    [TestCase(0)]
    [TestCase(-10)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    [TestCase(double.NegativeInfinity)]
    public void Withdraw_InvalidAmount(double amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _account.Withdraw(amount));

        Assert.That(_account.GetBalance(), Is.EqualTo(100));

        _mockLogger.VerifyNoOtherCalls();
    }

    [Test]
    public void GetBalance_AfterOperations()
    {
        _account.Deposit(50);
        _account.Withdraw(30);
        _account.Deposit(10);

        Assert.That(_account.GetBalance(), Is.EqualTo(130));

        _mockLogger.Verify(
            logger => logger.Log("123", "Deposit", 50),
            Times.Once());

        _mockLogger.Verify(
            logger => logger.Log("123", "Withdraw", 30),
            Times.Once());

        _mockLogger.Verify(
            logger => logger.Log("123", "Deposit", 10),
            Times.Once());

        _mockLogger.VerifyNoOtherCalls();
    }

    [Test]
    public void Accounts_HaveIndependentBalances()
    {
        BankAccount another = new BankAccount("456", 50);

        _account.Deposit(20);
        another.Withdraw(10);

        Assert.That(_account.GetBalance(), Is.EqualTo(120));
        Assert.That(another.GetBalance(), Is.EqualTo(40));

        _mockLogger.Verify(
            logger => logger.Log("123", "Deposit", 20),
            Times.Once());

        _mockLogger.VerifyNoOtherCalls();
    }
}
