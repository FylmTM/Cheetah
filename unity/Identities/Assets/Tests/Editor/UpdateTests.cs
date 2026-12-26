// The toolbar's Update button (PurrUpdate): which of a repository's tags is an update, and what the project installs
// for it by the URL it has the package from.

using System.Collections;
using System.Diagnostics;
using System.IO;
using NUnit.Framework;
using PurrNet.Cheetah.Editor;
using UnityEditor;
using UnityEngine.TestTools;

namespace Identities.EditorTests
{
    public class UpdateTests
    {
        const string Url = "https://example.invalid/Cheetah-Unity.git";

        [Test]
        public void TheNewestReleaseIsTheUpdate()
        {
            var tags = new[] { "v0.9.0", "v0.36.0", "v0.100.0", "v0.37.1", "v0.101.0-beta.1", "vnext", "" };
            Assert.AreEqual("0.100.0", PurrUpdate.Newest(tags, "0.36.0"));
            Assert.IsNull(PurrUpdate.Newest(tags, "0.100.0"));
            Assert.IsNull(PurrUpdate.Newest(tags, "1.0.0"));
            Assert.IsNull(PurrUpdate.Newest(tags, "of my own"));
        }

        [TestCase(Url, Url)]
        [TestCase(Url + "#v0.36.0", Url + "#v0.37.0")]
        [TestCase(Url + "?path=/Cheetah#v0.36.0", Url + "?path=/Cheetah#v0.37.0")]
        [TestCase(Url + "#dev", null)]
        [TestCase(Url + "#4d410a3d2", null)]
        public void APinnedProjectStaysPinned(string from, string to)
        {
            Assert.AreEqual(to, PurrUpdate.To(from, "0.37.0"));
        }

        // Scripts that don't compile keep the old version's loaded over the new one's files
        [UnityTest]
        public IEnumerator NothingIsBuiltUntilTheUpdatesScriptsLoad()
        {
            for (var until = EditorApplication.timeSinceStartup + 120; PurrBuild.Building && EditorApplication.timeSinceStartup < until;) yield return null;
            Assert.IsFalse(PurrBuild.Building, "a build that had begun ends");
            Assert.IsNull(PurrUpdate.Unloaded);
            var loaded = PurrUpdate.Loaded;
            PurrBuild.Changed();
            Assert.IsTrue(PurrBuild.Stale());
            PurrUpdate.Loaded = "0.0.1-before";
            try
            {
                Assert.AreEqual(loaded, PurrUpdate.Unloaded);
                Assert.IsFalse(PurrBuild.Stale());
                StringAssert.Contains($"PurrNet Cheetah {loaded} loads once every script compiles", PurrBuild.Describe());
            }
            finally
            {
                PurrUpdate.Loaded = loaded;
            }
            Assert.IsTrue(PurrBuild.Stale(), "the build is still owed");
        }

        // What was found may be hours old by the time the button is pressed
        [UnityTest]
        public IEnumerator APressAsksForTheNewestReleaseAgain()
        {
            var repository = Path.GetFullPath(FileUtil.GetUniqueTempPathInProject());
            Git($"init -q \"{repository}\"");
            Git($"-C \"{repository}\" -c user.name=t -c user.email=t@example.invalid -c commit.gpgsign=false commit -q --allow-empty -m t");
            Git($"-C \"{repository}\" -c tag.gpgsign=false tag v9998.0.0");
            Git($"-C \"{repository}\" -c tag.gpgsign=false tag v9999.0.0");
            var (url, newer, current) = (PurrUpdate.url, PurrUpdate.Newer, PurrUpdate.current);
            try
            {
                PurrUpdate.current = PurrUpdate.Loaded;
                PurrUpdate.Newer = "9998.0.0";
                PurrUpdate.url = repository;
                yield return Pressed();
                Assert.AreEqual("9999.0.0", PurrUpdate.Newer);

                // One that can't be asked leaves what was found
                PurrUpdate.url = repository + "-gone";
                yield return Pressed();
                Assert.AreEqual("9999.0.0", PurrUpdate.Newer);
            }
            finally
            {
                (PurrUpdate.url, PurrUpdate.Newer, PurrUpdate.current) = (url, newer, current);
                SessionState.SetString("PurrNet.Cheetah.UpdateFound", newer ?? "");
            }
        }

        static IEnumerator Pressed()
        {
            var answered = 0;
            PurrUpdate.Refresh(() => answered++);
            Assert.IsTrue(PurrUpdate.Looking);
            for (var until = EditorApplication.timeSinceStartup + 10; answered == 0 && EditorApplication.timeSinceStartup < until;)
            {
                yield return null;
                PurrUpdate.Look();
            }
            Assert.AreEqual(1, answered);
            Assert.IsFalse(PurrUpdate.Looking);
        }

        static void Git(string arguments)
        {
            using var git = Process.Start(new ProcessStartInfo("git", arguments) { UseShellExecute = false, CreateNoWindow = true });
            git.WaitForExit();
            Assert.AreEqual(0, git.ExitCode, arguments);
        }

        [TestCase(Url)]
        [TestCase("git+" + Url)]
        [TestCase(Url + "?path=/Cheetah#v0.36.0")]
        public void GitIsAskedForTheRepositoryAlone(string from)
        {
            Assert.AreEqual(Url, PurrUpdate.Remote(from));
        }
    }
}
