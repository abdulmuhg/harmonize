using System.Text.Json.Serialization;

namespace Harmonize.Infrastructure.Providers.YouTube;

public record YouTubePlaylistListResponse(
    [property: JsonPropertyName("items")] List<YouTubePlaylistItem> Items,
    [property: JsonPropertyName("nextPageToken")] string? NextPageToken);

public record YouTubePlaylistItem(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("snippet")] YouTubePlaylistSnippet Snippet);

public record YouTubePlaylistSnippet(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("channelId")] string ChannelId);

public record YouTubePlaylistItemsResponse(
    [property: JsonPropertyName("items")] List<YouTubePlaylistVideoItem> Items,
    [property: JsonPropertyName("nextPageToken")] string? NextPageToken);

public record YouTubePlaylistVideoItem(
    [property: JsonPropertyName("snippet")] YouTubeVideoSnippet Snippet);

public record YouTubeVideoSnippet(
    [property: JsonPropertyName("resourceId")] YouTubeResourceId ResourceId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("videoOwnerChannelTitle")] string? VideoOwnerChannelTitle);

public record YouTubeResourceId(
    [property: JsonPropertyName("videoId")] string VideoId);

public record YouTubeVideoListResponse(
    [property: JsonPropertyName("items")] List<YouTubeVideoItem> Items);

public record YouTubeVideoItem(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("snippet")] YouTubeVideoItemSnippet Snippet,
    [property: JsonPropertyName("contentDetails")] YouTubeContentDetails ContentDetails);

public record YouTubeVideoItemSnippet(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("channelTitle")] string ChannelTitle);

public record YouTubeContentDetails(
    [property: JsonPropertyName("duration")] string Duration);

public record YouTubeSearchResponse(
    [property: JsonPropertyName("items")] List<YouTubeSearchItem> Items);

public record YouTubeSearchItem(
    [property: JsonPropertyName("id")] YouTubeSearchItemId Id);

public record YouTubeSearchItemId(
    [property: JsonPropertyName("videoId")] string VideoId);
