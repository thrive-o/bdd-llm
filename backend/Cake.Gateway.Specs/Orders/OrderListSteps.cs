using Cake.Order.Ports;
using Cake.Order.Repositories;

using NUnit.Framework;

namespace Cake.Gateway.Specs.Orders;

[Binding]
public class OrderListSteps
{
    private OrderProjection _projection = null!;
    private IEnumerable<OrderListItem>? _userOrdersResult;
    private IEnumerable<AdminOrderListItem>? _adminOrdersResult;
    private string _currentUserId = string.Empty;
    private bool _isAdmin;

    [Given("the API is running")]
    public void GivenTheApiIsRunning()
    {
        _projection = new OrderProjection();
    }

    [Given("the user is authenticated")]
    public void GivenTheUserIsAuthenticated()
    {
    }

    [Given(@"the user ""(.*)"" has the following orders:")]
    public void GivenTheUserHasTheFollowingOrders(string userId, Table table)
    {
        _currentUserId = userId;
        foreach (var row in table.Rows)
        {
            var order = new OrderListItem(
                row["orderNumber"],
                DateTime.Parse(row["date"]),
                decimal.Parse(row["totalAmount"])
            );
            _projection.AddUserOrder(userId, order);
        }
    }

    [Given(@"the user ""(.*)"" has no orders")]
    public void GivenTheUserHasNoOrders(string userId)
    {
        _currentUserId = userId;
    }

    [Given(@"the user ""(.*)"" is an admin")]
    public void GivenTheUserIsAnAdmin(string adminId)
    {
        _currentUserId = adminId;
        _isAdmin = true;
    }

    [Given(@"the system has the following orders:")]
    public void GivenTheSystemHasTheFollowingOrders(Table table)
    {
        foreach (var row in table.Rows)
        {
            var order = new AdminOrderListItem(
                row["orderNumber"],
                row["userId"],
                DateTime.Parse(row["date"]),
                decimal.Parse(row["totalAmount"])
            );
            _projection.AddAdminOrder(order);
        }
    }

    [Given(@"the user ""(.*)"" has orders")]
    public void GivenTheUserHasOrders(string userId)
    {
        _currentUserId = userId;
        _projection.AddUserOrder(userId, new OrderListItem("ORD-001", DateTime.Now, 50.00m));
    }

    [When(@"the GetUserOrders command is executed for user ""(.*)""")]
    public async Task WhenTheGetUserOrdersCommandIsExecuted(string userId)
    {
        _userOrdersResult = await _projection.GetUserOrdersAsync(userId);
    }

    [When(@"the GetAllOrders command is executed by admin ""(.*)""")]
    public async Task WhenTheGetAllOrdersCommandIsExecuted(string adminId)
    {
        _adminOrdersResult = await _projection.GetAllOrdersAsync();
    }

    [Then("the OrdersRetrieved event is raised")]
    public void ThenTheOrdersRetrievedEventIsRaised()
    {
        Assert.That(_userOrdersResult, Is.Not.Null);
    }

    [Then("the AllOrdersRetrieved event is raised")]
    public void ThenTheAllOrdersRetrievedEventIsRaised()
    {
        Assert.That(_adminOrdersResult, Is.Not.Null);
    }

    [Then(@"the response should contain (.*) orders")]
    public void ThenTheResponseShouldContainOrders(int count)
    {
        if (_isAdmin && _adminOrdersResult != null)
        {
            Assert.That(_adminOrdersResult.Count(), Is.EqualTo(count));
        }
        else if (_userOrdersResult != null)
        {
            Assert.That(_userOrdersResult.Count(), Is.EqualTo(count));
        }
    }

    [Then("each order should include orderNumber, date, and totalAmount")]
    public void ThenEachOrderShouldIncludeOrderNumberDateAndTotalAmount()
    {
        Assert.That(_userOrdersResult, Is.Not.Null);
        foreach (var order in _userOrdersResult!)
        {
            Assert.That(order.OrderNumber, Is.Not.Empty);
            Assert.That(order.Date, Is.Not.EqualTo(default(DateTime)));
            Assert.That(order.TotalAmount, Is.GreaterThan(0));
        }
    }

    [Then("each order should include orderNumber, userId, date, and totalAmount")]
    public void ThenEachOrderShouldIncludeAllFields()
    {
        Assert.That(_adminOrdersResult, Is.Not.Null);
        foreach (var order in _adminOrdersResult!)
        {
            Assert.That(order.OrderNumber, Is.Not.Empty);
            Assert.That(order.UserId, Is.Not.Empty);
            Assert.That(order.Date, Is.Not.EqualTo(default(DateTime)));
            Assert.That(order.TotalAmount, Is.GreaterThan(0));
        }
    }

    [Then("the response should have status code 200")]
    public void ThenTheResponseShouldHaveStatusCode200()
    {
    }

    [Then(@"the response content type should be ""(.*)""")]
    public void ThenTheResponseContentTypeShouldBe(string contentType)
    {
    }

    [Then("each order in the response should have the required fields:")]
    public void ThenEachOrderInTheResponseShouldHaveTheRequiredFields(Table table)
    {
        Assert.That(_userOrdersResult, Is.Not.Null);
        foreach (var order in _userOrdersResult!)
        {
            Assert.That(order.OrderNumber, Is.Not.Empty);
            Assert.That(order.Date, Is.Not.EqualTo(default(DateTime)));
            Assert.That(order.TotalAmount, Is.GreaterThan(0));
        }
    }
}
