using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class clsOrderCollectionTest
{
    private clsOrder MakeOrder(int orderId, string orderStatus)
    {
        clsOrder order = new clsOrder();

        order.OrderId = orderId;
        order.CustomerId = 14;
        order.ProductId = 3;
        order.OrderDate = DateTime.Now.Date;
        order.Quantity = 2;
        order.OrderStatus = orderStatus;
        order.IsPaid = true;

        return order;
    }

    [TestMethod]
    public void InstanceOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();
        Assert.IsNotNull(allOrders);
    }

    [TestMethod]
    public void OrdersListPropertyOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();
        List<clsOrder> testList = new List<clsOrder>();
        clsOrder testOrder = MakeOrder(1, "Processing");

        testList.Add(testOrder);
        allOrders.OrdersList = testList;

        Assert.AreEqual(testList, allOrders.OrdersList);
    }

    [TestMethod]
    public void ThisOrderPropertyOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();
        clsOrder testOrder = MakeOrder(1, "Processing");

        allOrders.ThisOrder = testOrder;

        Assert.AreEqual(testOrder, allOrders.ThisOrder);
    }

    [TestMethod]
    public void CountPropertyOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();
        List<clsOrder> testList = new List<clsOrder>();

        testList.Add(MakeOrder(1, "Processing"));
        allOrders.OrdersList = testList;

        Assert.AreEqual(1, allOrders.Count);
    }

    [TestMethod]
    public void AddMethodOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();
        clsOrder testOrder = MakeOrder(0, "Processing");

        allOrders.ThisOrder = testOrder;
        int newOrderId = allOrders.Add();

        Assert.AreEqual(1, newOrderId);
        Assert.AreEqual(1, allOrders.Count);
    }

    [TestMethod]
    public void UpdateMethodOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();

        allOrders.OrdersList.Add(MakeOrder(1, "Pending"));
        allOrders.ThisOrder = MakeOrder(1, "Dispatched");
        allOrders.Update();

        Assert.AreEqual("Dispatched", allOrders.OrdersList[0].OrderStatus);
    }

    [TestMethod]
    public void DeleteMethodOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();

        allOrders.OrdersList.Add(MakeOrder(1, "Processing"));
        allOrders.ThisOrder = MakeOrder(1, "Processing");
        allOrders.Delete();

        Assert.AreEqual(0, allOrders.Count);
    }

    [TestMethod]
    public void FindMethodOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();

        allOrders.OrdersList.Add(MakeOrder(1, "Processing"));
        bool found = allOrders.Find(1);

        Assert.IsTrue(found);
        Assert.AreEqual(1, allOrders.ThisOrder.OrderId);
    }

    [TestMethod]
    public void FindMethodNotFound()
    {
        clsOrderCollection allOrders = new clsOrderCollection();

        allOrders.OrdersList.Add(MakeOrder(1, "Processing"));
        bool found = allOrders.Find(99);

        Assert.IsFalse(found);
    }

    [TestMethod]
    public void FilterByStatusMethodOK()
    {
        clsOrderCollection allOrders = new clsOrderCollection();

        allOrders.OrdersList.Add(MakeOrder(1, "Pending"));
        allOrders.OrdersList.Add(MakeOrder(2, "Dispatched"));
        allOrders.FilterByStatus("Dispatched");

        Assert.AreEqual(1, allOrders.Count);
        Assert.AreEqual("Dispatched", allOrders.OrdersList[0].OrderStatus);
    }
}
