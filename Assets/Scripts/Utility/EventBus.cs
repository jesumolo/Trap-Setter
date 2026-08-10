using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventBus
{
    private static Dictionary<EventType, Action> assignedActions = new();

    public static void Raise(EventType eventType)   //Triggers/raises the event
    {
        if (assignedActions.TryGetValue(eventType, out Action existingAction))
        {
            //If an action exists for the designated event type, invoke it
            existingAction?.Invoke();
        }
    }

    public static void Subscribe(EventType eventType, Action action)    //Lets a class subscribe to event
    {
        if (assignedActions.ContainsKey(eventType))
        { 
            assignedActions[eventType] += action;
        } 
        else
        {
            assignedActions[eventType] = action;
        }
    }

    public static void Unsubscribe(EventType eventType, Action action)  //Lets a class unsubscribe from event
    { 
        if (assignedActions.ContainsKey(eventType))
        {
            assignedActions[eventType] -= action;
        }
    }
}

public enum EventType
{
    PlayerChangeDir,
    PlayerAttemptChangeDir,
    EnemyUseTeleport
}
