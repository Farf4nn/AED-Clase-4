using System.Collections.Generic;
using UnityEngine;

public class CustomDoubleLinkedList : DoubleLinkedList<Dialogo>
{

    public CustomNode First;
    public CustomNode Last;
    public CustomNode Peak;

    private int turnCounter = 0;

    // Agregar un nuevo turno
    public void Add(List<Entity> entities)
    {
        // Crear snapshot de entidades
        List<Entity> snapshot = Utils.CloneEntities(entities);
        CustomNode newNode = new CustomNode(++turnCounter, snapshot);

        // Si Peak no está en el último, eliminar posteriores
        if (Peak != null && Peak != Last)
        {
            Peak.Next = null;
            Last = Peak;
        }

        if (First == null)
        {
            First = newNode;
            Last = newNode;
        }
        else
        {
            Last.Next = newNode;
            newNode.Previous = Last;
            Last = newNode;
        }

        Peak = newNode; // Peak apunta al último insertado
    }

    // Mover Peak hacia atrás
    public bool MoveBack()
    {
        if (Peak != null && Peak.Previous != null)
        {
            Peak = Peak.Previous;
            return true;
        }
        return false;
    }

    // Mover Peak hacia adelante
    public bool MoveForward()
    {
        if (Peak != null && Peak.Next != null)
        {
            Peak = Peak.Next;
            return true;
        }
        return false;
    }

    // Obtener el nodo actual
    public CustomNode GetCurrent()
    {
        return Peak;
    }

}
