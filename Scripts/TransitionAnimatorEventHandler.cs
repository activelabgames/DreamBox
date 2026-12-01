using UnityEngine;

namespace DreamBox
{
    public class TransitionAnimatorEventHandler : MonoBehaviour
    {
        [SerializeField]
        private EmptyEventChannelSO lightSceneEvent;
        public void HandleTransitionAnimationEndEvent(AnimationEvent animEvent)
        {
                lightSceneEvent?.RaiseEvent();
        }
    }
    
}
