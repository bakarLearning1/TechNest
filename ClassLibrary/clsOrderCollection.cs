using System;
using System.Collections.Generic;

public class clsOrderCollection
{
    private List<clsOrder> mOrdersList = new List<clsOrder>();
    private clsOrder mThisOrder = new clsOrder();

    public List<clsOrder> OrdersList
    {
        get
        {
            return mOrdersList;
        }
        set
        {
            mOrdersList = value;
        }
    }

    public int Count
    {
        get
        {
            return mOrdersList.Count;
        }
    }

    public clsOrder ThisOrder
    {
        get
        {
            return mThisOrder;
        }
        set
        {
            mThisOrder = value;
        }
    }

    public int Add()
    {
        clsOrder newOrder = CopyOrder(mThisOrder);
        newOrder.OrderId = GetNextOrderId();
        mOrdersList.Add(newOrder);
        return newOrder.OrderId;
    }

    public void Update()
    {
        int index = FindIndex(mThisOrder.OrderId);

        if (index != -1)
        {
            mOrdersList[index] = CopyOrder(mThisOrder);
        }
    }

    public void Delete()
    {
        int index = FindIndex(mThisOrder.OrderId);

        if (index != -1)
        {
            mOrdersList.RemoveAt(index);
        }
    }

    public bool Find(int orderId)
    {
        int index = FindIndex(orderId);

        if (index == -1)
        {
            return false;
        }

        mThisOrder = CopyOrder(mOrdersList[index]);
        return true;
    }

    public void FilterByStatus(string orderStatus)
    {
        if (string.IsNullOrWhiteSpace(orderStatus))
        {
            return;
        }

        List<clsOrder> filteredOrders = new List<clsOrder>();

        foreach (clsOrder order in mOrdersList)
        {
            if (order.OrderStatus != null &&
                order.OrderStatus.IndexOf(orderStatus, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                filteredOrders.Add(order);
            }
        }

        mOrdersList = filteredOrders;
    }

    private int FindIndex(int orderId)
    {
        for (int index = 0; index < mOrdersList.Count; index++)
        {
            if (mOrdersList[index].OrderId == orderId)
            {
                return index;
            }
        }

        return -1;
    }

    private int GetNextOrderId()
    {
        int highestOrderId = 0;

        foreach (clsOrder order in mOrdersList)
        {
            if (order.OrderId > highestOrderId)
            {
                highestOrderId = order.OrderId;
            }
        }

        return highestOrderId + 1;
    }

    private clsOrder CopyOrder(clsOrder order)
    {
        clsOrder copy = new clsOrder();

        copy.OrderId = order.OrderId;
        copy.CustomerId = order.CustomerId;
        copy.ProductId = order.ProductId;
        copy.OrderDate = order.OrderDate;
        copy.Quantity = order.Quantity;
        copy.OrderStatus = order.OrderStatus;
        copy.IsPaid = order.IsPaid;

        return copy;
    }
}
