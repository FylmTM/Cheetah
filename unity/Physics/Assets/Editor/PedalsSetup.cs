using PurrNet.Cheetah;
using PurrNet.Cheetah.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Yard.Editor
{
    // How the Pedals scene was made: two of the Wheels scene's cars, each with a PurrCar, on one Floor whose top is at
    // y = 0. Racer is driven through it by its Pedals, all four wheels driving, its top speed 30; Parked keeps what
    // Unity adds one with, and watches the Racer. Setup.Make makes it after the Wheels scene: copy
    // Assets/Scenes/Pedals.unity and its .meta back. Not in Build Settings: its tests open it by its path
    // (Assets/Tests/Play/PedalsTests.cs).
    public static class PedalsSetup
    {
        const string ScenePath = "Assets/Scenes/Pedals.unity";

        public static void Make()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var floor = new GameObject("Floor");
            floor.transform.localPosition = new Vector3(0, -0.5f, 0);
            floor.transform.localScale = new Vector3(400, 1, 400);
            floor.AddComponent<BoxCollider>();
            var racer = Car("Racer", Vector3.up);
            var parked = Car("Parked", new Vector3(-20, 1, 0));
            var car = racer.GetComponent<PurrCar>();
            car.topSpeed = 30;
            car.drive = CarDrive.All;
            racer.GetComponent<Pedals>().drives = true;
            parked.GetComponent<Pedals>().watched = car;
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
        }

        static GameObject Car(string name, Vector3 at)
        {
            var car = WheelsSetup.Car(name, at, 1, false);
            PurrBodies.MakeSimulated(car);
            car.AddComponent<Pedals>(); // The editor adds the PurrCar it needs with it
            return car;
        }
    }
}
