using Godot;

public partial class HUDController : CanvasLayer
{
    private Label _keyLabel;
    private Label _winLabel;

    public override void _Ready()
    {
        _keyLabel = GetNodeOrNull<Label>("Control/KeyLabel");
        _winLabel = GetNodeOrNull<Label>("Control/WinLabel");

        if (_winLabel != null)
            _winLabel.Visible = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.KeyCountChanged += OnKeyCountChanged;
            GameManager.Instance.GameWon += OnGameWon;
            UpdateKeyLabel(GameManager.Instance.KeyCount);
        }
    }

    private void OnKeyCountChanged(int count)
    {
        UpdateKeyLabel(count);
    }

    private void UpdateKeyLabel(int count)
    {
        if (_keyLabel != null)
            _keyLabel.Text = $"Keys: {count}";
    }

    private void OnGameWon()
    {
        if (_winLabel != null)
            _winLabel.Visible = true;
    }
}
