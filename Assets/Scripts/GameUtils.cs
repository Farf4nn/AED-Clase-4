using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class GameUtils : MonoBehaviour
{
    public static class Utils
    {
        /// <summary>
        /// Crea una copia superficial (snapshot) de la lista de entidades
        /// (copia solo los datos Position, no referencias a GameObjects).
        /// </summary>
        public static List<Entity> CloneEntities(List<Entity> entities)
        {
            List<Entity> clone = new List<Entity>();

            for (int i = 0; i < entities.Count; i++)
            {
                Entity original = entities[i];
                Entity copy = new Entity(original.Position);
                clone.Add(copy);
            }

            return clone;
        }
    }
}
