using UnityEngine;

namespace LevelDraft
{
    /// <summary>Level Draft'tan gelen öğenin kimliği: tür, şekil (spawn, pickup, door...) ve etiket. Oyun kodunuz bunlara bakabilir.</summary>
    public class LevelDraftObject : MonoBehaviour
    {
        public string id;
        public string type;
        public string shape;
        public string label;
        /// <summary>Şalter, düğme, kart okuyucu...: açtığı kapının id'si (boşsa bağlı değil). O kapıyı LevelDraftObject.id ile bulun.</summary>
        public string link;
        /// <summary>Oyun rolü: start, enemy, trigger, checkpoint, goal, collect, cover ('' = yok). roleTag: Level Draft'ta yazılan serbest etiket ("boss", "wave 2").</summary>
        public string role;
        public string roleTag;
    }
}
