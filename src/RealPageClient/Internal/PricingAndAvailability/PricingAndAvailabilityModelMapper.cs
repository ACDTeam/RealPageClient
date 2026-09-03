using global::Shane32.RealPageClient.Models;
using Soap = global::Shane32.RealPageClient.Internal.PricingAndAvailability;

namespace Shane32.RealPageClient.Internal.PricingAndAvailability;

internal static class PricingAndAvailabilityModelMapper
{
    public static IReadOnlyList<FloorPlan> Map(Soap.FloorPlanObject[]? source)
        => Map(source, item => new FloorPlan {
            Bathrooms = item.Bathrooms,
            Bedrooms = item.Bedrooms,
            Code = item.FloorPlanCode,
            Description = item.FloorPlanDescription,
            ExcludedFromOccupancy = item.ExcludedFromOccupancy,
            GrossSquareFootage = item.GrossSquareFootage,
            GroupId = item.FloorPlanGroupID,
            GroupName = item.FloorPlanGroupName,
            Id = item.FloorPlanID,
            MarketingName = item.FloorPlanNameMarketing,
            MaximumOccupants = item.MaximumOccupants,
            MaximumRent = item.RentMax,
            MinimumRent = item.RentMin,
            Name = item.FloorPlanName,
            RentableSquareFootage = item.RentableSquareFootage,
        });

    public static IReadOnlyList<Unit> Map(Soap.ArrayOfUnitObjectUnitObject[]? source)
        => Map(source, item => new Unit {
            Accessibility = Map(item.Accessibility),
            Address = Map(item.Address),
            Availability = Map(item.Availability),
            BaseRentAmount = item.BaseRentAmount,
            DepositAmount = item.DepositAmount,
            Details = Map(item.UnitDetails),
            EffectiveRent = item.EffectiveRent,
            EffectiveRentNonRent = item.EffectiveRentNonRent,
            FloorPlan = Map(item.FloorPlan),
            FloorPlanMarketRent = item.FloorPlanMarketRent,
            NonRefundableFee = item.NonRefundFee,
            NonRevenueDescription = item.NonRevenueDescription,
            NonRevenueFlag = item.NonRevenueFlag,
            PropertyNumberId = item.PropertyNumberID,
            RentMatrix = Map(item.rentMatrix),
            UnitMarketRent = item.UnitMarketRent,
        });

    private static UnitAccessibility? Map(Soap.ArrayOfUnitObjectUnitObjectAccessibility? source)
        => source == null
            ? null
            : new UnitAccessibility {
                Hearing = source.HearingBit,
                Mobility = source.MobilityBit,
                Vision = source.VisionBit,
            };

    private static UnitAddress? Map(Soap.ArrayOfUnitObjectUnitObjectAddress? source)
        => source == null
            ? null
            : new UnitAddress {
                Address1 = source.Address1,
                Address2 = source.Address2,
                BuildingId = source.BuildingID,
                BuildingNumber = source.BuildingNumber,
                City = source.CityName,
                Country = source.CountryName,
                County = source.CountyName,
                State = source.State,
                UnitId = source.UnitID,
                UnitNumber = source.UnitNumber,
                ZipCode = source.Zip,
            };

    private static UnitAvailability? Map(Soap.ArrayOfUnitObjectUnitObjectAvailability? source)
        => source == null
            ? null
            : new UnitAvailability {
                AvailableDate = source.AvailableDate,
                IsAvailable = source.AvailableBit,
                IsMadeReady = source.MadeReadyBit,
                IsOnHold = source.UnitHoldStatus,
                IsVacant = source.VacantBit,
                LastActionCode = source.LastActionCode,
                LastActionDescription = source.LastActionDesc,
                MadeReadyDate = source.MadeReadyDate,
                UnavailableCode = source.UnavailableCode,
                VacantDate = source.VacantDate,
            };

    private static UnitFloorPlan? Map(Soap.ArrayOfUnitObjectUnitObjectFloorPlan? source)
        => source == null
            ? null
            : new UnitFloorPlan {
                Code = source.FloorPlanCode,
                GroupId = source.FloorPlanGroupID,
                GroupName = source.FloorPlanGroupName,
                Id = source.FloorPlanID,
                Name = source.FloorPlanName,
            };

    private static UnitDetails? Map(Soap.ArrayOfUnitObjectUnitObjectUnitDetails? source)
        => source == null
            ? null
            : new UnitDetails {
                Bathrooms = source.Bathrooms,
                Bedrooms = source.Bedrooms,
                Description = source.Description,
                FloorNumber = source.FloorNumber,
                GrossSquareFootage = source.GrossSqFtCount,
                Notes = source.NoteDescription,
                RentableSquareFootage = source.RentSqFtCount,
            };

    private static UnitRentMatrix? Map(Soap.ArrayOfUnitObjectUnitObjectRentMatrix? source)
        => source == null
            ? null
            : new UnitRentMatrix {
                LeaseTerm = source.LeaseTerm,
                MaximumLeaseTerm = source.LeaseTermMax,
                MinimumLeaseTerm = source.LeaseTermMin,
                NeededByDate = source.NeededByDate,
                PropertyId = source.PropertyID,
                Rows = Map(source.row, Map),
            };

    private static UnitRentMatrixRow Map(Soap.ArrayOfUnitObjectUnitObjectRentMatrixRow source)
        => new UnitRentMatrixRow {
            Building = source.Building,
            LeaseEndDate = source.LeaseEndDate,
            LeaseStartDate = source.LeaseStartDate,
            MakeReadyDate = source.MakeReadyDate,
            MaximumRent = source.MaxRent,
            MinimumRent = source.MinRent,
            OptionGroups = Map(source.options, Map),
            QuoteId = source.YsQuoteId,
            Rent = source.Rent,
            Unit = source.Unit,
        };

    private static UnitRentMatrixOptionGroup Map(Soap.ArrayOfUnitObjectUnitObjectRentMatrixRowOptions source)
        => new UnitRentMatrixOptionGroup {
            LeaseStartDate = source.LeaseStartDate,
            Options = Map(source.option, Map),
        };

    private static UnitRentMatrixOption Map(Soap.ArrayOfUnitObjectUnitObjectRentMatrixRowOptionsOption source)
        => new UnitRentMatrixOption {
            Concessions = Map(source.Concessions, Map),
            IsBest = source.Best,
            LeaseEndDate = source.LeaseEndDate,
            LeaseTerm = source.LeaseTerm,
            Rent = source.Rent,
        };

    private static RentConcession Map(Soap.ArrayOfUnitObjectUnitObjectRentMatrixRowOptionsOptionConcessions source)
        => new RentConcession {
            MonthlyFixed = source.MonthlyFixed,
            MonthlyPercent = source.MonthlyPercent,
            Months = source.Months,
            OneTimeFixed = source.OneTimeFixed,
            Total = source.Total,
        };

    private static TDestination[] Map<TSource, TDestination>(
        TSource[]? source,
        Func<TSource, TDestination> map)
        => source == null || source.Length == 0
            ? Array.Empty<TDestination>()
            : Array.ConvertAll(source, item => map(item));
}
