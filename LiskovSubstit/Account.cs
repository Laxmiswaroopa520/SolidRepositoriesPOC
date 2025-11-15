namespace LiskovSubstitutionPrinciple

{
    using System;
    public abstract class Account
    {
        public abstract void DisplayAccountType();
    }

    public interface IWithdrawable
    {
        void Withdraw(decimal amount);
    }

}
