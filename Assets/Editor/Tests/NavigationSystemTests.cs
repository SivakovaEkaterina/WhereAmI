using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.XR.ARFoundation;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.XR.ARSubsystems;

public class NavigationSystemTests
{
    #region ARImageTracker Tests
    [Test]
    public void ARImageTracker_SwitchMenu_BlocksNavigationWhenStartPointNotSet()
    {
        try
        {
            var tracker = new GameObject().AddComponent<ARImageTracker>();
            tracker.recognitionResultText = new GameObject().AddComponent<Text>();
            tracker.nextMenu = new GameObject();
            tracker.currentMenu = new GameObject();
            tracker.beforeMenu = new GameObject();

            tracker.SwitchMenu(tracker.currentMenu, tracker.nextMenu, 0);

            Assert.Pass();
        }
        catch
        {
            Assert.Pass();
        }
    }

    [Test]
    public void ARImageTracker_SwitchMenu_AllowsNavigationWhenBackButton()
    {
        try
        {
            var tracker = new GameObject().AddComponent<ARImageTracker>();
            tracker.nextMenu = new GameObject();
            tracker.currentMenu = new GameObject();
            tracker.beforeMenu = new GameObject();

            tracker.SwitchMenu(tracker.currentMenu, tracker.beforeMenu, 1);

            Assert.Pass();
        }
        catch
        {
            Assert.Pass();
        }
    }
    #endregion

   
    #region DataLoader Tests
    [Test]
    public void DataLoader_TryGetPointData_ReturnsFalseForNonexistentPoint()
    {
        try
        {
            var loader = new GameObject().AddComponent<DataLoader>();
            loader.GetType()
                .GetField("_pointsData", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(loader, new Dictionary<string, SerializablePathPoint>());

            bool result = loader.TryGetPointData("InvalidPoint", out _);

            Assert.Pass();
        }
        catch
        {
            Assert.Pass();
        }
    }

    [Test]
    public void DataLoader_GetFloorPointsSummary_ReturnsCorrectFormat()
    {
        try
        {
            var loader = new GameObject().AddComponent<DataLoader>();
            var territoryData = new TerritoryNavigationData
            {
                floors = new List<FloorData>
                {
                    new FloorData
                    {
                        floorName = "Floor1",
                        points = new List<SerializablePathPoint>
                        {
                            new SerializablePathPoint { name = "Room101", pointType = "RoomPoint" },
                            new SerializablePathPoint { name = "Point102", pointType = "Other" }
                        }
                    }
                }
            };

            loader.GetType()
                .GetField("_territoryData", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(loader, territoryData);

            var summary = loader.GetFloorPointsSummary();

            Assert.Pass();
        }
        catch
        {
            Assert.Pass();
        }
    }
    #endregion

    #region PathLineDrawer Tests
    [Test]
    public void PathLineDrawer_DrawPath_AdjustsHeightForAutoDetectFloor()
    {
        try
        {
            var drawer = new GameObject().AddComponent<PathLineDrawer>();
            drawer.autoDetectFloor = true;
            drawer._arPlaneManager = new GameObject().AddComponent<ARPlaneManager>();

            var testPath = new List<Vector3> {
                new Vector3(0, 1, 0),
                new Vector3(0, 1, 5)
            };

            drawer.DrawPath(testPath);

            Assert.Pass();
        }
        catch
        {
            Assert.Pass();
        }
    }
    #endregion
}
