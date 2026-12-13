using UnityEngine;

namespace Starlight
{
    [CreateAssetMenu(menuName = "Starlight/Difficulty")]
    public sealed class DifficultyConfig : ScriptableObject
    {
        public int health, robots, bossHealth, guidance, checkpointStride;
        public Vector4 targetCounts;
        public float buffSeconds, trialSeconds, moodDrain;
        public int Count(int zone) => Mathf.RoundToInt(targetCounts[zone]);
        public int Total => Count(0)+Count(1)+Count(2)+Count(3);
    }
}
