using System.Collections;
using NUnit.Framework;
using PVZ_MVS.Scripts.Data;
using PVZ_MVS.Scripts.Grid;
using PVZ_MVS.Scripts.Managers;
using PVZ_MVS.Scripts.Plants;
using PVZ_MVS.Scripts.Zombies;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static UnityEngine.Object;

public class SprintOneTests
{
    private static T Find<T>() where T : Component => FindAnyObjectByType<T>();

    private static PlantData Card(string name) =>
        AssetDatabase.LoadAssetAtPath<PlantData>($"Assets/ScriptableObjects/PlantData/{name}Data.asset");

    private static Zombie Spawn(string name, int lane, Vector3 position)
    {
        var data = AssetDatabase.LoadAssetAtPath<ZombieData>(
            $"Assets/ScriptableObjects/ZombieData/{name}ZombieData.asset");
        var zombie = Instantiate(data.Prefab, position, Quaternion.identity).GetComponent<Zombie>();
        zombie.Initialize(Find<ZombieManager>(), lane);
        return zombie;
    }

    [UnityTearDown]
    public IEnumerator Cleanup()
    {
        Time.timeScale = 1;
        Time.captureDeltaTime = 0;
        if (Application.isPlaying) yield return new ExitPlayMode();
    }

    private static IEnumerator LoadGame()
    {
        Time.timeScale = 1;
        var load = SceneManager.LoadSceneAsync("MainGamePlay");
        while (!load.isDone) yield return null;
        yield return null;
    }

