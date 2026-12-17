using Landora.Api.Models;
using Landora.Api.Options;
using Microsoft.Extensions.Options;

namespace Landora.Api.Services;

public sealed class PlaceService : IPlaceService
{
    private readonly PlaceOptions _options;

    private static readonly IReadOnlyList<Place> Places =
    [
        new Place
        {
            Id = 1,
            Name = "Rock-Hewn Churches of Lalibela",
            Category = "Religious",
            Location = "Lalibela, Amhara",
            Description = "A complex of medieval rock-hewn churches and a major Ethiopian pilgrimage site.",
            DistanceFromAddisAbabaKm = 645
        },
        new Place
        {
            Id = 2,
            Name = "Fasil Ghebbi",
            Category = "Historical",
            Location = "Gondar, Amhara",
            Description = "A fortified royal enclosure featuring castles and palaces from the Gondarine period.",
            DistanceFromAddisAbabaKm = 485
        },
        new Place
        {
            Id = 3,
            Name = "Aksum Obelisks",
            Category = "Historical",
            Location = "Axum, Tigray",
            Description = "Ancient carved stelae marking the archaeological heart of the Aksumite civilization.",
            DistanceFromAddisAbabaKm = 790
        },
        new Place
        {
            Id = 4,
            Name = "Simien Mountains National Park",
            Category = "Natural",
            Location = "North Gondar, Amhara",
            Description = "A highland national park known for dramatic escarpments, wildlife, and trekking.",
            DistanceFromAddisAbabaKm = 550
        },
        new Place
        {
            Id = 5,
            Name = "Bale Mountains National Park",
            Category = "Natural",
            Location = "Bale Zone, Oromia",
            Description = "A high-altitude wilderness of forests, alpine plateaus, and endemic wildlife.",
            DistanceFromAddisAbabaKm = 400
        },
        new Place
        {
            Id = 6,
            Name = "Danakil Depression",
            Category = "Natural",
            Location = "Afar Region",
            Description = "A striking volcanic landscape of salt flats, colorful springs, and lava fields.",
            DistanceFromAddisAbabaKm = 780
        },
        new Place
        {
            Id = 7,
            Name = "Harar Jugol",
            Category = "Cultural",
            Location = "Harar, Harari",
            Description = "A historic walled city celebrated for its distinctive architecture and living traditions.",
            DistanceFromAddisAbabaKm = 370
        },
        new Place
        {
            Id = 8,
            Name = "Konso Cultural Landscape",
            Category = "Cultural",
            Location = "Konso, Southern Ethiopia",
            Description = "A terraced cultural landscape with fortified settlements and distinctive stonework.",
            DistanceFromAddisAbabaKm = 520
        },
        new Place
        {
            Id = 9,
            Name = "Lower Valley of the Omo",
            Category = "Cultural",
            Location = "South Omo, Southern Ethiopia",
            Description = "A region of great archaeological importance and diverse Indigenous cultures.",
            DistanceFromAddisAbabaKm = 700
        },
        new Place
        {
            Id = 10,
            Name = "Debre Damo Monastery",
            Category = "Religious",
            Location = "Tigray Region",
            Description = "An ancient monastery on a flat-topped mountain, known for its early church architecture.",
            DistanceFromAddisAbabaKm = 740
        },
        new Place
        {
            Id = 11,
            Name = "Sof Omar Caves",
            Category = "Religious",
            Location = "Bale Zone, Oromia",
            Description = "An extensive limestone cave system with deep religious and cultural significance.",
            DistanceFromAddisAbabaKm = 500
        },
        new Place
        {
            Id = 12,
            Name = "Lake Tana Monasteries",
            Category = "Historical",
            Location = "Lake Tana, Amhara",
            Description = "Historic monasteries and churches situated on islands and peninsulas in Lake Tana.",
            DistanceFromAddisAbabaKm = 510
        }
    ];

    public PlaceService(IOptions<PlaceOptions> options)
    {
        _options = options.Value;
    }

    public IReadOnlyList<Place> GetPlaces(string? category)
    {
        IEnumerable<Place> places = Places.Where(
            place => place.DistanceFromAddisAbabaKm <= _options.MaximumDistanceKm);

        if (!string.IsNullOrWhiteSpace(category))
        {
            places = places.Where(
                place => string.Equals(place.Category, category, StringComparison.OrdinalIgnoreCase));
        }

        return places.Take(_options.DefaultPageSize).ToArray();
    }

    public Place? GetPlaceById(int id) =>
        Places.FirstOrDefault(place => place.Id == id);
}
