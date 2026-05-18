using System.Collections.Generic;
using Godot;

public partial class Enemy : RigidBody2D
{
    private AnimatedSprite2D _sprite;
    private string[] _spriteFreames;
    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("Anim");
        _spriteFreames = _sprite.SpriteFrames.GetAnimationNames();

        // aqui você pode escolher uma animação aleatória para o inimigo, usando a função Randi do Godot para gerar um número aleatório e pegar a animação correspondente do array de animações
        _sprite.Play(_spriteFreames[ GD.Randi() % _spriteFreames.Length]);
    }

    public void OnVisibleScreenExited()
    {
       QueueFree(); 
    }
}
