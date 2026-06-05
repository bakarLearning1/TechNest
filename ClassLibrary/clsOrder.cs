using System;

public class clsOrder
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public DateTime OrderDate { get; set; }
    public int Quantity { get; set; }
    public string OrderStatus { get; set; }
    public bool IsPaid { get; set; }

    public string Valid(string customerId, string productId, string orderDate, string quantity, string orderStatus)
    {
        string error = "";

        if (!int.TryParse(customerId, out int parsedCustomerId) || parsedCustomerId <= 0)
        {
            error += "Customer ID must be a positive number. ";
        }

        if (!int.TryParse(productId, out int parsedProductId) || parsedProductId <= 0)
        {
            error += "Product ID must be a positive number. ";
        }

        if (!DateTime.TryParse(orderDate, out DateTime parsedOrderDate))
        {
            error += "Order date must be a valid date. ";
        }
        else if (parsedOrderDate > DateTime.Now)
        {
            error += "Order date cannot be in the future. ";
        }

        if (!int.TryParse(quantity, out int parsedQuantity) || parsedQuantity <= 0)
        {
            error += "Quantity must be greater than zero. ";
        }

        if (string.IsNullOrWhiteSpace(orderStatus))
        {
            error += "Order status cannot be blank. ";
        }

        if (!string.IsNullOrEmpty(orderStatus) && orderStatus.Length > 30)
        {
            error += "Order status cannot be more than 30 characters. ";
        }

        return error;
    }
}
