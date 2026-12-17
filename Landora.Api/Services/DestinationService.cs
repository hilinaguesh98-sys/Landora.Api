using Landora.Api.Mappings;
using Landora.Api.Models;

namespace Landora.Api.Services;

public sealed class DestinationService : IDestinationService
{
    private static readonly IReadOnlyList<Destination> Destinations =
    [
        new Destination
        {
            Id = 1,
            Name = "Rock-Hewn Churches of Lalibela",
            Region = "Amhara",
            Description = "A remarkable complex of medieval churches carved directly into volcanic rock. Admission arrangements and fees can vary by visitor and itinerary.",
            EntryFeeETB = null
        },
        new Destination
        {
            Id = 2,
            Name = "Fasil Ghebbi",
            Region = "Amhara",
            Description = "A UNESCO-listed royal enclosure in Gondar, with castles and ceremonial buildings from the Gondarine period.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 3,
            Name = "Simien Mountains National Park",
            Region = "Amhara",
            Description = "A dramatic highland landscape of escarpments, alpine plateaus, and endemic wildlife, with guided treks available.",
            EntryFeeETB = 200m
        },
        new Destination
        {
            Id = 4,
            Name = "Bale Mountains National Park",
            Region = "Oromia",
            Description = "A high-altitude wilderness of juniper forest, the Sanetti Plateau, and habitats for Ethiopian wolves.",
            EntryFeeETB = 200m
        },
        new Destination
        {
            Id = 5,
            Name = "Wenchi Crater Lake",
            Region = "Oromia",
            Description = "A scenic volcanic crater lake surrounded by green highlands, with walking, boat trips, and local guides.",
            EntryFeeETB = 200m
        },
        new Destination
        {
            Id = 6,
            Name = "Aksum Archaeological Sites",
            Region = "Tigray",
            Description = "Ancient stelae, royal tombs, and archaeological remains from the historic Aksumite civilization.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 7,
            Name = "Gheralta Rock-Hewn Churches",
            Region = "Tigray",
            Description = "Historic churches set high in the sandstone cliffs of Gheralta, reached by hikes with local guides.",
            EntryFeeETB = null
        },
        new Destination
        {
            Id = 8,
            Name = "Konso Cultural Landscape",
            Region = "Southern Ethiopia",
            Description = "A terraced cultural landscape of fortified villages, stone-walled fields, and distinctive wooden markers.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 9,
            Name = "Nech Sar National Park",
            Region = "Southern Ethiopia",
            Description = "A protected landscape between Lakes Abaya and Chamo, known for savannah wildlife and boat excursions.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 10,
            Name = "Lower Omo Valley",
            Region = "Southern Ethiopia",
            Description = "A region of exceptional cultural and archaeological significance; visits should be arranged respectfully with local communities.",
            EntryFeeETB = null
        },
        new Destination
        {
            Id = 11,
            Name = "National Museum of Ethiopia",
            Region = "Addis Ababa",
            Description = "A city museum with archaeological, historical, and artistic collections, including the fossil remains of Lucy.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 12,
            Name = "Unity Park",
            Region = "Addis Ababa",
            Description = "A public heritage and recreation site in the National Palace compound, with gardens and curated exhibits.",
            EntryFeeETB = 500m
        }
    ];

    public IReadOnlyList<DestinationDto> Search(string? region, int page, int limit)
    {
        IEnumerable<Destination> results = Destinations;
        if (!string.IsNullOrWhiteSpace(region))
        {
            results = results.Where(destination =>
                string.Equals(destination.Region, region, StringComparison.OrdinalIgnoreCase));
        }

        var offset = (long)(page - 1) * limit;
        if (offset > int.MaxValue)
        {
            return [];
        }

        return results
            .OrderBy(destination => destination.Id)
            .Skip((int)offset)
            .Take(limit)
            .Select(destination => destination.ToDto())
            .ToArray();
    }

    public DestinationDto? GetById(int id) =>
        Destinations.FirstOrDefault(destination => destination.Id == id)?.ToDto();
}
