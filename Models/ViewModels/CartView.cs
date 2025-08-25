using System;
using MyWebApplication.Models.DomainModels;
using MyWebApplication.Models.junctionModels;

namespace MyWebApplication.Models.ViewModels;

public class CartView
{
public Cart? Cart {get;set;}

public Address ? Address {get;set;}

public ICollection <CartProduct> CartProducts {get;set;}=[];
}
