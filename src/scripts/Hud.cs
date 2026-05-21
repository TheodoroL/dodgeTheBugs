using System;
using Godot;

public partial class Hud : CanvasLayer
{
    [Signal]
    public delegate void StartGameEventHandler();

    private Label _messageLabel;
    private Label _scoreLabel;
    
    private Timer _messageTimer;
    private Action _gameOverCallback;

    private Button _startButton;
    public override void _Ready()
    {
        _messageLabel = GetNode<Label>("Control/MessageLabel");
        _scoreLabel = GetNode<Label>("Control/ScoreLabel");
        _messageTimer = GetNode<Timer>("Control/MessageTimer");
        _startButton = GetNode<Button>("Control/StartButton");
    }

    public void ShowMessage(string message)
    {
        _messageLabel.Text = message;
        _messageLabel.Show();
        _messageTimer.Start();
    }

    public void ShowGameOver()
    {
        ShowMessage("Game Over!");

        if (_gameOverCallback != null)
        {
            _messageTimer.Timeout -= _gameOverCallback;
        }

        _gameOverCallback = () => _messageLabel.Text = "DODGE THE BUGS";
        _messageTimer.Timeout += _gameOverCallback;

        GetTree().CreateTimer(1.0).Timeout += () => _startButton.Show();
    }

    public void UpdateScore(int score)
    {
        _scoreLabel.Text = $"{score}";
    }

    public void ButtonPressed()
    {
        _startButton.Hide();
        EmitSignal(SignalName.StartGame);
    }

    public void MessageTimeout()
    {
        _messageLabel.Hide();
    }
}
