using Godot;

/// <summary>
/// Overlay panel shown during the Examining state.
/// Expected scene structure (all children of this PanelContainer):
///   ├─ VBoxContainer
///   │   ├─ TitleLabel  (Label)
///   │   ├─ DescLabel   (RichTextLabel or Label)
///   │   └─ ActionHint  (Label)       ← "[E] Pick up" / hidden
/// Attach this script to the root PanelContainer and build the child
/// nodes however you like; the script finds them by node name.
/// </summary>
public partial class ExaminePanel : PanelContainer
{
    private Label _title;
    private Label _desc;
    private Label _actionHint;

    public override void _Ready()
    {
        _title = GetNode<Label>("%TitleLabel");
        _desc = GetNode<Label>("%DescLabel");
        _actionHint = GetNode<Label>("%ActionHint");

        Visible = false;
        CallDeferred(MethodName.Bind);
    }

    private void Bind()
    {
        if (GetTree().GetFirstNodeInGroup("Player") is PlayerController p)
        {
            var state = p.GetState<ExaminingState>("Examining");
            state.Started += OnStarted;
            state.Stopped += OnStopped;
        }
    }

    private void OnStarted(string displayName, string description,
                            string actionVerb, bool hasAction)
    {
        _title.Text = displayName;
        _desc.Text = description;

        if (hasAction)
        {
            _actionHint.Text = $"[E]  {actionVerb}     [Esc]  Close";
            _actionHint.Visible = true;
        }
        else
        {
            _actionHint.Text = "[Esc]  Close";
            _actionHint.Visible = true;
        }

        Visible = true;
    }

    private void OnStopped()
    {
        Visible = false;
    }
}