using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class clsOrderTest
{
    [TestMethod]
    public void InstanceOK()
    {
        clsOrder anOrder = new clsOrder();
        Assert.IsNotNull(anOrder);
    }

    [TestMethod]
    public void OrderIdPropertyOK()
    {
        clsOrder anOrder = new clsOrder();
        int testData = 1;
        anOrder.OrderId = testData;
        Assert.AreEqual(testData, anOrder.OrderId);
    }

    [TestMethod]
    public void CustomerIdPropertyOK()
    {
        clsOrder anOrder = new clsOrder();
        int testData = 14;
        anOrder.CustomerId = testData;
        Assert.AreEqual(testData, anOrder.CustomerId);
    }

    [TestMethod]
    public void ProductIdPropertyOK()
    {
        clsOrder anOrder = new clsOrder();
        int testData = 3;
        anOrder.ProductId = testData;
        Assert.AreEqual(testData, anOrder.ProductId);
    }

    [TestMethod]
    public void OrderDatePropertyOK()
    {
        clsOrder anOrder = new clsOrder();
        DateTime testData = DateTime.Now.Date;
        anOrder.OrderDate = testData;
        Assert.AreEqual(testData, anOrder.OrderDate);
    }

    [TestMethod]
    public void QuantityPropertyOK()
    {
        clsOrder anOrder = new clsOrder();
        int testData = 2;
        anOrder.Quantity = testData;
        Assert.AreEqual(testData, anOrder.Quantity);
    }

    [TestMethod]
    public void OrderStatusPropertyOK()
    {
        clsOrder anOrder = new clsOrder();
        string testData = "Processing";
        anOrder.OrderStatus = testData;
        Assert.AreEqual(testData, anOrder.OrderStatus);
    }

    [TestMethod]
    public void IsPaidPropertyOK()
    {
        clsOrder anOrder = new clsOrder();
        bool testData = true;
        anOrder.IsPaid = testData;
        Assert.AreEqual(testData, anOrder.IsPaid);
    }

    [TestMethod]
    public void ValidMethodOK()
    {
        clsOrder anOrder = new clsOrder();
        string error = anOrder.Valid("14", "3", DateTime.Now.Date.ToShortDateString(), "2", "Processing");
        Assert.AreEqual("", error);
    }

    [TestMethod]
    public void CustomerIdMinLessOne()
    {
        clsOrder anOrder = new clsOrder();
        string error = anOrder.Valid("0", "3", DateTime.Now.Date.ToShortDateString(), "2", "Processing");
        Assert.AreNotEqual("", error);
    }

    [TestMethod]
    public void ProductIdMinLessOne()
    {
        clsOrder anOrder = new clsOrder();
        string error = anOrder.Valid("14", "0", DateTime.Now.Date.ToShortDateString(), "2", "Processing");
        Assert.AreNotEqual("", error);
    }

    [TestMethod]
    public void OrderDateFutureDate()
    {
        clsOrder anOrder = new clsOrder();
        string error = anOrder.Valid("14", "3", DateTime.Now.Date.AddDays(1).ToShortDateString(), "2", "Processing");
        Assert.AreNotEqual("", error);
    }

    [TestMethod]
    public void QuantityMinLessOne()
    {
        clsOrder anOrder = new clsOrder();
        string error = anOrder.Valid("14", "3", DateTime.Now.Date.ToShortDateString(), "0", "Processing");
        Assert.AreNotEqual("", error);
    }

    [TestMethod]
    public void OrderStatusMinLessOne()
    {
        clsOrder anOrder = new clsOrder();
        string error = anOrder.Valid("14", "3", DateTime.Now.Date.ToShortDateString(), "2", "");
        Assert.AreNotEqual("", error);
    }

    [TestMethod]
    public void OrderStatusMaxPlusOne()
    {
        clsOrder anOrder = new clsOrder();
        string orderStatus = "This order status is far too long";
        string error = anOrder.Valid("14", "3", DateTime.Now.Date.ToShortDateString(), "2", orderStatus);
        Assert.AreNotEqual("", error);
    }
}
