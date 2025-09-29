using UnityEngine;

public static class TerritoryDataHolder
{
    private static TerritoryData _selectedTerritory;

    public static TerritoryData SelectedTerritory
    {
        get => _selectedTerritory;
        set => _selectedTerritory = value;
    }
}
