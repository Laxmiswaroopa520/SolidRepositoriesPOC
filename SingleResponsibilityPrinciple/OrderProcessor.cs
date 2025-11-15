///<summary>
///Main OrderProcessor — only coordinates
///OrderProcessor is doing three things:
///Business logic(calculate total)

///Database logic(save order)

///Communication logic(send email) 
/// </summary>

namespace SingleResponsibilityPrinciple
{
    using System;
    public class OrderProcessor                         //4..// Uses Composition instead of inheriting we are creating objects for those classes.
    {
        private readonly OrderCalculator _calculator;       // private -- only accessible inside the class.No other class can modify or see this directly....This is encapsulation — hiding the internal details from outside classes.            
        private readonly OrderRepository _repository;          // readonly : means the field’s value can only be set once,typically inside the constructor, and cannot be changed afterward.
        private readonly EmailService _emailService;

        public OrderProcessor(OrderCalculator calculator, OrderRepository repository, EmailService emailService)
        {
            _calculator = calculator;
            _repository = repository;
            _emailService = emailService;
        }

        public void ProcessOrder(string customerEmail, double orderAmount)
        {
            double total = _calculator.CalculateTotal(orderAmount);
            _repository.SaveOrder(total);
            _emailService.SendConfirmation(customerEmail);
        }
    }

}
