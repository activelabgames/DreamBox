using System;
using System.Collections.Generic;
using UnityEngine;

namespace DreamBox
{
    [CreateAssetMenu(fileName = "GameDataSO", menuName = "DreamBox/Game Data", order = 0)]
    public class GameDataSO : ScriptableObject
    {
        public int CurrentRoundIndex = 0;
        public bool RoundTimeDecreasing = true;
        public float CurrentRoundTimer = 0;
        public float CurrentDreamTimer = 0;
        public int CurrentWaveIndex = 0;
        public int RemainingEnemies = 0;
        public int KilledEnemiesInWave = 0;
    }
}