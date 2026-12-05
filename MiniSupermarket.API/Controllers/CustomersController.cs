using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Authorize(Roles = "Admin,Cashier")]
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private static readonly object CustomersLock = new();
    private static readonly List<Customer> Customers =
    [
        new() { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
        new() { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
        new() { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10 },
        new() { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
        new() { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" }
    ];
    private static int _nextId = Customers.Count + 1;

    [HttpGet]
    public IActionResult GetAll()
    {
        lock (CustomersLock)
        {
            return Ok(Customers.ToArray());
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        lock (CustomersLock)
        {
            var customer = Customers.Find(item => item.CustomerId == id);
            return customer is null
                ? NotFound(new { message = "Không tìm thấy khách hàng!" })
                : Ok(customer);
        }
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
        }

        keyword = keyword.Trim();
        lock (CustomersLock)
        {
            var matches = Customers.FindAll(customer =>
                customer.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || customer.PhoneNumber.Contains(keyword, StringComparison.Ordinal));
            return Ok(matches);
        }
    }

    [HttpPost]
    public IActionResult Create(Customer customer)
    {
        if (ValidateCustomer(customer) is { } error)
        {
            return error;
        }

        lock (CustomersLock)
        {
            if (Customers.Exists(item => item.PhoneNumber == customer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            customer.CustomerId = _nextId++;
            Customers.Add(customer);
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Customer customer)
    {
        if (ValidateCustomer(customer) is { } error)
        {
            return error;
        }

        lock (CustomersLock)
        {
            int index = Customers.FindIndex(item => item.CustomerId == id);
            if (index < 0)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            if (Customers.Exists(item => item.CustomerId != id && item.PhoneNumber == customer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            customer.CustomerId = id;
            Customers[index] = customer;
            return NoContent();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        lock (CustomersLock)
        {
            int removed = Customers.RemoveAll(item => item.CustomerId == id);
            return removed == 0
                ? NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" })
                : NoContent();
        }
    }

    private BadRequestObjectResult? ValidateCustomer(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.CustomerName) || string.IsNullOrWhiteSpace(customer.PhoneNumber))
        {
            return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
        }

        if (customer.RewardPoints < 0)
        {
            return BadRequest(new { message = "Điểm tích lũy không được âm!" });
        }

        customer.CustomerName = customer.CustomerName.Trim();
        customer.PhoneNumber = customer.PhoneNumber.Trim();
        return null;
    }
}
