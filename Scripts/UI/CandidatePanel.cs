using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class CandidatePanel : PanelContainer
{
    [Export] public Lexicon Lexicon { get; set; }
    [Export] public InscriptionLibrary Library { get; set; }
    [Export] public PlayerKnowledge Knowledge { get; set; }
    [Export] public int CandidatesPerPage { get; set; } = 4;

    [Signal] public delegate void CandidateChosenEventHandler(string word);

    private Label _header;
    private ItemList _list;

    private string _currentGlyph;
    private List<(string w, int s)> _ranked = new();
    private int _page;

    public override void _Ready()
    {
        _header = GetNode<Label>("%Header");
        _list = GetNode<ItemList>("%Candidates");
        Hide();
    }

    // From Inscription.SelectionChanged
    public void OnSelectionChanged(int tokenIndex, string glyph)
    {
        _currentGlyph = glyph;
        _header.Text = $"\u201c{glyph}\u201d could mean…";
        _page = 0;
        Show();
        Rebuild();
    }

    // From LibraryPanel.DiscoveryChanged
    public void Refresh()
    {
        if (_currentGlyph != null) Rebuild();
    }

    // From "Show other words…" button
    public void NextPage()
    {
        if (_ranked.Count == 0) return;
        _page = (_page + 1) % Mathf.Max(1, Mathf.CeilToInt(_ranked.Count / (float)CandidatesPerPage));
        Render();
    }

    // From ItemList.item_selected
    public void OnCandidateClicked(int index)
    {
        var word = _list.GetItemText(index).Split("  ")[0]; // strip score suffix
        EmitSignal(SignalName.CandidateChosen, word);
    }

    // ---------------------------------------------------------------

    private void Rebuild()
    {
        var tagWeights = CollectContextFor(_currentGlyph);

        _ranked = Lexicon.Entries
            .Select(e => (e.Word, Score: e.Tags.Sum(t => tagWeights.GetValueOrDefault(t, 0))))
            .OrderByDescending(p => p.Score)
            .ThenBy(_ => GD.Randf())
            .ToList();

        Render();
    }

    private Dictionary<string, int> CollectContextFor(string glyph)
    {
        var weights = new Dictionary<string, int>();
        if (Library == null || Knowledge == null) return weights;

        foreach (var insc in Library.Inscriptions)
        {
            if (!Knowledge.IsFound(insc.Id)) continue;
            if (!insc.Glyphs.Contains(glyph)) continue;
            foreach (var tag in insc.ContextTags)
                weights[tag] = weights.GetValueOrDefault(tag, 0) + 1;
        }
        return weights;
    }

    private void Render()
    {
        _list.Clear();
        foreach (var (w, s) in _ranked.Skip(_page * CandidatesPerPage).Take(CandidatesPerPage))
            _list.AddItem(s > 0 ? $"{w}  ·{s}" : w);
    }
}