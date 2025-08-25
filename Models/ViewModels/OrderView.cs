using System;
using MyWebApplication.Models.DomainModels;

namespace MyWebApplication.Models.ViewModels;

public class OrderView
{
    public Order? Order { get; set; }
    public ICollection<Order> Orders { get; set; } = [];

}
