using FluentValidation.TestHelper;
using OrderSystem.Application.Features.Orders.Commands;
using Xunit;

namespace OrderSystem.UnitTests.Application.Features.Orders.Commands;

public class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validator;

    public CreateOrderCommandValidatorTests()
    {
        _validator = new CreateOrderCommandValidator();
    }

    [Fact]
    public void Should_Have_Error_When_ShippingAddress_Is_Null()
    {
        var command = new CreateOrderCommand { ShippingAddress = null };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.ShippingAddress);
    }

    [Fact]
    public void Should_Have_Error_When_Items_List_Is_Empty()
    {
        var command = new CreateOrderCommand { Items = new List<OrderItemDto>() };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Command_Is_Valid()
    {
        var command = new CreateOrderCommand
        {
            ShippingAddress = new AddressDto
            {
                Street = "Main St",
                City = "New York",
                State = "NY",
                Country = "USA",
                ZipCode = "10001"
            },
            Items = new List<OrderItemDto>
            {
                new OrderItemDto { ProductId = 1, Quantity = 1 }
            }
        };

        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
