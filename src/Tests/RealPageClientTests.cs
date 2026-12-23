using Microsoft.Extensions.DependencyInjection;
using Shane32.RealPageClient;
using Shane32.RealPageClient.Internal.PricingAndAvailability;
using Shane32.RealPageClient.Models;
using PublicRealPageClient = global::Shane32.RealPageClient.RealPageClient;
using Soap = global::Shane32.RealPageClient.Internal.PricingAndAvailability;

namespace Shane32.RealPageClient.Tests;

public class RealPageClientTests
{
    [Fact]
    public void AddRealPageClient_registers_the_public_service_as_a_singleton()
    {
        var services = new ServiceCollection();
        services.AddRealPageClient();

        using var provider = services.BuildServiceProvider();

        var first = provider.GetRequiredService<PublicRealPageClient>();
        var second = provider.GetRequiredService<PublicRealPageClient>();
        Assert.Same(first, second);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Public_operations_honor_an_already_canceled_token(bool getFloorPlans)
    {
        var services = new ServiceCollection();
        services.AddRealPageClient();
        using var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<PublicRealPageClient>();
        var cancellationToken = new CancellationToken(canceled: true);

        if (getFloorPlans) {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => service.GetFloorPlanListAsync(cancellationToken: cancellationToken));
        } else {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => service.GetUnitListAsync(cancellationToken: cancellationToken));
        }
    }

    [Fact]
    public void Unit_list_without_criteria_disables_the_RealPage_result_cap()
    {
        var criterion = Assert.Single(ServiceSoapClientFactory.CreateUnitListCriteria(null, siteId: 123, pmcId: 456));

        Assert.Equal("LimitResults", criterion.Name);
        Assert.Equal("False", criterion.SingleValue);
        Assert.Equal(123, criterion.SiteID);
        Assert.Equal(456, criterion.PmcID);
    }

    [Theory]
    [InlineData(null, "False")]
    [InlineData("True", "True")]
    [InlineData("False", "False")]
    public void Unit_list_preserves_filters_and_an_explicit_result_cap(string? suppliedCap, string expectedCap)
    {
        var criteria = new List<UnitListCriteria> {
            new UnitListCriteria { Name = UnitListCriteriaName.NumberBedrooms, SingleValue = "2" },
        };
        if (suppliedCap != null)
            criteria.Add(new UnitListCriteria { Name = UnitListCriteriaName.LimitResults, SingleValue = suppliedCap });

        var result = ServiceSoapClientFactory.CreateUnitListCriteria(criteria, siteId: 123, pmcId: 456);

        Assert.Collection(result,
            criterion => {
                Assert.Equal("NumberBedrooms", criterion.Name);
                Assert.Equal("2", criterion.SingleValue);
            },
            criterion => {
                Assert.Equal("LimitResults", criterion.Name);
                Assert.Equal(expectedCap, criterion.SingleValue);
            });
    }

    [Fact]
    public void Floor_plan_responses_are_copied_to_public_models()
    {
        var source = new Soap.FloorPlanObject {
            Bathrooms = "2",
            Bedrooms = "3",
            FloorPlanCode = "C1",
            FloorPlanDescription = "Corner apartment",
            ExcludedFromOccupancy = "false",
            GrossSquareFootage = "1250",
            FloorPlanGroupID = "10",
            FloorPlanGroupName = "Three bedroom",
            FloorPlanID = 42,
            FloorPlanNameMarketing = "The Corner",
            MaximumOccupants = "6",
            RentMax = "2500.00",
            RentMin = "2200.00",
            FloorPlanName = "C1 Standard",
            RentableSquareFootage = "1200",
        };

        var result = Assert.Single(PricingAndAvailabilityModelMapper.Map(new[] { source }));

        Assert.Equal(42, result.Id);
        Assert.Equal("C1", result.Code);
        Assert.Equal("C1 Standard", result.Name);
        Assert.Equal("The Corner", result.MarketingName);
        Assert.Equal("3", result.Bedrooms);
        Assert.Equal("2", result.Bathrooms);
        Assert.Equal("2200.00", result.MinimumRent);
        Assert.Equal("2500.00", result.MaximumRent);
    }

    [Fact]
    public void Unit_responses_are_copied_to_public_models()
    {
        var source = new Soap.ArrayOfUnitObjectUnitObject {
            PropertyNumberID = 123,
            BaseRentAmount = 1800m,
            Address = new Soap.ArrayOfUnitObjectUnitObjectAddress {
                Address1 = "100 Main Street",
                CityName = "Richmond",
                State = "VA",
                UnitNumber = "201",
                Zip = "23220",
            },
            FloorPlan = new Soap.ArrayOfUnitObjectUnitObjectFloorPlan {
                FloorPlanID = 42,
                FloorPlanCode = "C1",
            },
            rentMatrix = new Soap.ArrayOfUnitObjectUnitObjectRentMatrix {
                PropertyID = "123",
                row = new[] {
                    new Soap.ArrayOfUnitObjectUnitObjectRentMatrixRow {
                        Unit = "201",
                        Rent = "1800.00",
                        options = new[] {
                            new Soap.ArrayOfUnitObjectUnitObjectRentMatrixRowOptions {
                                option = new[] {
                                    new Soap.ArrayOfUnitObjectUnitObjectRentMatrixRowOptionsOption {
                                        Best = true,
                                        LeaseTerm = "12",
                                        Concessions = new[] {
                                            new Soap.ArrayOfUnitObjectUnitObjectRentMatrixRowOptionsOptionConcessions {
                                                Total = "500.00",
                                            },
                                        },
                                    },
                                },
                            },
                        },
                    },
                },
            },
        };

        var result = Assert.Single(PricingAndAvailabilityModelMapper.Map(new[] { source }));

        Assert.Equal(123, result.PropertyNumberId);
        Assert.Equal(1800m, result.BaseRentAmount);
        Assert.Equal("201", result.Address!.UnitNumber);
        Assert.Equal(42, result.FloorPlan!.Id);
        var row = Assert.Single(result.RentMatrix!.Rows);
        Assert.Equal("1800.00", row.Rent);
        var option = Assert.Single(Assert.Single(row.OptionGroups).Options);
        Assert.True(option.IsBest);
        Assert.Equal("12", option.LeaseTerm);
        Assert.Equal("500.00", Assert.Single(option.Concessions).Total);
    }
}
