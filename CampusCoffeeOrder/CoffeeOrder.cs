
using System;

namespace CampusCoffeeOrder
{
    public class CoffeeOrder
    {
        // Private fields
        private string _customerName;
        private string _drink;
        private int _quantity;
        private bool _isPaid;

        // Constructor
        public CoffeeOrder(string customerName, string drink, int quantity)
        {
            _customerName = customerName;
            _drink = drink;
            _quantity = quantity;
            _isPaid = false;
        }

        // Properties
        public string CustomerName
        {
            get { return _customerName; }
        }

        public string Drink
        {
            get { return _drink; }
        }

        public int Quantity
        {
            get { return _quantity; }
        }

        public bool IsPaid
        {
            get { return _isPaid; }
        }

        // Method to mark the order as paid
        public void MarkAsPaid()
        {
            _isPaid = true;
        }

        // Method to return an order summary
        public string GetOrderSummary()
        {
            return $"{_customerName} ordered {_quantity} {_drink}(s).";
        }
    }
}
