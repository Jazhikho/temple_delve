using Godot;

/// <summary>
/// Autoload service managing strategic travel between sites.
/// Owns the region map data, tracks the current site, validates travel
/// requests, and drives the transit screen transition between scenes.
/// </summary>
public partial class SiteManager : Node
{
    [Export(PropertyHint.File, "*.tres")]
    public string RegionMapDataPath { get; set; } = "res://Data/region_map.tres";

    [Export]
    public string StartingSiteId { get; set; } = "institute";

    [Export(PropertyHint.File, "*.tscn")]
    public string TransitScreenScenePath { get; set; } = "res://Scenes/UI/TransitScreen.tscn";

    [Export(PropertyHint.File, "*.tscn")]
    public string RegionMapScenePath { get; set; } = "res://Scenes/UI/RegionMap.tscn";

    [Signal]
    public delegate void TravelStartedEventHandler(string fromSiteId, string toSiteId);

    [Signal]
    public delegate void TravelCompletedEventHandler(string siteId);

    public string CurrentSiteId { get; private set; } = "";
    public RegionMapData MapData { get; private set; }

    private RegionMap _regionMapInstance;
    private bool _isTraveling;

    public override void _Ready()
    {
        MapData = GD.Load<RegionMapData>(RegionMapDataPath);
        if (MapData == null)
        {
            GD.PrintErr(
                $"SiteManager: Failed to load RegionMapData from '{RegionMapDataPath}'. "
                + "Ensure the resource exists and the path is correct.");
            return;
        }

        CurrentSiteId = StartingSiteId;
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent.IsActionPressed("open_region_map") && !_isTraveling)
        {
            ToggleRegionMap();
        }
    }

    /// <summary>
    /// Called by SiteIdentifier nodes when a site scene finishes loading.
    /// Keeps CurrentSiteId accurate even when scenes are launched directly.
    /// </summary>
    /// <param name="siteId">The site ID declared by the loaded scene.</param>
    public void RegisterCurrentSite(string siteId)
    {
        CurrentSiteId = siteId;
    }

    /// <summary>
    /// Returns the SiteData resource for the given site ID, or null if not found.
    /// </summary>
    public SiteData GetSiteData(string siteId)
    {
        if (MapData == null)
        {
            return null;
        }

        foreach (SiteData site in MapData.Sites)
        {
            if (site.SiteId == siteId)
            {
                return site;
            }
        }

        return null;
    }

    /// <summary>
    /// Returns the route connecting two sites (checked bidirectionally), or null.
    /// </summary>
    public TransitRoute GetRoute(string fromSiteId, string toSiteId)
    {
        if (MapData == null)
        {
            return null;
        }

        foreach (TransitRoute route in MapData.Routes)
        {
            bool matchForward = route.FromSiteId == fromSiteId && route.ToSiteId == toSiteId;
            bool matchReverse = route.FromSiteId == toSiteId && route.ToSiteId == fromSiteId;

            if (matchForward || matchReverse)
            {
                return route;
            }
        }

        return null;
    }

    /// <summary>
    /// Checks whether the player can currently travel to the specified destination.
    /// Validates site availability, route existence, and blockage state.
    /// </summary>
    public bool CanTravelTo(string destinationSiteId)
    {
        if (_isTraveling)
        {
            return false;
        }

        SiteData destination = GetSiteData(destinationSiteId);
        if (destination == null || !destination.IsAvailable)
        {
            return false;
        }

        TransitRoute route = GetRoute(CurrentSiteId, destinationSiteId);
        if (route == null || route.IsBlocked)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Initiates travel from the current site to the specified destination.
    /// Validates the route, then launches the transit screen and scene change.
    /// </summary>
    public void TravelTo(string destinationSiteId)
    {
        if (!CanTravelTo(destinationSiteId))
        {
            GD.PrintErr(
                $"SiteManager: Travel denied from '{CurrentSiteId}' to '{destinationSiteId}'.");
            return;
        }

        SiteData destination = GetSiteData(destinationSiteId);
        TransitRoute route = GetRoute(CurrentSiteId, destinationSiteId);
        string previousSiteId = CurrentSiteId;

        _isTraveling = true;
        EmitSignal(SignalName.TravelStarted, previousSiteId, destinationSiteId);

        ExecuteTransit(destination, route);
    }

    private async void ExecuteTransit(SiteData destination, TransitRoute route)
    {
        PackedScene transitPacked = GD.Load<PackedScene>(TransitScreenScenePath);
        if (transitPacked == null)
        {
            GD.PrintErr(
                $"SiteManager: Could not load transit screen from '{TransitScreenScenePath}'.");
            _isTraveling = false;
            return;
        }

        TransitScreen transitScreen = transitPacked.Instantiate<TransitScreen>();
        GetTree().Root.AddChild(transitScreen);

        string travelText;
        if (string.IsNullOrEmpty(route.TravelDescription))
        {
            travelText = $"Traveling to {destination.DisplayName}...";
        }
        else
        {
            travelText = route.TravelDescription;
        }

        await transitScreen.PlayTransitIn(travelText);

        Error sceneError = GetTree().ChangeSceneToFile(destination.ScenePath);
        if (sceneError != Error.Ok)
        {
            GD.PrintErr(
                $"SiteManager: ChangeSceneToFile failed for '{destination.ScenePath}' "
                + $"(Error: {sceneError}). Travel aborted.");
            await transitScreen.PlayTransitOut();
            transitScreen.QueueFree();
            _isTraveling = false;
            return;
        }

        CurrentSiteId = destination.SiteId;

        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        await transitScreen.PlayTransitOut();

        transitScreen.QueueFree();
        _isTraveling = false;

        EmitSignal(SignalName.TravelCompleted, destination.SiteId);
    }

    private void ToggleRegionMap()
    {
        if (_regionMapInstance != null && IsInstanceValid(_regionMapInstance))
        {
            CloseRegionMap();
            return;
        }

        OpenRegionMap();
    }

    private void OpenRegionMap()
    {
        PackedScene regionMapPacked = GD.Load<PackedScene>(RegionMapScenePath);
        if (regionMapPacked == null)
        {
            GD.PrintErr(
                $"SiteManager: Could not load region map from '{RegionMapScenePath}'.");
            return;
        }

        _regionMapInstance = regionMapPacked.Instantiate<RegionMap>();
        _regionMapInstance.Closed += OnRegionMapClosed;
        GetTree().Root.AddChild(_regionMapInstance);

        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    private void CloseRegionMap()
    {
        if (_regionMapInstance != null && IsInstanceValid(_regionMapInstance))
        {
            _regionMapInstance.QueueFree();
        }

        _regionMapInstance = null;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    private void OnRegionMapClosed()
    {
        _regionMapInstance = null;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
}