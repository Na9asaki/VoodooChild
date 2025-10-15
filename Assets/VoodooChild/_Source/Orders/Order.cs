using System.Collections.Generic;

namespace VoodooChild._Source.Orders
{
    public class Order
    {
        public string Description { get; private set; }
        
        public OrderCompleteCondition Condition { get; private set; }
        public List<OrderResultSO>  Results { get; private set; }

        public Order(OrderSO so)
        {
            Description = so.Description;
            Condition = new OrderCompleteCondition(so);
            Results = so.OrderResults;
        }
    }
}