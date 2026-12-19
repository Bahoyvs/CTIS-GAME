using UnityEngine;

namespace CBuilding.Enemies.Spawning
{
    /// <summary>
    /// SpawnNode'ları katlarına etiketler. SpawnDirector yalnızca aktif kattaki node'ları
    /// kullanır: Normal modda aktif kat oyuncuların konumundan otomatik bulunur, Finale'de
    /// SetActiveFloor(n) ile verilir. Etiketsiz node'lar yalnız kat filtresi kapalıyken (-1) kullanılır.
    /// SpawnNode ile aynı GameObject'e eklenir.
    /// </summary>
    [RequireComponent(typeof(SpawnNode))]
    public class FloorSpawnNodeTag : MonoBehaviour
    {
        [Tooltip("0 = Bodrum, 1 = Zemin, 2 = Kat 1, 3 = Kat 2, 4 = Çatı.")]
        [SerializeField, Range(0, 4)] private int floorIndex;

        public int FloorIndex => floorIndex;
    }
}
