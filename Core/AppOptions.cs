namespace Core;

public class AppOptions
{
    public const string Section = "AppOptions";
    public string MenuDirPath { get; init; } = string.Empty;
    public string OrderDirPath { get; init; } = string.Empty;
}