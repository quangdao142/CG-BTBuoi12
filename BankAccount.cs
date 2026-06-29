namespace CG_BTBuoi12
{
    public class BankAccount
    {
        public string Owner;
        private int balance;

        public int ShowBalance()
        {
            return balance;
        }

        public void Deposit(int amount)
        {
            balance += amount;
        }

        public void WithDraw(int amount)
        {
            if (balance < amount) return;
            balance -= amount;
        }
    }
}