    private static IEnumerator Advance(float seconds)
    {
        float end = Time.time + seconds;
        float deadline = Time.realtimeSinceStartup + seconds + 5;
        while (Time.time < end && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.GreaterOrEqual(Time.time, end);
    }

    [UnityTest]
    public IEnumerator HudFitsDesktopAndWeb()
    {
        yield return new EnterPlayMode();
        yield return LoadGame();
        var canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        var root = (RectTransform)canvas.transform;
        canvas.GetComponent<UnityEngine.UI.CanvasScaler>().enabled = false;
        canvas.renderMode = RenderMode.WorldSpace;
        var game = Find<GameManager>();
        foreach (var card in FindObjectsByType<PVZ_MVS.Scripts.UI.PlantSelectionCardUI>())
            Find<PlantSelectionManager>().TogglePlant(card.PlantData);
        GameObject.Find("Play").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        yield return null;
        foreach (var pixels in new[] { new Vector2(1920,1080), new Vector2(960,600) })
        {
            // CanvasScaler Expand uses the smaller scale, leaving extra height on 16:10.
            root.sizeDelta = pixels / Mathf.Min(pixels.x / 1920, pixels.y / 1080);
            Canvas.ForceUpdateCanvases();
            Rect Bounds(string name)
            {
                var corners = new Vector3[4];
                GameObject.Find(name).GetComponent<RectTransform>().GetWorldCorners(corners);
                var min = root.InverseTransformPoint(corners[0]);
                var max = root.InverseTransformPoint(corners[2]);
                Assert.GreaterOrEqual(min.x, root.rect.xMin - 1, name);
                Assert.GreaterOrEqual(min.y, root.rect.yMin - 1, name);
                Assert.LessOrEqual(max.x, root.rect.xMax + 1, name);
                Assert.LessOrEqual(max.y, root.rect.yMax + 1, name);
                return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            }
            Assert.IsFalse(Bounds("Battle tools").Overlaps(Bounds("PlantSelectedPanel")));
            Assert.IsFalse(Bounds("Shovel").Overlaps(Bounds("Pause")));
            game.TogglePause();
            yield return null;
            Canvas.ForceUpdateCanvases();
            Assert.IsFalse(Bounds("Resume").Overlaps(Bounds("Main menu")));
            game.TogglePause();
            yield return null;
        }
    }

    [UnityTest]
    public IEnumerator ToolsCooldownAndTargets()
    {
        yield return new EnterPlayMode();
        yield return LoadGame();
        var game = Find<GameManager>();
        var placement = Find<PlantPlacement>();
        var grid = Find<GridManager>().Grid;
        var sun = Find<SunManager>();
        var cards = FindObjectsByType<PVZ_MVS.Scripts.UI.PlantSelectionCardUI>();
        Assert.AreEqual(5, cards.Length);
        foreach (var card in cards)
        {
            Assert.IsTrue(card.PlantData.Icon != null);
            card.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        }
        void Click(string name) => GameObject.Find(name).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        Click("Play");
        Find<WaveManager>().enabled = false;
        yield return null;
        var mine = Card("PotatoMine");
        var p = grid.GetWorldPosition(1, 3);
        var screen = Camera.main.WorldToScreenPoint(p);
        placement.SelectPlant(mine);
        placement.TryPlaceSelectedPlant(screen, false);
        placement.TryPlaceSelectedPlant(Camera.main.WorldToScreenPoint(grid.GetWorldPosition(1, 4)), false);
        Assert.IsFalse(grid.GetCell(1, 4).IsOccupied);
        Assert.AreEqual(75, sun.CurrentSun);
        yield return null;
        var slots = FindObjectsByType<PVZ_MVS.Scripts.UI.SelectedPlantSlotUI>();
        var cooling = System.Array.Find(slots, slot =>
            System.Array.Exists(slot.GetComponentsInChildren<TMPro.TMP_Text>(),
                text => text.text == "20s" || text.text == "19s"));
        Assert.IsNotNull(cooling);
        Assert.IsFalse(cooling.GetComponent<UnityEngine.UI.Button>().interactable);
        var enemy = Spawn("Basic", 1, p);
        yield return Advance(.12f);
        Assert.IsTrue(enemy != null && grid.GetCell(1, 3).IsOccupied);
        Click("Shovel");
        Click("Pause");
        float remaining = placement.Remaining(mine);
        placement.TryPlaceSelectedPlant(screen, false);
        yield return null;
        yield return null;
        Assert.IsTrue(game.IsPaused && grid.GetCell(1, 3).IsOccupied);
        Assert.AreEqual(remaining, placement.Remaining(mine));
        Click("Resume");
        placement.TryPlaceSelectedPlant(screen, false);
        yield return null;
        Assert.IsFalse(grid.GetCell(1, 3).IsOccupied);
        Assert.IsTrue(enemy != null && !placement.Shoveling);
        Assert.AreEqual(75, sun.CurrentSun);
        Assert.IsFalse(placement.CanPlant(mine));
        var manager = Find<ZombieManager>();
        Assert.IsFalse(manager.HasTargetAhead(1, p.x + 2, 0));
        Assert.IsFalse(manager.HasTargetAhead(1, p.x - 2, 1));
        Assert.IsTrue(manager.HasTargetAhead(1, p.x - 2, 0));
        var cone = Spawn("ConeHat", 3, grid.GetWorldPosition(3, 7));
        cone.TakeDamage(200);
        Assert.AreEqual(enemy.Data.Icon, cone.GetComponent<SpriteRenderer>().sprite);
        Time.timeScale = 5;
        yield return Advance(20);
        Assert.IsTrue(placement.CanPlant(mine));
        yield return null;
        Assert.IsTrue(cooling.GetComponent<UnityEngine.UI.Button>().interactable);
        Assert.AreEqual(275, sun.CurrentSun);
    }

    [UnityTest]
    public IEnumerator TwoWavesWithEarnedSun()
    {
        yield return new EnterPlayMode();
        yield return LoadGame();
        Random.InitState(324);
        var flower = Card("SunFlower");
        var pea = Card("Peashooter");
        var repeater = Card("RePeater");
        var mine = Card("PotatoMine");
        var selection = Find<PlantSelectionManager>();
        foreach (var card in new[] { flower, pea, repeater, mine }) selection.TogglePlant(card);
        GameObject.Find("Play").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        var grid = Find<GridManager>().Grid;
        var placement = Find<PlantPlacement>();
        var waves = Find<WaveManager>();
        var game = Find<GameManager>();
        var manager = Find<ZombieManager>();
        void PlantAt(PlantData card, int row, int col)
        {
            placement.SelectPlant(card);
            placement.TryPlaceSelectedPlant(Camera.main.WorldToScreenPoint(grid.GetWorldPosition(row, col)), false);
        }
        Time.timeScale = 4;
        Time.captureDeltaTime = 0.025f;
        float deadline = Time.realtimeSinceStartup + 55;
        int flowers = 0;
        while (game.IsPlaying && Time.realtimeSinceStartup < deadline)
        {
            if (flowers < 3 && placement.CanPlant(flower))
            {
                PlantAt(flower, flowers, 0);
                flowers++;
            }
            // Intercept an incoming zombie while building income.
            if (placement.CanPlant(mine))
            {
                for (int row = 0; row < 5; row++)
                {
                    var z = manager.GetFirstZombieInLane(row);
                    if (z == null || grid.GetCell(row, 5).IsOccupied
                        || z.transform.position.x - grid.GetWorldPosition(row, 5).x < 2.8f) continue;
                    PlantAt(mine, row, 5);
                    break;
                }
            }
            for (int col = 1; col <= 4; col++)
            for (int row = 0; row < 5; row++)
            {
                if (!manager.HasTargetAhead(row, grid.GetWorldPosition(row, col).x, 0)
                    || grid.GetCell(row, col).IsOccupied) continue;
                if (placement.CanPlant(pea)) PlantAt(pea, row, col);
                else if (placement.CanPlant(repeater)) PlantAt(repeater, row, col);
            }
            yield return null;
        }
        Assert.IsTrue(waves.IsComplete && GameObject.Find("Win") != null,
            $"Wave {waves.CurrentWaveNumber}, spawned {waves.Spawned}, sun {Find<SunManager>().CurrentSun}, active {manager.ActiveZombieCount}");
        Assert.AreEqual(2, waves.CurrentWaveNumber);
        Assert.AreEqual(5, waves.Spawned);
    }

    [UnityTest]
    public IEnumerator SelectedPlantsAndSingleHitDamage()
    {
        yield return new EnterPlayMode();
        yield return LoadGame();
        var selection = Find<PlantSelectionManager>();
        foreach (string name in new[] { "SunFlower", "WallNut", "Peashooter", "RePeater" })
            selection.TogglePlant(Card(name));
        GameObject.Find("Play").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        Assert.IsTrue(Find<GameManager>().IsPlaying);
        Find<WaveManager>().enabled = false;
        var grid = Find<GridManager>().Grid;
        var placement = Find<PlantPlacement>();
        var sun = Find<SunManager>();
        void Place(string card, int lane)
        {
            placement.SelectPlant(Card(card));
            placement.TryPlaceSelectedPlant(Camera.main.WorldToScreenPoint(grid.GetWorldPosition(lane, 1)), false);
        }

        Place("SunFlower", 0);
        Place("WallNut", 1);
        Place("Peashooter", 2);
        Assert.IsFalse(grid.GetCell(2, 1).IsOccupied);
        Assert.AreEqual(0, sun.CurrentSun);
        var wall = grid.GetCell(1, 1).OccupyingPlant;
        var basic = Spawn("Basic", 1, wall.transform.position);
        Physics2D.SyncTransforms();
        var blast = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Projectiles/Explosion.prefab");
        Instantiate(blast, basic.transform.position, Quaternion.identity)
            .GetComponent<PVZ_MVS.Scripts.Projectiles.Explosion>().Initialize(10);
        Assert.AreEqual(basic.Data.MaxHp - 10, basic.CurrentHp);
        Assert.AreEqual(wall.Data.MaxHp, wall.CurrentHp);
        Time.timeScale = 5;
        yield return Advance(10.2f);
        Assert.Less(wall.CurrentHp, wall.Data.MaxHp);
        Assert.AreEqual(150, sun.CurrentSun);
        sun.AddSun(125);
        Place("Peashooter", 2);
        Place("RePeater", 3);
        var single = Spawn("Basic", 2, grid.GetWorldPosition(2, 4));
        var burst = Spawn("ConeHat", 3, grid.GetWorldPosition(3, 4));
        Time.timeScale = 1;
        yield return Advance(1.2f);
        Assert.Less(single.CurrentHp, single.Data.MaxHp);
        Assert.AreEqual(burst.Data.MaxHp - 2 * ((ShooterPlantData)Card("RePeater")).Damage, burst.CurrentHp);
    }

    [UnityTest]
    public IEnumerator InvalidSetupAndSpawnFailure()
    {
        yield return new EnterPlayMode();
        yield return LoadGame();
        var game = Find<GameManager>();
        var manager = new SerializedObject(Find<WaveManager>());
        var spawner = manager.FindProperty("_zombieSpawner");
        var original = spawner.objectReferenceValue;
        spawner.objectReferenceValue = null;
        manager.ApplyModifiedPropertiesWithoutUndo();
        LogAssert.Expect(LogType.Error, "Wave setup is incomplete.");
        Assert.IsFalse(game.TryStartGame());
        spawner.objectReferenceValue = original;
        manager.ApplyModifiedPropertiesWithoutUndo();
        Assert.IsTrue(game.TryStartGame());
        manager.Update();
        spawner.objectReferenceValue = null;
        manager.ApplyModifiedPropertiesWithoutUndo();
        LogAssert.Expect(LogType.Error, "Spawn wave that bai.");
        yield return null;
        yield return null;
        Assert.IsTrue(GameObject.Find("Lose"));
        GameObject.Find("Restart").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        float deadline = Time.realtimeSinceStartup + 5;
        while (game != null && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.IsTrue(game == null);
        Assert.IsTrue(GameObject.Find("PlantSelectionPanel"));
    }

    [UnityTest]
    public IEnumerator EveryLaneLosesOnce()
    {
        yield return new EnterPlayMode();
        foreach (string type in new[] { "Basic", "ConeHat" })
        for (int lane = 0; lane < 5; lane++)
        {
            yield return LoadGame();
            var game = Find<GameManager>();
            int losses = 0;
            game.OnGameLost += () => losses++;
            Assert.IsTrue(game.TryStartGame());
            var p = Find<GridManager>().Grid.GetWorldPosition(lane, 0);
            p.x = Find<GameOverZone>().transform.position.x;
            Spawn(type, lane, p);
            float deadline = Time.realtimeSinceStartup + 3;
            while (game.IsPlaying && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.AreEqual(1, losses, $"{type} lane {lane}");
            Assert.IsTrue(GameObject.Find("Lose"));
        }
    }

    [UnityTest]
    public IEnumerator PlacementCombatAndVictory()
    {
        yield return new EnterPlayMode();
        yield return LoadGame();
        var game = Find<GameManager>();
        var grid = Find<GridManager>().Grid;
        var placement = Find<PlantPlacement>();
        var sun = Find<SunManager>();
        var p = grid.GetWorldPosition(2, 2);
        var click = Camera.main.WorldToScreenPoint(p);
        placement.SelectPlant(Card("PotatoMine"));
        placement.TryPlaceSelectedPlant(click, false);
        Assert.IsFalse(grid.GetCell(2, 2).IsOccupied);
        Assert.IsTrue(game.TryStartGame());
        Find<WaveManager>().enabled = false;
        placement.TryPlaceSelectedPlant(click, true);
        Assert.AreEqual(100, sun.CurrentSun);
        placement.TryPlaceSelectedPlant(click, false);
        placement.TryPlaceSelectedPlant(click, false);
        Assert.AreEqual(75, sun.CurrentSun);
        Assert.AreEqual("75", Find<PVZ_MVS.Scripts.UI.SunDisplay>().GetComponent<TMPro.TMP_Text>().text);
        var pea = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Projectiles/PeaProjectile.prefab");
        Instantiate(pea, p, Quaternion.identity);
        yield return Advance(0.1f);
        Assert.IsTrue(grid.GetCell(2, 2).IsOccupied);
        yield return Advance(5f);
        var first = Spawn("Basic", 2, p);
        var second = Spawn("ConeHat", 2, p + Vector3.right);
        var outside = Spawn("Basic", 2, p + 4 * Vector3.right);
        yield return Advance(0.1f);
        Assert.IsTrue(first == null && second == null && outside != null);
        Assert.IsFalse(grid.GetCell(2, 2).IsOccupied);
        sun.AddSun(50);
        placement.SelectPlant(Card("RePeater"));
        placement.TryPlaceSelectedPlant(click, false);
        var plant = grid.GetCell(2, 2).OccupyingPlant;
        plant.enabled = false;
        Spawn("ConeHat", 2, p);
        yield return Advance(1.2f);
        Assert.Less(plant.CurrentHp, plant.Data.MaxHp);

        yield return LoadGame();
        game = Find<GameManager>();
        Assert.IsTrue(game.TryStartGame());
        Time.timeScale = 10;
        int killed = 0;
        float limit = Time.realtimeSinceStartup + 30;
        while (game.IsPlaying && Time.realtimeSinceStartup < limit)
        {
            foreach (var z in FindObjectsByType<Zombie>())
            {
                z.TakeDamage(z.CurrentHp);
                killed++;
            }
            yield return null;
        }
        Assert.AreEqual(15, killed);
        Assert.IsTrue(GameObject.Find("Win"));
        placement = Find<PlantPlacement>();
        int before = Find<SunManager>().CurrentSun;
        placement.SelectPlant(Card("SunFlower"));
        placement.TryPlaceSelectedPlant(click, false);
        Assert.AreEqual(before, Find<SunManager>().CurrentSun);
        GameObject.Find("Menu").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        float deadline = Time.realtimeSinceStartup + 5;
        while (game != null && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
    }
}
