///<summary>
/// Handle emails separately
/// </summary>


namespace SingleResponsibilityPrinciple
{
    using System;
    public class EmailService                               //3
    {
        public void SendConfirmation(string customerEmail)
        {
            Console.WriteLine($"Confirmation email sent to {customerEmail}");
        }
    }

}
