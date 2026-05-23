namespace ItemNamespace
{
    class DiscountedItem : Item
    {
        private double item_discount;
        private double payment;
        private double change;

        public DiscountedItem(
            string name,
            double price,
            int quantity,
            double discount)
            : base(name, price, quantity)
        {
            item_discount = discount * 0.01;
        }

        public override double getTotalPrice()
        {
            double discountedPrice;

            discountedPrice =
                item_price - (item_price * item_discount);

            total_price =
                discountedPrice * item_quantity;

            return total_price;
        }

        public override void setPayment(double amount)
        {
            payment = amount;

            change = payment - total_price;
        }

        public double getChange()
        {
            return change;
        }
    }
}
