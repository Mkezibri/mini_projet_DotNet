using System.ComponentModel.DataAnnotations;
using System.Globalization;
using HotelReservation.Core.DTOs;
using HotelReservation.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HotelReservation.FrontOffice.Models;

public sealed class AdminDashboardViewModel
{
    public DashboardDto Statistiques { get; init; } = new();
    public IReadOnlyList<Alerte> Alertes { get; init; } = [];
}

public sealed class AdminRoomsViewModel
{
    public IReadOnlyList<ClientRoomDto> Chambres { get; init; } = [];
}

public sealed class AdminRoomInputModel
{
    public int IdChambre { get; set; }

    [Required, StringLength(20)]
    public string Numero { get; set; } = "";

    [Required, StringLength(100)]
    public string Type { get; set; } = "";

    [Range(0, 100)]
    public int Etage { get; set; }

    [Range(1, 20)]
    public int Capacite { get; set; } = 2;

    [ModelBinder(BinderType = typeof(InvariantDecimalModelBinder))]
    [Range(typeof(decimal), "1", "100000")]
    public decimal PrixParNuit { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(1000)]
    public string Equipements { get; set; } = "";

    public bool EnMaintenance { get; set; }
}

public sealed class InvariantDecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (value == ValueProviderResult.None)
            return Task.CompletedTask;

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
        if (decimal.TryParse(value.FirstValue, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal amount))
            bindingContext.Result = ModelBindingResult.Success(amount);
        else
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Saisissez un tarif valide.");

        return Task.CompletedTask;
    }
}
