// The Pedals scene, played in Unity (Assets/Editor/PedalsSetup.cs makes it): a car simulated code drives through its
// PurrCar, and plain C# reads as a HUD does. The scene is not in Build Settings (the match starts in the Physics scene),
// so it is opened by its path: these are an editor's tests.

#if UNITY_EDITOR
using System;
using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using PurrNet.Cheetah;
using PurrNet.Cheetah.Unity;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Yard.Tests
{
    public class PedalsTests
    {
        PurrRunner runner;
        Pedals racer, parked;

        [UnitySetUp]
        public IEnumerator StartTheMatch()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Pedals.unity", new LoadSceneParameters(LoadSceneMode.Single));
            Assert.IsNotNull(GameObject.Find("Racer"), "the Pedals scene has the Racer (Assets/Editor/PedalsSetup.cs)");
            Runners.Make();
            runner = Object.FindAnyObjectByType<PurrRunner>();
            Assert.IsTrue(runner.running, "the game started: Library/Purr has the build the run before this one made");
            racer = GameObject.Find("Racer").GetComponent<Pedals>();
            parked = GameObject.Find("Parked").GetComponent<Pedals>();
            yield return Until(() => racer.steps > 0 && parked.steps > 0, "the match to show the two cars");
        }

        [UnityTearDown]
        public IEnumerator EndTheMatch()
        {
            if (runner != null) Object.Destroy(runner.gameObject);
            yield return null;
        }

        static IEnumerator Until(Func<bool> done, string what)
        {
            var started = Time.realtimeSinceStartup;
            while (!done())
            {
                if (Time.realtimeSinceStartup - started > 30) Assert.Fail($"Waited 30 seconds for {what}");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator ACarGoesWhereItsPedalsSay()
        {
            var car = racer.GetComponent<PurrCar>();
            var other = parked.GetComponent<PurrCar>();
            var body = racer.GetComponent<PurrRigidbody>();
            Assert.AreEqual(30f, car.topSpeed, "the Inspector's top speed is the match's");
            Assert.AreEqual(CarDrive.All, car.drive, "...and which wheels drive it");
            Assert.AreEqual(40f, other.topSpeed, "...a car left as Unity added it has the default");
            Assert.AreEqual(CarDrive.Rear, other.drive);

            yield return Until(() => racer.steps > Pedals.Turns - 5, "the car to drive off");
            Assert.AreEqual(1f, car.throttle, "plain C# reads the pedal");
            Assert.Greater(car.speed, 10f, "three seconds of gas");
            Assert.AreEqual(body.linearVelocity.magnitude, car.speed, 0.5f, "...as fast as its body goes");
            Assert.AreEqual(car.speed * 3.6f, racer.needle, 2f, "...and what its [View] shows");
            Assert.AreEqual(0, racer.transform.position.x, 0.5f, "straight ahead");

            yield return Until(() => racer.steps > Pedals.Brakes - 5, "the car to turn");
            Assert.AreEqual(0.25f, car.steer);
            Assert.Greater(Mathf.DeltaAngle(0, racer.transform.eulerAngles.y), 10f, "a steer above zero turns it right");
            Assert.Greater(racer.transform.position.x, 1f);
            Assert.Greater(racer.transform.up.y, 0.9f, "...on its wheels");

            yield return Until(() => racer.steps > Pedals.Brakes + 200, "the car to brake");
            Assert.AreEqual(1f, car.brake);
            Assert.Less(body.linearVelocity.magnitude, 0.05f, "the brakes hold it");
            Debug.Log($"[measured] Pedals: the fastest {racer.fastest:F2} m/s, stopped at {racer.transform.position:F2}");
            Assert.AreEqual(racer.fastest, parked.seen, 0.5f, "the parked car's class read the other's speed through its field");
            Assert.AreSame(car, parked.watched, "...which plain C# is handed the component of");
            Assert.Less(Mathf.Abs(other.speed), 0.05f, "the parked car stayed");
        }

        // What plain C# writes of the match's car is left undone, and said once
        [UnityTest]
        public IEnumerator PlainCodeDoesntDriveIt()
        {
            var other = parked.GetComponent<PurrCar>();
            LogAssert.Expect(LogType.Error, new Regex("^Plain C# can't set throttle on Parked's PurrCar"));
            other.throttle = 1;
            other.throttle = 1;
            var from = parked.steps;
            yield return Until(() => parked.steps > from + 40, "a second to pass");
            Assert.AreEqual(0f, other.throttle);
            Assert.Less(Mathf.Abs(other.speed), 0.05f);
        }
    }
}
#endif
