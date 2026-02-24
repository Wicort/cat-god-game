using UnityEngine;
using CatGodGame.Localization;

namespace CatGodGame.Data
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Cat God Game/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Phase Thresholds")]
        public int phase1Threshold = 4;
        public int phase2Threshold = 8;
        public int phase3Threshold = 15;
        public int phase4Threshold = 26;
        
        [Header("Game Settings")]
        public float phase2TeleportDelay = 0.1f;
        public float phase3BaseDelay = 12f;
        public int maxFakeDestroyClicks = 3;
        public float dialogueDisplayTime = 4f;
        
        [Header("Ritual Settings")]
        public float ritualWaitDuration = 12f;
        public float ritualStillnessDuration = 8f;
        public float ritualHoldDuration = 6f;
        public float ritualStillnessTolerance = 5f;
        public float ritualCommentInterval = 3f;
        
        [Header("Phase 4 Settings")]
        public float fakeButtonJitterFrequency = 15f;
        public float fakeButtonJitterAmplitude = 20f;
        public float fakeDestroyColorResetDelay = 0.1f;
        public float fakeDestroyScaleMultiplier = 0.2f;
        
        [Header("Game Flow")]
        public float gameRestartDelay = 5f;
        public float teleportReturnDelay = 1f;
        public float ritualInstructionDelay = 1f;
    }
}
