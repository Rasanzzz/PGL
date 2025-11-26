using Dummy.Data;
using Dummy.Tests.TestHelpers;
using EntityGraphQL;
using Moq;

namespace Dummy.Test;

[TestClass]
public class Orders
{
    /// <summary>
    /// Write a test that edits an existing order’s title AND quantity.
    /// You may create the order using a mutation or directly in the DB.
    /// Assert the order’s values change, and side effects apply correctly.
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    [TestMethod]
    public void CanEditOrderTitleAndQuantity()
    {
        var (db, provider) = TestDbFactory.CreateContextWithDI();
        var schema = GraphQLTestHelper.CreateSchema();
        
        // Create order
        var createReq = new QueryRequest
        {
            Query = @"mutation($title: String!, $quantity: Int!) {
                createOrder(title: $title, quantity: $quantity) { id title quantity }
            }",
            Variables = new QueryVariables { { "title", "Test" }, { "quantity", "5" } }
        };
        var createRes = schema.ExecuteRequest(createReq, db, provider, null, null);
        int id = ((dynamic)createRes.Data["createOrder"]).id;
        
        // Edit order
        var editReq = new QueryRequest
        {
            Query = @"mutation($id: Int!, $title: String!, $quantity: Int!) {
                editOrder(id: $id, title: $title, quantity: $quantity) { id title quantity }
            }",
            Variables = new QueryVariables { { "id", id }, { "title", "Updated" }, { "quantity", "10" } }
        };
        var editRes = schema.ExecuteRequest(editReq, db, provider, null, null);
        
        // Assert
        var order = db.Orders.First(o => o.Id == id);
        Assert.AreEqual("Updated", order.Title);
        Assert.AreEqual(10, order.Quantity);
    }

    /// <summary>
    /// Attempting to delete an order that still has an associated item should produce an error.
    /// Assert that:
    /// - The mutation fails
    /// - The order still exists
    /// - The item still exists
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    [TestMethod]
    public void CantDeleteOrderWithAnItem()
    {
        var (db, provider) = TestDbFactory.CreateContextWithDI();
        var schema = GraphQLTestHelper.CreateSchema();
        
        // Get first item and create order linked to it
        var item = db.Items.First();
        var order = new Dummy.Data.Entities.Order { ItemId = item.Id, Title = "Test", Quantity = 5 };
        db.Orders.Add(order);
        db.SaveChanges();
        int orderId = order.Id;
        
        // Try to delete order with item
        var deleteReq = new QueryRequest
        {
            Query = @"mutation($id: Int!) {
                deleteOrder(id: $id) { id }
            }",
            Variables = new QueryVariables { { "id", orderId } }
        };
        var deleteRes = schema.ExecuteRequest(deleteReq, db, provider, null, null);
        
        // Assert mutation failed and order still exists
        Assert.IsTrue(deleteRes.Errors?.Any() ?? false, "Expected mutation to fail");
        Assert.IsNotNull(db.Orders.FirstOrDefault(o => o.Id == orderId));
    }
    
    /// <summary>
    /// Use Moq to force the validator to return false for titles containing whitespace.
    /// Assert the mutation produces an error, and no data is changed.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    [TestMethod]
    public void CreateOrderFailsWhenTitleHasWhiteSpace()
    {
        var validator = new Mock<IOrderValidator>();
        validator.Setup(v => v.ValidateWhiteSpace(It.IsAny<string>())).Returns(false);
        validator.Setup(v => v.ValidateTitleLength(It.IsAny<string>())).Returns(true);
        
        var (db, _) = TestDbFactory.CreateContextWithDI(validator.Object);
        var schema = GraphQLTestHelper.CreateSchema();
        
        // Try to create order with whitespace in title
        var createReq = new QueryRequest
        {
            Query = @"mutation($title: String!, $quantity: Int!) {
                createOrder(title: $title, quantity: $quantity) { id title }
            }",
            Variables = new QueryVariables { { "title", "Test Order" }, { "quantity", "5" } }
        };
        var createRes = schema.ExecuteRequest(createReq, db, null, null, null);
        
        // Assert mutation failed and no order was created
        Assert.IsTrue(createRes.Errors?.Any() ?? false, "Expected mutation to fail");
        Assert.AreEqual(0, db.Orders.Count());
    }

}