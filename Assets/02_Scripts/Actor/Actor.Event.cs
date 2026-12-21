using System.Collections.Generic;
using UnityEngine.Events;
using Apis.Utilities;
using Apis.Utilities.Units;

namespace Apis.Actors
{

    public partial class Actor : IEventUser
    {
        private BuffEvent _buffEvent;
        private BuffEvent buffEvent => _buffEvent ??= gameObject.GetOrAddComponent<BuffEvent>();
        public IEventManager EventManager => buffEvent;

        private List<IEventChild> _eventChildren;

        private CollisionEventHandler _collisionEventHandler;

        private CollisionEventHandler collisionEventHandler =>
            _collisionEventHandler ??= gameObject.GetOrAddComponent<CollisionEventHandler>();

        public List<IEventChild> EventChildren => _eventChildren ??= new()
        {
            buffEvent,collisionEventHandler
        };
    
        public void AddEvent(EventType eventType, UnityAction<EventParameters> action)
        {
            EventManager?.AddEvent(eventType,action);
        }

        public void RemoveEvent(EventType eventType, UnityAction<EventParameters> action)
        {
            EventManager?.RemoveEvent(eventType,action);
        }

        public void ExecuteEvent(EventType eventType, EventParameters parameters)
        {
            EventManager?.ExecuteEvent(eventType,parameters);
        }
    }
}
