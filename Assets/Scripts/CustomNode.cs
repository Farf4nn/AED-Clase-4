using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class CustomNode : MonoBehaviour
{
    public int TurnNumber;
    public List<Entity> EntitiesSnapshot;
    public CustomNode Previous;
    public CustomNode Next;

    public CustomNode(int turnNumber, List<Entity> entitiesSnapshot)
    {
        TurnNumber = turnNumber;
        EntitiesSnapshot = entitiesSnapshot;
    }
}
