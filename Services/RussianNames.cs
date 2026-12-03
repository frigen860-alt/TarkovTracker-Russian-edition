namespace TarkovTracker.Services;

internal static class RussianNames
{
    public static string Map(string name) => MapDataService.NormalizeMapName(name) switch
    {
        "factory" => "Завод", "customs" => "Таможня", "woods" => "Лес",
        "shoreline" => "Берег", "interchange" => "Развязка", "lab" or "labs" or "thelab" => "Лаборатория",
        "reserve" => "Резерв", "lighthouse" => "Маяк", "streetsoftarkov" => "Улицы Таркова",
        "groundzero" => "Эпицентр", "terminal" => "Терминал", "labyrinth" or "thelabyrinth" => "Лабиринт",
        "icebreaker" => "Ледокол", _ => name
    };
}
