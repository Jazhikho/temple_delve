using Godot;

/// <summary>
/// Full-screen overlay presenting available sites for strategic travel.
/// Populated dynamically from RegionMapData via SiteManager.
/// </summary>
public partial class RegionMap : CanvasLayer
{
    [Signal]
    public delegate void ClosedEventHandler();

    private VBoxContainer _siteListContainer;
    private Label _siteNameLabel;
    private Label _siteDescriptionLabel;
    private Button _travelButton;
    private Button _closeButton;
    private SiteManager _siteManager;
    private string _selectedSiteId = "";

    public override void _Ready()
    {
        _siteManager = GetNode<SiteManager>("/root/SiteManager");

        _siteListContainer = GetNode<VBoxContainer>("%SiteListContainer");
        _siteNameLabel = GetNode<Label>("%SiteNameLabel");
        _siteDescriptionLabel = GetNode<Label>("%SiteDescriptionLabel");
        _travelButton = GetNode<Button>("%TravelButton");
        _closeButton = GetNode<Button>("%CloseButton");

        _travelButton.Pressed += OnTravelPressed;
        _closeButton.Pressed += OnClosePressed;

        PopulateSiteList();
        ClearDetail();
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent.IsActionPressed("ui_cancel"))
        {
            OnClosePressed();
            GetViewport().SetInputAsHandled();
        }
    }

    private void PopulateSiteList()
    {
        foreach (Node child in _siteListContainer.GetChildren())
        {
            child.QueueFree();
        }

        if (_siteManager.MapData == null)
        {
            return;
        }

        foreach (SiteData site in _siteManager.MapData.Sites)
        {
            Button siteButton = new Button();
            siteButton.CustomMinimumSize = new Vector2(0, 36);

            bool isCurrent = site.SiteId == _siteManager.CurrentSiteId;
            siteButton.Text = isCurrent
                ? site.DisplayName + "  [Current]"
                : site.DisplayName;

            string capturedId = site.SiteId;
            siteButton.Pressed += () => OnSiteButtonPressed(capturedId);

            _siteListContainer.AddChild(siteButton);
        }
    }

    private void OnSiteButtonPressed(string siteId)
    {
        _selectedSiteId = siteId;
        SiteData site = _siteManager.GetSiteData(siteId);
        if (site == null)
        {
            return;
        }

        _siteNameLabel.Text = site.DisplayName;
        _siteDescriptionLabel.Text = site.Description;

        bool isCurrent = siteId == _siteManager.CurrentSiteId;
        bool canTravel = _siteManager.CanTravelTo(siteId);

        _travelButton.Visible = !isCurrent;
        _travelButton.Disabled = !canTravel;

        if (isCurrent)
        {
            _siteDescriptionLabel.Text += "\n\nYou are here.";
        }
        else if (!canTravel)
        {
            AppendBlockedReason(siteId, site);
        }
    }

    /// <summary>
    /// Appends the reason travel is blocked to the description label.
    /// </summary>
    private void AppendBlockedReason(string siteId, SiteData site)
    {
        if (!site.IsAvailable)
        {
            _siteDescriptionLabel.Text += "\n\n[Location not yet accessible]";
            return;
        }

        TransitRoute route = _siteManager.GetRoute(_siteManager.CurrentSiteId, siteId);
        if (route != null && route.IsBlocked && !string.IsNullOrEmpty(route.BlockedReason))
        {
            _siteDescriptionLabel.Text += $"\n\n[Route Blocked: {route.BlockedReason}]";
            return;
        }

        _siteDescriptionLabel.Text += "\n\n[No available route]";
    }

    private void ClearDetail()
    {
        _siteNameLabel.Text = "Select a destination";
        _siteDescriptionLabel.Text = "";
        _travelButton.Visible = false;
        _selectedSiteId = "";
    }

    private void OnTravelPressed()
    {
        if (string.IsNullOrEmpty(_selectedSiteId))
        {
            return;
        }

        string destination = _selectedSiteId;
        EmitSignal(SignalName.Closed);
        QueueFree();
        _siteManager.TravelTo(destination);
    }

    private void OnClosePressed()
    {
        EmitSignal(SignalName.Closed);
        QueueFree();
    }
}