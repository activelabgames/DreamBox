using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;

namespace DreamBox
{
    [CreateAssetMenu(fileName = "GameParametersSO", menuName = "DreamBox/Game Parameters", order = 0)]
    public class GameParametersSO : ScriptableObject, INotifyBindablePropertyChanged
    {
        public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;
        public List<Round> Rounds = new();

        // Time in the light scene that is given for one collected coin
        public float DreamTimeForACoin = 5.0f;
        public float MinimalDreamTimeRequired = 5.0f;
        public bool UnlimitedDreamTime = false;
        [SerializeField]
        private bool m_musicEnabled = true;
            
        [CreateProperty]
        public bool MusicEnabled
        {
            get => m_musicEnabled;
            set
            {
                if (m_musicEnabled == value) return;
                m_musicEnabled = value;
                propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(nameof(MusicEnabled)));
            }
        }
        
        
    }

    [Serializable]
    public class Round
    {
        public List<Wave> Waves = new();
        public float RoundDuration;
    }

    [Serializable]
    public class Wave
    {
        public int EnemiesNumber;
        public float TimeBeforeNextWave;
    }
}