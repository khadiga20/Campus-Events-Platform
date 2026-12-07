namespace Campusly.Models;

public static class ImagePolicy
{
    public static readonly string[] Paths = ["/images/event-default.svg", "/images/workshop.jpg", "/images/community.jpg", "/images/conference.jpg", "/images/sports.jpg", "/images/hero.jpg"];
    public static bool IsAllowed(string? path) => path != null && Paths.Contains(path);
}
