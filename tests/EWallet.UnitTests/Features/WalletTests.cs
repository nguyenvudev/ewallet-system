using EWallet.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace EWallet.UnitTests.Features;

public class WalletTests
{
    [Fact]
    public void Debit_WithSufficientBalance_ShouldDecreaseBalance()
    {
        // Arrange
        var wallet = new Wallet { Balance = 1_000_000 };

        // Act
        wallet.Debit(500_000);

        // Assert
        wallet.Balance.Should().Be(500_000);
    }

    [Fact]
    public void Debit_WithInsufficientBalance_ShouldThrowException()
    {
        // Arrange
        var wallet = new Wallet { Balance = 100_000 };

        // Act & Assert
        var act = () => wallet.Debit(500_000);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Insufficient balance.");
    }

    [Fact]
    public void Credit_ShouldIncreaseBalance()
    {
        // Arrange
        var wallet = new Wallet { Balance = 500_000 };

        // Act
        wallet.Credit(200_000);

        // Assert
        wallet.Balance.Should().Be(700_000);
    }

    [Fact]
    public void Debit_WithZeroAmount_ShouldThrowException()
    {
        var wallet = new Wallet { Balance = 1_000_000 };
        var act = () => wallet.Debit(0);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Amount must be positive.");
    }
}
