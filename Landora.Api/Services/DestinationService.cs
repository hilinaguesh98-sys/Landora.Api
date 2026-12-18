using Landora.Api.Mappings;
using Landora.Api.Models;
using System.Collections.Concurrent;

namespace Landora.Api.Services;

public sealed class DestinationService : IDestinationService
{
    private static readonly Destination[] SeedDestinations =
    [
        new Destination
        {
            Id = 1,
            Name = "Rock-Hewn Churches of Lalibela",
            Region = "Amhara",
            Category = "Religious",
            Description = "A remarkable complex of medieval churches carved directly into volcanic rock. Admission arrangements and fees can vary by visitor and itinerary.",
            EntryFeeETB = null
        },
        new Destination
        {
            Id = 2,
            Name = "Fasil Ghebbi",
            Region = "Amhara",
            Category = "Historical",
            Description = "A UNESCO-listed royal enclosure in Gondar, with castles and ceremonial buildings from the Gondarine period.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 3,
            Name = "Simien Mountains National Park",
            Region = "Amhara",
            Category = "Nature",
            Description = "A dramatic highland landscape of escarpments, alpine plateaus, and endemic wildlife, with guided treks available.",
            EntryFeeETB = 200m
        },
        new Destination
        {
            Id = 4,
            Name = "Bale Mountains National Park",
            Region = "Oromia",
            Category = "Nature",
            Description = "A high-altitude wilderness of juniper forest, the Sanetti Plateau, and habitats for Ethiopian wolves.",
            EntryFeeETB = 200m
        },
        new Destination
        {
            Id = 5,
            Name = "Wenchi Crater Lake",
            Region = "Oromia",
            Category = "Nature",
            Description = "A scenic volcanic crater lake surrounded by green highlands, with walking, boat trips, and local guides.",
            EntryFeeETB = 200m
        },
        new Destination
        {
            Id = 6,
            Name = "Aksum Archaeological Sites",
            Region = "Tigray",
            Category = "Historical",
            Description = "Ancient stelae, royal tombs, and archaeological remains from the historic Aksumite civilization.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 7,
            Name = "Gheralta Rock-Hewn Churches",
            Region = "Tigray",
            Category = "Religious",
            Description = "Historic churches set high in the sandstone cliffs of Gheralta, reached by hikes with local guides. This sample destination is currently unavailable for trip planning.",
            EntryFeeETB = null,
            IsAvailable = false
        },
        new Destination
        {
            Id = 8,
            Name = "Konso Cultural Landscape",
            Region = "Southern Ethiopia",
            Category = "Cultural",
            Description = "A terraced cultural landscape of fortified villages, stone-walled fields, and distinctive wooden markers.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 9,
            Name = "Nech Sar National Park",
            Region = "Southern Ethiopia",
            Category = "Nature",
            Description = "A protected landscape between Lakes Abaya and Chamo, known for savannah wildlife and boat excursions.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 10,
            Name = "Lower Omo Valley",
            Region = "Southern Ethiopia",
            Category = "Cultural",
            Description = "A region of exceptional cultural and archaeological significance; visits should be arranged respectfully with local communities.",
            EntryFeeETB = null
        },
        new Destination
        {
            Id = 11,
            Name = "National Museum of Ethiopia",
            Region = "Addis Ababa",
            Category = "Museum",
            Description = "A city museum with archaeological, historical, and artistic collections, including the fossil remains of Lucy.",
            EntryFeeETB = 100m
        },
        new Destination
        {
            Id = 12,
            Name = "Unity Park",
            Region = "Addis Ababa",
            Category = "Cultural",
            Description = "A public heritage and recreation site in the National Palace compound, with gardens and curated exhibits.",
            EntryFeeETB = 500m
        }
    ];

    private static readonly ConcurrentDictionary<int, Destination> Destinations =
        new(SeedDestinations.ToDictionary(destination => destination.Id));

    public IReadOnlyList<DestinationDto> Search(DestinationQuery query)
    {
        IEnumerable<Destination> results = Destinations.Values;

        var regions = query.Regions
            .Where(region => !string.IsNullOrWhiteSpace(region))
            .ToList();
        if (!string.IsNullOrWhiteSpace(query.Region))
        {
            regions.Add(query.Region);
        }

        if (regions.Count > 0)
        {
            results = results.Where(destination => regions.Any(region =>
                string.Equals(destination.Region, region, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            results = results.Where(destination =>
                string.Equals(destination.Category, query.Category, StringComparison.OrdinalIgnoreCase));
        }

        if (query.MaxEntryFeeEtb is decimal maxEntryFee)
        {
            results = results.Where(destination =>
                destination.EntryFeeETB is decimal entryFee && entryFee <= maxEntryFee);
        }

        var offset = (long)(query.Page - 1) * query.Limit;
        if (offset > int.MaxValue)
        {
            return [];
        }

        return results
            .OrderBy(destination => destination.Id)
            .Skip((int)offset)
            .Take(query.Limit)
            .Select(destination => destination.ToDto())
            .ToArray();
    }

    public DestinationDto? GetById(int id) =>
        Destinations.TryGetValue(id, out var destination) ? destination.ToDto() : null;

    public DestinationDto Create(CreateDestinationRequest request)
    {
        var id = Destinations.Keys.DefaultIfEmpty(0).Max() + 1;
        var destination = new Destination
        {
            Id = id,
            Name = request.Name.Trim(),
            Region = request.Region.Trim(),
            Category = request.Category.Trim(),
            Description = request.Description.Trim(),
            EntryFeeETB = request.EntryFeeETB,
            IsAvailable = request.IsAvailable
        };
        Destinations[id] = destination;
        return destination.ToDto();
    }

    public DestinationDto? Update(int id, UpdateDestinationRequest request)
    {
        if (!Destinations.TryGetValue(id, out var existing))
        {
            return null;
        }

        var destination = new Destination
        {
            Id = id,
            Name = request.Name.Trim(),
            Region = request.Region.Trim(),
            Category = request.Category.Trim(),
            Description = request.Description.Trim(),
            EntryFeeETB = request.EntryFeeETB,
            IsAvailable = request.IsAvailable
        };
        Destinations[id] = destination;
        return destination.ToDto();
    }
}
