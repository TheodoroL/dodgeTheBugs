using Godot;

public partial class Main : Node2D
{
    [Export]
    public PackedScene BugScene {get; set;}
    public int Score {get; private set;}
    private Player _player;
    private Timer _bugTimer;
    private Timer _scoreTimer;
    private Timer _startTimer;
    private Marker2D _startPosition;
    private Hud _hud;

    private AudioStreamPlayer _gameOverSound;
    private AudioStreamPlayer _BackgroundMusic;

    public override void _Ready()
    {
        _bugTimer = GetNode<Timer>("BugTimer");
        _scoreTimer = GetNode<Timer>("ScoreTimer");
        _startTimer = GetNode<Timer>("StartTimer");
        _startPosition = GetNode<Marker2D>("StartPosition");
        _player = GetNode<Player>("Player");
        _hud = GetNode<Hud>("HUD");
        _gameOverSound = GetNode<AudioStreamPlayer>("GameOver");
        _BackgroundMusic = GetNode<AudioStreamPlayer>("BgMusic");
    }


    public void OnPlayerHit()
    {
        _bugTimer.Stop();
        _scoreTimer.Stop();    
        GameOver();
    }

    public void NewGame()
    {
        _startTimer.Start();

        _player.StartPos(_startPosition.Position);

        _hud.UpdateScore(Score);
        _hud.ShowMessage("Get Ready!");
        _BackgroundMusic.Play();
        GetTree().CallGroup("Bugs", "queue_free");
    }

    public void GameOver()
    {
        _bugTimer.Stop();
        _scoreTimer.Stop();
         Score = 0;
        _gameOverSound.Play();
        _BackgroundMusic.Stop();
        _hud.ShowGameOver();
    }

    public void BugTimeout()
    {
        var bug = BugScene.Instantiate<Enemy>();
        var bugLocaltion = GetNode<PathFollow2D>("BugPath/BugPathLocation");

        bugLocaltion.ProgressRatio =  GD.Randf();

        var direction  = bugLocaltion.Rotation + Mathf.Pi / 2;

        bug.Position = bugLocaltion.Position;

        direction += (float) GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);

        bug.Rotation = direction;

        //velicidade do bug, usando a função RandRange para variar a velocidade entre 150 e 250, e rotacionando a velocidade para a direção do bug
        var velocity =  new Vector2(GD.RandRange(150, 250), 0);
        bug.LinearVelocity = velocity.Rotated(direction);

        AddChild(bug);
    }
    public void ScoreTimeout()
    {
        Score++;
        _hud.UpdateScore(Score);
    }
    public void StartTimeout()
    {
        _bugTimer.Start();
        _scoreTimer.Start();        
    }
}
