using Godot;

public partial class Player : Area2D
{

    //Signal do player ser atingido, para usar depois
    [Signal]
    public delegate void HitEventHandler();
    private readonly int _speed = 400;

    private Vector2 _screenSize;

    private CollisionShape2D _collision;
    private AnimatedSprite2D _sprite;

    public override void _Ready()
    {
        //pega o tamanho da tela para usar depois
        _screenSize = GetViewportRect().Size;
        _sprite = GetNode<AnimatedSprite2D>("Anim");
        _collision = GetNode<CollisionShape2D>("Collision");
    
        Hide();
    }

    public override void _Process(double delta)
    {
        var pos = Position;
        var velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        // movimentação do player, normalizando a velocidade para que o player não fique mais rápido na diagonal
        if(velocity.Length() > 0)
            velocity = velocity.Normalized() *_speed;

        if(velocity.X != 0)
            _sprite.Play("Move");

        else if (velocity.Y > 0)
            _sprite.Play("Down");
        
        else if (velocity.Y < 0)
            _sprite.Play("Up");
        else
            _sprite.Play("Idle");

        if(velocity.X > 0) _sprite.FlipH = false;

        else _sprite.FlipH = true;

        pos += velocity * (float)delta;

        // aqui você limita o player para não sair da tela, usando a função Clamp do Vector2
        pos = pos.Clamp(Vector2.Zero, _screenSize);        
        Position = pos;
    }

    public void OnBodyEntered(Node2D body)
    {
        Hide();
        EmitSignal("Hit");
        _collision.SetDeferred("disabled", true);        
    }


    public void  StartPos(Vector2 pos)
    {
        Position = pos;
        Show();
        _collision.Disabled = false;
        
    }
}
