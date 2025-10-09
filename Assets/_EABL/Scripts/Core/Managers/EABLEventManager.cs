using System;
using System.Collections.Generic;
using System.Linq;

namespace EABL.Core
{
    // Simple event system for communication between managers and gameplay elements.
    public class EABLEventManager
    {
        private Dictionary<EABLEventName, List<Action<object>>> _activeListeners = new();

        public void AddListener(EABLEventName eventName, Action<object> listener)
        {
            if (_activeListeners.TryGetValue(eventName, out var listOfEvents))
            {
                listOfEvents.Add(listener);
                return;
            }

            _activeListeners.Add(eventName, new List<Action<object>> { listener });
        }

        public void RemoveListener(EABLEventName eventName, Action<object> listener)
        {
            if (_activeListeners.TryGetValue(eventName, out var listOfEvents))
            {
                listOfEvents.Remove(listener);

                if (listOfEvents.Count <= 0)
                    _activeListeners.Remove(eventName);
            }
        }

        // Triggers an event and notifies all its listeners.
        public void InvokeEvent(EABLEventName eventName, object obj)
        {
            if (_activeListeners.TryGetValue(eventName, out var listOfEvents))
            {
                var copyList = listOfEvents.ToList();
                for (int i = 0; i < copyList.Count; i++)
                    copyList[i].Invoke(obj);
            }
        }
    }

    // List of all global event types used in the project.
    public enum EABLEventName
    {
        None,
        OnPlayerDeath,
        OnBossDeath,
        OnGameReset,
        OnGameOver,
        OnVictory,
        OnPlayerSpawned
    }
}