using System.Collections.Generic;
using UnityEngine;

public static class Utils
{
    // Clonar entidades (crear snapshot)
    public static List<Entity> CloneEntities(List<Entity> entities)
    {
        List<Entity> clone = new List<Entity>();
        for (int i = 0; i < entities.Count; i++)
        {
            Entity original = entities[i];
            clone.Add(new Entity(original.Position));
        }
        return clone;
    }
}
