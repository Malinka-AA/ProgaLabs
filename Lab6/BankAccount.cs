using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6;

public class BankAccount
{
    private double _balance;
    private readonly string _accountNumber;
    private readonly ITransactionLogger? _logger;

    public BankAccount(string accountNumber, double balance = 0)
        : this(accountNumber, balance, null)
    {
    }

    public BankAccount(string accountNumber, double balance,
        ITransactionLogger? logger)
    {
        if (!double.IsFinite(balance) || balance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(balance));
        }

        _accountNumber = accountNumber;
        _balance = balance;
        _logger = logger;
    }

    public void Deposit(double amount)
    {
        if (!double.IsFinite(amount) || amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (!double.IsFinite(_balance + amount))
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        _balance += amount;
        _logger?.Log(_accountNumber, "Deposit", amount);
    }

    public void Withdraw(double amount)
    {
        if (!double.IsFinite(amount) || amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (amount > _balance)
        {
            throw new ArgumentException("Insufficient funds");
        }

        _balance -= amount;
        _logger?.Log(_accountNumber, "Withdraw", amount);
    }

    public double GetBalance()
    {
        return _balance;
    }
}
