using UnityEngine;

public class Entity : MonoBehaviour
{
    public Vector3 Position;

    public Entity(Vector3 position)
    {
        Position = position;
    }

    // Método para mover la entidad
    public void Move(Vector3 newPosition)
    {
        Position = newPosition;
    }
}
