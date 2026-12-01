using UnityEngine;

namespace DreamBox
{
    public class AnimatorEventHandler : MonoBehaviour
    {
        [SerializeField]
        private EmptyEventChannelSO transitionEvent;
        [SerializeField]
        private PlayerDataSO playerData;
        [SerializeField]
        private GameParametersSO gameParameters;
        public void HandleActionateAnimationEndEvent(AnimationEvent animEvent)
        {
            if (playerData.CurrentDreamTime >= gameParameters.MinimalDreamTimeRequired)
            {
                playerData.Invulnerable = true;
                transitionEvent?.RaiseEvent();
            }
        }
    }
    
}
