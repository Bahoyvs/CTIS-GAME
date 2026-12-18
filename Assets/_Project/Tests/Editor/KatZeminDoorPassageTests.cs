using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CBuilding.Tests.Level
{
    /// <summary>
    /// Every 1.705 m door gap in Kat_Zemin must let Test_Hero (height 0.96, radius 0.17, step 0.3) through.
    /// Doors are found from the wall colliders themselves: two collinear walls with a 1.705 m gap.
    /// </summary>
    public class KatZeminDoorPassageTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/GameScene.unity";
        private const float Radius = 0.17f, Height = 0.96f, Step = 0.3f;
        private const float DoorWidth = 1.705f;
        private const int ExpectedDoors = 48;

        private struct Door { public Vector3 center; public Vector3 normal; public string a, b; }

        private static Transform OpenFloor()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var floor = GameObject.Find("Kat_Zemin");
            Assert.NotNull(floor, "Kat_Zemin not in GameScene");
            return floor.transform;
        }

        private static List<Door> FindDoors(Transform floor)
        {
            var walls = new[] { "Dis_Duvarlar", "Ic_Bolmeler" }
                .SelectMany(g => floor.Find(g).GetComponentsInChildren<BoxCollider>(true))
                .Where(c => !c.isTrigger).ToList();
            var doors = new List<Door>();
            for (int i = 0; i < walls.Count; i++)
            for (int j = i + 1; j < walls.Count; j++)
            {
                Bounds a = walls[i].bounds, b = walls[j].bounds;
                bool ax = a.size.x > a.size.z;
                if (ax != (b.size.x > b.size.z)) continue;
                if (ax)
                {
                    if (Mathf.Abs(a.center.z - b.center.z) > 0.05f) continue;
                    Bounds l = a.max.x < b.min.x ? a : b, r = a.max.x < b.min.x ? b : a;
                    float gap = r.min.x - l.max.x;
                    if (Mathf.Abs(gap - DoorWidth) > 0.01f) continue;
                    doors.Add(new Door { center = new Vector3((l.max.x + r.min.x) * 0.5f, 0f, a.center.z), normal = Vector3.forward, a = walls[i].name, b = walls[j].name });
                }
                else
                {
                    if (Mathf.Abs(a.center.x - b.center.x) > 0.05f) continue;
                    Bounds l = a.max.z < b.min.z ? a : b, r = a.max.z < b.min.z ? b : a;
                    float gap = r.min.z - l.max.z;
                    if (Mathf.Abs(gap - DoorWidth) > 0.01f) continue;
                    doors.Add(new Door { center = new Vector3(a.center.x, 0f, (l.max.z + r.min.z) * 0.5f), normal = Vector3.right, a = walls[i].name, b = walls[j].name });
                }
            }
            return doors;
        }

        [Test]
        public void KatZemin_Has48Doors_AllPassableByTestHero()
        {
            Transform floor = OpenFloor();
            Transform slabs = floor.Find("Zemin_Doseme");
            Physics.SyncTransforms();
            var doors = FindDoors(floor);
            Assert.AreEqual(ExpectedDoors, doors.Count, "door count (1.705 m gaps)");

            float floorY = floor.position.y;
            var blocked = new List<string>();
            bool Blocking(Collider c) => !c.isTrigger && !c.transform.IsChildOf(slabs);
            foreach (Door d in doors)
            {
                // capsule from just above the step height to the hero's head
                Vector3 bottom = d.center + Vector3.up * (floorY + Step + Radius);
                Vector3 top = d.center + Vector3.up * (floorY + Height - Radius);
                var inDoor = Physics.OverlapCapsule(bottom, top, Radius).Where(Blocking).ToList();
                // sweep through the opening, 1 m from each side
                Vector3 start = -d.normal * 1.0f;
                var sweep = Physics.CapsuleCastAll(bottom + start, top + start, Radius, d.normal, 2.0f)
                    .Select(h => h.collider).Where(Blocking).ToList();
                if (inDoor.Count > 0 || sweep.Count > 0)
                    blocked.Add($"{d.a}|{d.b} @ {d.center}: " + string.Join(", ", inDoor.Concat(sweep).Select(c => c.name).Distinct()));
            }
            Assert.IsEmpty(blocked, "blocked doors:\n" + string.Join("\n", blocked));
        }
    }
}
