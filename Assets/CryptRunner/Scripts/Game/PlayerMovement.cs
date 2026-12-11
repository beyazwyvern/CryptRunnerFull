using UnityEngine;
using RogueMini.Core;


// moves the player with WASD or the arrow keys and keeps them inside the level
// gets the last direction the player walked for facing the player attack

public class PlayerMovement : MonoBehaviour
{
    [Min(0f)] public float speed = 5f;     
    // movement units per second

    // last direction the player walked
    // game starts facing right
    [HideInInspector] public Vector2 facing = Vector2.right;

    void Update()
    {
        // stop moving when the run is over
        if (GameManager.instance.gameOver)
            return;

        // each direction is -1, 0 or +1
        float x = 0f;
        float y = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))  x -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))  y -= 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))    y += 1f;

        // remember the last direction
        if (x != 0f || y != 0f)
            facing = new Vector2(x, y).normalized;

        // turn the keys into a velocity (the tested rule makes diagonals not faster <3)
        Vec2 velocity = MovementCalculator.ComputeVelocity(x, y, speed);

        // move: new position = old position + velocity * time since last frame
        Vector3 newPosition = transform.position + new Vector3(velocity.X, velocity.Y, 0f) * Time.deltaTime;

        // keep the player inside level boundaries
        GameManager game = GameManager.instance;
        Vec2 clamped = MovementCalculator.ClampToBounds(
            new Vec2(newPosition.x, newPosition.y),
            -game.arenaHalfWidth, game.arenaHalfWidth,
            -game.arenaHalfHeight, game.arenaHalfHeight);

        transform.position = new Vector3(clamped.X, clamped.Y, 0f);
    }
}
