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

    public override void _Ready()
    {
        _bugTimer = GetNode<Timer>("BugTimer");
        _scoreTimer = GetNode<Timer>("ScoreTimer");
        _startTimer = GetNode<Timer>("StartTimer");
        _startPosition = GetNode<Marker2D>("StartPosition");


        _player = GetNode<Player>("Player");


        NewGame();
    }


    public void OnPlayerHit()
    {
        _bugTimer.Stop();
        _scoreTimer.Stop();    
    }

    public void NewGame()
    {
        _startTimer.Start();

        _player.StartPos(_startPosition.Position);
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
    }
    public void StartTimeout()
    {
        _bugTimer.Start();
        _scoreTimer.Start();        
    }
}
