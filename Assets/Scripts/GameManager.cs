using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<Entity> entities = new List<Entity>();
    private CustomDoubleLinkedList turnHistory = new CustomDoubleLinkedList();

    void Start()
    {
        // Crear entidad inicial en (0,0,0)
        entities.Add(new Entity(Vector3.zero));

        // Registrar primer turno
        RegisterTurn();
        Debug.Log("Juego iniciado. Turno 1 registrado.");

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            if (entities.Count > 0)
            {
                entities[0].Move(entities[0].Position + Vector3.right);
                RegisterTurn();
                Debug.Log("Nuevo turno registrado.");
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (turnHistory.MoveBack())
            {
                LoadTurn();
            }
            else
            {
                Debug.Log("No hay turnos anteriores.");
            }
        }


        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (turnHistory.MoveForward())
            {
                LoadTurn();
            }
            else
            {
                Debug.Log("No hay turnos siguientes.");
            }
        }
    }

    void RegisterTurn()
    {
        turnHistory.Add(entities);
    }

    void LoadTurn()
    {
        CustomNode current = turnHistory.GetCurrent();
        if (current != null)
        {
            entities = Utils.CloneEntities(current.EntitiesSnapshot);
            Debug.Log("Turno cargado: " + current.TurnNumber);
        }
    }
}
