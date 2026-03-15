using System;

namespace LS_3;

public class BankAccount
{
    int _accountId;
    decimal _balance;
    public string OwnerName { get; set; }
    bool isFrozen;
    public BankAccount(int account, decimal balance, string ownerName)
    {
        _accountId = account;
        _balance = balance;
        OwnerName = ownerName;
    }
    public void Withdraw(decimal amount)
    {
        if (isFrozen == true)
        {
            System.Console.WriteLine("Your account is frozen!");
            return;
        }
        else if(amount > _balance)
        {
            System.Console.WriteLine("Your have no money");
            return;
        }
        else
        {
            _balance -= amount;
        }
    }
    public void Deposit(decimal amount)
    {
        if (isFrozen == true)
        {
            System.Console.WriteLine("Your account is frozen!");
            return;
        }
        else
        {
            _balance += amount;
        }
    }
    public void FreezeAccount()
    {
        isFrozen = true;
    }
    public void UnfreezeAccount()
    {
        isFrozen = false;
    }

    public void GetBalance()
    {
        System.Console.WriteLine(_balance);
    }
}
